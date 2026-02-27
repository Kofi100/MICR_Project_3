$(document).ready(function () {

	// ==========================================
	// 1. DATA TABLE INITIALIZATION
	// ==========================================
	var dataTable = $("#userListTable").DataTable({
		ajax: {
			url: '/UserProfile/GetUserProfileData',
			type: 'GET',
			dataSrc: 'data'
		},
		columns: [
			{ data: "fullName" },
			{ data: "userName" },
			{ data: "bankName" },
			{ data: "branchName" },
			{ data: "emailAddress" },
			{
				data: "id",
				className: "text-end",
				render: function (data) {
					return `
                        <div class="d-flex justify-content-center gap-2">
							<button class="btn btn-sm btn-info  view-user-btn" data-id="${data}">
                                <i class="feather-eye"></i>
                            </button>
                            <button class="btn btn-sm btn-primary edit-user-btn" data-id="${data}">
                                <i class="feather-edit"></i>
                            </button>
                            <button class="btn btn-sm btn-danger delete-user-btn" data-id="${data}">
                                <i class="feather-trash"></i>
                            </button>
                        </div>`;
				}
			}
		],
		language: {
			emptyTable: `<div class="text-center p-5 d-flex flex-column align-items-center">
            <i class="feather-user-plus mb-3 d-block" style="font-size: 3rem; opacity: 0.2;"></i>
            <h5 class="text-secondary">No User Profiles Found</h5>
            <p class="text-muted small mb-4">Start by adding a new user to the system.</p>
            <button type="button" class="btn btn-primary btn-sm w-25" onclick="$('#btnAddNewUser').click();">
                <i class="feather-plus me-2"></i>Create New User
            </button>
        </div> `,
			zeroRecords: "No matching records found - try a different search term"
		}
	});

	// ==========================================
	// 2. DYNAMIC MODAL LOADING (GET)
	// ==========================================

	// Trigger Create Modal
	$("#btnAddNewUser").on("click", function () {
		$.ajax({
			url: '/UserProfile/GetCreateUserProfileModal',
			type: 'GET',
			success: function (response) {
				$("#modalContainer").html(response); // Inject PartialView
				initSelect2();
				// Initialize Select2 for the multi-select dropdown
				$('#userRolesDropdown').select2({
					theme: 'bootstrap-5',
					placeholder: '-- Select Roles --',
					allowClear: true,
					width: '100%',
					dropdownParent: $('#reviewUserModal') // Critical for focus inside modals
				});

				var myModal = new bootstrap.Modal(document.getElementById('reviewUserModal'));
				myModal.show();
			},
			error: function () {
				Swal.fire("Error", "Could not load the creation form.", "error");
			}
		});
	});

	// Trigger View Modal
    $(document).on('click', '.view-user-btn', function () {
        var $btn = $(this);
        var userId = $btn.data('id');
        var originalHtml = $btn.html(); // Save the eye icon

        // 1. Visual Feedback: Disable button and show spinner
        $btn.prop('disabled', true).html('<span class="spinner-border spinner-border-sm" role="status"></span>');

        $.ajax({
			url: '/UserProfile/GetViewUserProfileModal',
            type: 'GET',
            data: { id: userId },
            success: function (response) {
                // 2. Inject and Show
                var $container = $('#modalContainer');
                $container.html(response);

                var modalElement = document.getElementById('viewUserModal');
                var modalInstance = new bootstrap.Modal(modalElement);
                modalInstance.show();

                // 3. Memory Management: Clear container when modal is hidden
                $(modalElement).on('hidden.bs.modal', function () {
                    $container.empty(); 
                });
            },
            error: function (xhr, status, error) {
                // 4. Robust Error Handling
                var errorMsg = (xhr.responseJSON && xhr.responseJSON.message) 
                               ? xhr.responseJSON.message 
                               : "Could not retrieve user details. Please try again.";

                sweetAlertPopup("System Error", errorMsg, "error");
                console.error("View User Error:", error);
            },
            complete: function () {
                // 5. Always restore the button state
                $btn.prop('disabled', false).html(originalHtml);
            }
        });
    });

	// Trigger Edit Modal
	$(document).on("click", ".edit-user-btn", function () {
		var userId = $(this).data("id");
		$.ajax({
			url: '/UserProfile/GetEditUserProfileModal',
			type: 'GET',
			data: { id: userId }, // Pass ID to fetch specific user
			success: function (response) {
				// After injecting partial:
				$("#modalContainer").html(response);
				initSelect2();

				$('#userRolesDropdown').select2({
					theme: 'bootstrap-5',
					placeholder: '-- Select Roles --',
					allowClear: true,
					width: '100%',
					dropdownParent: $('#reviewUserModal') // Critical for focus inside modals
				});

				// Safe creation
				const modalEl = document.getElementById('reviewUserModal');
				if (!modalEl) {
					//console.error("Modal element '#reviewUserModal' not found in server response.");
					Swal.fire("Error", "Modal element for edit Modal not found in server response.", "error");
					// optionally show user-friendly message or abort
				} else {
					const myModal = new bootstrap.Modal(modalEl);
					myModal.show();
				}
			},
			error: function () {
				Swal.fire("Error", "Could not load the edit form.", "error");
			}
		});
	});

	// Trigger Delete Confirmation Modal
	$(document).on("click", ".delete-user-btn", function () {
		var userId = $(this).data("id");
		$.ajax({
			url: '/UserProfile/GetDeleteUserProfileModal',
			type: 'GET',
			success: function (response) {
				$("#modalContainer").html(response);
				$("#deleteUserId").val(userId); // Set ID for the hidden field
				var myModal = new bootstrap.Modal(document.getElementById('deleteConfirmModal'));
				myModal.show();
			},
			error: function () {
				Swal.fire("Error", "Could not load the delete modal.", "error");
			}
		});
	});

	// ==========================================
	// 3. FORM SUBMISSIONS (POST)
	// ==========================================

	// Handle User Creation
	// Handle User Creation via Event Delegation
	$(document).on("submit", "#userCreateForm", function (e) {
		e.preventDefault();

		var form = $(this);

		// Manually gather Role data into an array
		var selectedRoles = [];
		$("input[type='radio']:checked").each(function () {
			selectedRoles.push($(this).val());
		});

		// Create the data object to match Controller parameters
		var formData = {
			BankID: $("#bankDropdown").val(),
			BankBranchID: $("#branchDropdown").val(),
			FullName: $("#txtFullname").val(),
			Username: $("#txtUsername").val(),
			EmailAddress: $("#txtEmailAddress").val(),
			Password: $("#txtPassword").val(),
			ApprovedStatusID: $("input[name='ApprovedStatusID']").val(),
			UserRoles: selectedRoles, // The array of roles
			__RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
		};

		$.ajax({
			url: form.attr('action'),
			type: 'POST',
			data: formData, // Send the manually constructed object
			success: function (res) {
				if (res.success) {
					$("#reviewUserModal").modal('hide');
					$('#userListTable').DataTable().ajax.reload();
					Swal.fire("Success", res.messages, "success");
				} else {
					Swal.fire("Oops...", res.messages, "error");
				}
			},
			error: function (xhr) {
				Swal.fire("Error", "Server connection failed: " + xhr.statusText, "error");
			}
		});
	});

	// Handle Final Delete Confirmation
	$(document).on("click", "#confirmDeleteBtn", function () {
		var userId = $("#deleteUserId").val();
		var reason = $("#deleteReason").val();

		if (!reason) {
			$("#deleteReason").addClass("is-invalid");
			return;
		}

		$.ajax({
			url: '/RCB/DeleteUser',
			type: 'POST',
			data: {
				id: userId,
				reason: reason,
				__RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
			},
			success: function (res) {
				$("#deleteConfirmModal").modal('hide');
				dataTable.ajax.reload();
				Swal.fire("Deleted", "User has been removed.", "success");
			}
		});
	});

	// ==========================================
	// 4. UI ENHANCEMENTS & DROPDOWNS
	// ==========================================

	// Initialize Select2 Dropdowns
	function initSelect2() {
		$('#bankDropdown, #branchDropdown').select2({
			theme: 'bootstrap-5',
			width: '100%'
		});

		$('#bankDropdown2, #branchDropdown2').select2({
			theme: 'bootstrap-5',
			width: '100%'
		});
	}


	// Cascade: Load Branches when Bank changes
	$(document).on('change', '#bankDropdown', function () {
		var bankId = $(this).val();
		var branchDropdown = $('#branchDropdown');

		branchDropdown.empty().append('<option value="">-- Select Branch --</option>');

		if (bankId) {
			$.ajax({
				url: '/RCB/GetBranchesByBank',
				type: 'GET',
				data: { bankId: bankId },
				success: function (data) {
					$.each(data, function (index, item) {
						branchDropdown.append($('<option></option>').val(item.value).text(item.text));
					});
					branchDropdown.trigger('change');
				}
			});
		}
	});

	// Password Visibility Toggles
	$(document).on('click', '#togglePassword, #toggleConfirmPassword', function () {
		var targetId = $(this).attr('id') === 'togglePassword' ? '#passwordInput' : '#confirmPasswordInput';
		var iconId = $(this).attr('id') === 'togglePassword' ? '#togglePasswordIcon' : '#toggleConfirmPasswordIcon';
		var input = $(targetId);
		var icon = $(iconId);

		if (input.attr('type') === 'password') {
			input.attr('type', 'text');
			icon.removeClass('feather-eye').addClass('feather-eye-off');
		} else {
			input.attr('type', 'password');
			icon.removeClass('feather-eye-off').addClass('feather-eye');
		}
	});

	//   //Load Bank or Branches function
	//   function loadBranches(bankid, selectedBranchId, isViewMode = false) {
	//       $.ajax({
	//           cache: 'false',
	//           type: 'GET',
	//           url: "/UserProfile/GetBankBranches/" + bankid,
	//           dataType: 'json',
	//           success: function (resp) {
	//               var rdata = resp.data;
	//               var lent = rdata.length;
	//               var $branchDropdown = $("#branchDropdown");

	//               $branchDropdown.empty().append("<option value=''>Select Branch</option>");

	//               for (var i = 0; i < lent; i++) {
	//                   var item = rdata[i];
	//                   $branchDropdown.append("<option value='" + item['id'] + "'>" + item['name'] + "</option>");
	//               }

	//               if (selectedBranchId) {
	//                   $branchDropdown.val(selectedBranchId).trigger("change");
	//               }

	//               // Disable the dropdown if it's view mode
	//               if (isViewMode) {
	//                   $branchDropdown.prop("disabled", true);
	//               } else {
	//                   $branchDropdown.prop("disabled", false);
	//               }
	//           },
	//           error: function (xhr) {
	//               //console.log('retErr', xhr);
	//           }
	//       });
	//   }


	//   //Click to Populate Bank
	//$(document).on('change', '#bankDropdown'), function () {
	//   //$("#bankDropdown").on('change', function () {
	//       var bankid = $(this).val();
	//       loadBranches(bankid);

	//       //alert("Hello Me");
	//   };


	//Load Bank or Branches function
	function loadBranches(bankid, selectedBranchId, isViewMode = false) {
		$.ajax({
			cache: 'false',
			type: 'GET',
			url: '/UserProfile/GetBankBranches/?bankId=' + bankid,
			dataType: 'json',
			success: function (resp) {
				var rdata = resp && resp.data ? resp.data : [];
				var $branchDropdown = $("#branchDropdown");

				$branchDropdown.empty().append("<option value=''>Select Branch</option>");

				for (var i = 0; i < rdata.length; i++) {
					var item = rdata[i];
					$branchDropdown.append("<option value='" + item['bankBranchID'] + "'>" + item['branchName'] + "</option>");
				}

				if (selectedBranchId) {
					$branchDropdown.val(selectedBranchId).trigger("change");
				}

				// Disable the dropdown if it's view mode
				if (isViewMode) {
					$branchDropdown.prop("disabled", true);
				} else {
					$branchDropdown.prop("disabled", false);
				}

				// If using Select2, update it
				if ($branchDropdown.hasClass('select2-hidden-accessible')) {
					$branchDropdown.trigger('change.select2');
				} else {
					$branchDropdown.trigger('change');
				}
			},
			error: function (xhr) {
				//console.log('retErr', xhr);
			}
		});
	}


	//Click to Populate Bank (support for bankDropdown2 -> branchDropdown2)
	$(document).on('change', '#bankDropdown', function () {
		var bankid = $(this).val();
		//alert("Bank ID: " + bankid);

		loadBranches(bankid);
	});


});