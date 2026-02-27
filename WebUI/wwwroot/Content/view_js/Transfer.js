// ================================================================
// Transfer.js - User Transfer Functionality
// ================================================================

$(document).ready(function () {

	// ================================================================
	// Initialize Variables
	// ================================================================
	var currentBankId = null;
	//Initialize Select2
	$("#ddlUser").select2({
		theme: 'bootstrap-5',
		placeholder: '-- Select Users --',
		allowClear: true,
		width: '100%',
		// dropdownParent: $('#reviewUserModal') // Critical for focus inside modals
	});

	$("#ddlNewBranch").select2({
		theme: 'bootstrap-5',
		placeholder: '-- Select Users --',
		allowClear: true,
		width: '100%',
		// dropdownParent: $('#reviewUserModal') // Critical for focus inside modals
	});

	// ================================================================
	// Load Users Dropdown on Page Load
	// ================================================================
	function loadUsersDropdown() {
		$("#ddlUser").select2({
			theme: 'bootstrap-5',
			placeholder: '-- Select Users --',
			allowClear: true,
			width: '100%',
			// dropdownParent: $('#reviewUserModal') // Critical for focus inside modals
		});

		$("#ddlNewBranch").select2({
			theme: 'bootstrap-5',
			placeholder: '-- Select New Branch --',
			allowClear: true,
			width: '100%',
			// dropdownParent: $('#reviewUserModal') // Critical for focus inside modals
		});

		$.ajax({
			url: "/Transfer/GetUsersDropdown",
			type: "GET",
			success: function (response) {
				if (response.success) {
					var ddlUser = $("#ddlUser");
					ddlUser.empty().append('<option value="">-- Select User --</option>');

					$.each(response.data, function (i, user) {
						ddlUser.append($("<option>", {
							value: user.id,
							text: user.name
						}));
					});
				}
			},
			error: function (xhr, status, error) {
				console.error("Error loading users:", error);
			}
		});
	}

	// ================================================================
	// Search Button Click - Auto-Populate User Details
	// ================================================================
	$("#btnSearch").on("click", function () {
		var userId = $("#ddlUser").val();

		if (!userId) {
			Swal.fire({
				icon: "warning",
				title: "Select User",
				text: "Please select a user first."
			});
			return;
		}

		// Show loading state in UI
		$("#txtFullName").val("Loading...");
		$("#txtCurrentBank").val("Loading...");
		$("#txtOldBranch").val("Loading...");

		$.ajax({
			url: "/Transfer/GetUserDetails",
			type: "GET",
			data: { userId: userId },
			success: function (response) {
				if (response.success) {
					var data = response.data;

					// Populate hidden fields (essential for the transfer POST)
					$("#txtUserId").val(data.userId);
					$("#txtCurrentBankId").val(data.bankId);

					// Populate readonly display fields
					$("#txtFullName").val(data.fullname || "N/A");
					$("#txtCurrentBank").val(data.currentBankName || "N/A");
					$("#txtOldBranch").val(data.currentBranchName || "N/A");

					currentBankId = data.bankId;

					// Trigger branch load using the newly fetched IDs
					if (currentBankId && data.userId) {
						loadBranchesExcludeBank(currentBankId, data.userId);
					}

					$("#ddlNewBranch").prop("disabled", false);
					$("#btnTransfer").prop("disabled", false);

				} else {
					Swal.fire({ icon: "error", title: "Error", text: response.message || "Failed to load user details." });
					clearForm();
				}
			},
			error: function (xhr, status, error) {
				Swal.fire({ icon: "error", title: "Error", text: "An error occurred while fetching user details." });
				clearForm();
			}
		});
	});

	// ================================================================
	// Load Branches Excluding Current Branch (Fixed Compatibility)
	// ================================================================
	function loadBranchesExcludeBank(bankId, userId) {
		var ddlNewBranch = $("#ddlNewBranch");
		ddlNewBranch.empty().append('<option value="">-- Select New Branch --</option>');

		// Ensure we have both IDs required by the updated Stored Procedure
		if (!bankId || !userId) return;

		$.ajax({
			url: "/Transfer/GetTransferBranches",
			type: "GET",
			data: {
				bankId: bankId,
				userId: userId // Now passing userId to filter out current branch
			},
			success: function (response) {
				if (response.success) {
					$.each(response.data, function (i, branch) {
						ddlNewBranch.append($("<option>", {
							value: branch.bankBranchID,
							text: branch.branchName
						}));
					});
				}
				else {
					sweetAlertPopup("Error loading branches:", response.message, "error");
				}
			},
			error: function (xhr, status, error) {
				//console.error("Error loading branches:", error);
				var errorMessage = "An unexpected error occurred.";

				if (xhr.responseJSON && xhr.responseJSON.message) {
					errorMessage = xhr.responseJSON.message;
				} else if (xhr.status === 404) {
					errorMessage = "The requested endpoint was not found.";
				}
				sweetAlertPopup("Error:", errorMessage, "error");
			}
		});
	}

	// ================================================================
	// Form Helpers (Reset/Refresh)
	// ================================================================
	$("#btnRefresh").on("click", function () {
		loadUsersDropdown();
		clearForm();
		Swal.fire({ icon: "success", title: "Refreshed", timer: 1500, showConfirmButton: false });
	});

	$("#btnReset").on("click", function () {
		clearForm();
	});

	function clearForm() {
		$("#ddlUser").val("");
		$("#ddlNewBranch").empty().append('<option value="">-- Select New Branch --</option>');
		$("#txtUserId").val("");
		$("#txtCurrentBankId").val("");
		$("#txtFullName").val("");
		$("#txtCurrentBank").val("");
		$("#txtOldBranch").val("");
		$("#ddlNewBranch").prop("disabled", true);
		$("#btnTransfer").prop("disabled", true);
		currentBankId = null;

		if ($("#frmUserTransfer").parsley()) {
			$("#frmUserTransfer").parsley().reset();
		}
	}

	// ================================================================
	// Form Submit - Process Transfer
	// ================================================================
	$("#frmUserTransfer").on("submit", function (e) {
		e.preventDefault();
		var form = $(this);

		if (form.parsley() && !form.parsley().validate()) return;

		var userId = $("#txtUserId").val();
		var newBranchId = $("#ddlNewBranch").val();

		if (!userId || !newBranchId) {
			Swal.fire({ icon: "warning", title: "Incomplete", text: "Please ensure a user and new branch are selected." });
			return;
		}

		Swal.fire({
			title: "Confirm Transfer",
			text: "Are you sure you want to transfer this user?",
			icon: "question",
			showCancelButton: true,
			confirmButtonText: "Yes, Transfer"
		}).then(function (result) {
			if (result.isConfirmed) {
				$.ajax({
					url: "/Transfer/TransferUser",
					type: "POST",
					data: { userId: userId, newBranchId: newBranchId },
					success: function (response) {
						if (response.success) {
							Swal.fire({ icon: "success", title: "Success!", text: response.message }).then(function () {
								window.location.reload();
							});
						} else {
							Swal.fire({ icon: "error", title: "Error", text: response.message });
						}
					}
				});
			}
		});
	});

	// ================================================================
	// Parsley Validation Styling
	// ================================================================
	if (window.Parsley) {
		window.Parsley.on("field:error", function () {
			$(this.$element).addClass("is-invalid");
		});
		window.Parsley.on("field:success", function () {
			$(this.$element).removeClass("is-invalid");
		});
	}
});