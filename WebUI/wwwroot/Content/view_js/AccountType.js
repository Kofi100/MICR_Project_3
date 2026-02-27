// Clear specific form fields
function clearFormFields() {
	// 1. Clear text/hidden values
	$("#txtId, #txtCode, #txtName").val("");

	// 2. Reset the Status dropdown to "Select Status" (empty value)
	$("#txtIsActive").val("").trigger('change');

	// 3. Reset Buttons: Show Save, Hide Update
	$("#btn-save").show();
	$("#btn-update").hide();

	//// 4. Change Modal Title back to default
	//$(".modal-title").text("Add Account Type");
}

// Initialize DataTable for AccountType records
$("#accountTypeList").DataTable({
	ajax: {
		url: "/AccountType/GetAccountTypeRecordsData",
		type: "GET",
		dataType: "json",
		dataSrc: function (json) {
			var isSuccessFalse = (json && json.success === false) || (json && json.Success === false);
			if (isSuccessFalse) {
				var msg = json.message || json.messages || 'You are not authorized to view this data.';
				sweetAlertPopup(msg, json.messages, 'error');
				return [];
			}
			return json?.data ?? [];
		}
	},
	columns: [
		{ data: "code", title: "Code" },
		{ data: "name", title: "Name" },
		{
			data: "statusName",
			title: "Status",
			//render: function (data) {
			//	// Returns a badge based on status 
			//	return data == 1 || data == true
			//		? '<span class="badge bg-soft-success text-success">Active</span>'
			//		: '<span class="badge bg-soft-warning text-warning">Inactive</span>';
			//}
		},
		{
			data: "id",
			orderable: false,
			className: "text-end",
			render: function (data) {
				return `
                <div class="d-flex justify-content-end gap-1">
                    <button class="btn btn-sm btn-info view-btn" data-id="${data}" title="View">
                        <i class="feather-eye"></i>
                    </button>
                    <button class="btn btn-sm btn-primary edit-btn" data-id="${data}" title="Edit">
                        <i class="feather-edit"></i>
                    </button>
                    <button class="btn btn-sm btn-danger delete-btn" data-id="${data}" title="Delete">
                        <i class="feather-trash"></i>
                    </button>
                </div>`;
			}
		}
	],
	language: {
		emptyTable: "No Account Type records available. Please click on <b>Add Account Type</b>."
	}
});

// Clear button event
$("#btn-clear").on("click", function () {
	clearFormFields();
});

// Save button click event
$("#btn-save").on("click", function (e) {
	e.preventDefault();
	var form = $("#frmAccountType");
	form.parsley().validate();

	if (form.parsley().isValid()) {
		$.ajax({
			type: "POST",
			url: "/AccountType/CreateAccountType",
			data: {
				AccountTypeCode: $("#txtCode").val(), // Was 'Code'
				AccountTypeName: $("#txtName").val(), // Was 'Name'
				IsActive: $("#txtIsActive").val(),//Boolean ($("#txtIsActive").val())
				CreatedByUserID: $("#txtCreatedUser").val()
			},
			success: function (response) {
				if (response.success || response.Success) {
					$('#accountTypeList').DataTable().ajax.reload();
					clearFormFields();
					$('#add-accountType').modal('hide');
					sweetAlertPopup('Success', response.messages || 'Saved successfully', 'success');
				} else {
					sweetAlertPopup('Error', response.messages || 'Save failed', 'error');
				}
			}
		});
	}
});

// View Button Event
$(document).on("click", ".view-btn", function () {
	var id = $(this).data("id");
	$.ajax({
		url: "/AccountType/GetAccountTypeById",
		type: "GET",
		data: { id: id },
		success: function (response) {
			if (response.success || response.Success) {
				var data = response.data;
				$("#viewCode").val(data.code || ""); // [cite: 56]
				$("#viewName").val(data.name || ""); // [cite: 57]
				$("#viewIsActive").val(data.statusName); // 
				$("#viewCreatedBy").val(data.createdByName || "N/A"); // [cite: 61]
				$("#viewDateCreated").val(data.dateCreated ? new Date(data.dateCreated).toLocaleDateString() : "N/A"); // [cite: 62]
				$("#view-accountType").modal("show");
			}
		}
	});
});

// Edit Button Event
$(document).on("click", ".edit-btn", function () {
	var id = $(this).data("id");
	$.ajax({
		url: "/AccountType/GetAccountTypeById",
		type: "GET",
		data: { id: id },
		success: function (response) {
			if (response.success || response.Success) {
				var data = response.data;
				$("#txtId").val(data.id); // [cite: 17]
				$("#txtCode").val(data.code); // [cite: 20]
				$("#txtName").val(data.name); // [cite: 26]
				$("#txtIsActive").val(data.isActive).trigger('change'); //

				$("#add-accountType .modal-title").text("Edit Account Type");

				$("#btn-save").hide();
				$("#btn-update").show();
				$("#add-accountType").modal("show");
			}
		}
	});
});

// Update Button Event
$("#btn-update").on("click", function (e) {
	e.preventDefault();
	var form = $("#frmAccountType");
	form.parsley().validate();

	if (form.parsley().isValid()) {
		$.ajax({
			type: "POST",
			url: "/AccountType/UpdateAccountType",
			data: {
				Id: $("#txtId").val(),
				AccountTypeCode: $("#txtCode").val(), // Was 'Code'
				AccountTypeName: $("#txtName").val(), // Was 'Name'
				IsActive: $("#txtIsActive").val(),//Boolean ($("#txtIsActive").val())
			},
			success: function (response) {
				if (response.success || response.Success) {
					$('#accountTypeList').DataTable().ajax.reload();
					$('#add-accountType').modal('hide');
					clearFormFields();
					sweetAlertPopup('Updated', 'Record updated successfully', 'success');
				}
				else {
					sweetAlertPopup("Oops...", response.messages, "error")
				}
			},
			error: function (xhr, status, error) {
				sweetAlertPopup("Error", "An error occurred while updating book type.", "error");
			}
		});
	}
});


// ================================================================
// Delete Button Click Event - Deletes AccountType Record
// ================================================================
let currentDeleteId = null; // Store ID globally within the script

// 1. When the Delete button in the table is clicked
$(document).on("click", ".delete-btn", function () {
	currentDeleteId = $(this).data("id"); // Capture the encrypted ID
	$("#deleteReasonText").val(""); // Clear any previous text
	$("#deleteReasonModal").modal("show"); // Show the modal
});

// 2. When the "Confirm Delete" button INSIDE the modal is clicked
$("#confirmDeleteBtn").on("click", function () {
	var reason = $("#deleteReasonText").val().trim();

	// Basic validation to ensure a reason is provided
	if (reason === "") {
		$("#deleteReasonText").addClass("is-invalid");
		return;
	}
	$("#deleteReasonText").removeClass("is-invalid");

	// Execute the AJAX call
	$.ajax({
		url: "/AccountType/DeleteAccountType",
		type: "POST",
		data: {
			id: currentDeleteId,
			reason: reason // Send the reason to the controller
		},
		success: function (res) {
			if (res.success) {
				$('#deleteReasonModal').modal('hide'); // Hide modal on success
				$('#accountTypeList').DataTable().ajax.reload(); // Reload table
				sweetAlertPopup('Deleted!', res.messages, 'success');
			} else {
				sweetAlertPopup('Oops...', res.messages, 'error');
			}
		},
		error: function () {
			sweetAlertPopup("Error", "An error occurred while deleting.", "error");
		}
	});
});

// Automatically reset the form and buttons whenever the modal is closed
$('#add-accountType').on('hidden.bs.modal', function () {
	clearFormFields(); // This function already resets buttons to 'Create' mode

	// Extra safety: reset Parsley validation UI so it doesn't show red/green from the last use
	if (window.Parsley) {
		$("#frmAccountType").parsley().reset();
		$(".invalid-feedback").hide().text("");
		$(".form-control").removeClass("is-invalid is-valid");
	}
});



// ================================================================
// Parsley + Bootstrap Integration
// ================================================================
if (window.Parsley) {
	window.Parsley.on('field:error', function () {
		var $el = $(this.$element);
		$el.addClass('is-invalid');
		var messages = this.getErrorsMessages().join(' ');
		var $container = $($el.attr('data-parsley-errors-container') || $el.closest('.mb-3').find('.invalid-feedback'));
		if ($container && $container.length) {
			$container.text(messages).show();
		}
	});

	window.Parsley.on('field:success', function () {
		var $el = $(this.$element);
		$el.removeClass('is-invalid');
		var $container = $($el.attr('data-parsley-errors-container') || $el.closest('.mb-3').find('.invalid-feedback'));
		if ($container && $container.length) {
			$container.hide().text('');
		}
	});
}