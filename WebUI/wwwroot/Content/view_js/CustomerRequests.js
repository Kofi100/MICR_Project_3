// 1. INITIALIZE DATATABLE
const dataTable = $('#requestsTable').DataTable({
	ajax: {
		url: '/CustomerRequests/GetCustomerRequestRecordsData',
		dataSrc: 'data', // <-- because controller returns { data: [...] }
		error: function (xhr, status, err) {
			console.error('DataTables AJAX error:', status, err, xhr.responseText);
		}
	},
	autoWidth: false,
	columnDefs: [
		{ width: '10%', targets: [0, 1] },
		{ width: '20%', targets: [2,] },
		{ width: '10%', targets: [3, 4, 5] },
		{ width: '10%', targets: 6, className: 'text-center' }
	],
	columns: [
		{ data: 'accountNumber' },
		{ data: 'accountBranchName' },
		{ data: 'customerName' },
		{ data: 'bookTypeName' },
		{ data: 'quantity' },
		{
			data: 'approvalStatus',
			render: function (data) {
				const badgeClass = data === 'Approved'
					? 'success'
					: data === 'Declined'
						? 'danger'
						: 'warning';
				return `<span class="badge bg-${badgeClass}">${data}</span>`;
			}
		},
		{
			data: 'id',
			orderable: false,
			render: function (data, type, row) {
				const canEdit = row.approvalStatus === 'Pending' || row.approvalStatus === 'Declined';
				const editDisabled = canEdit ? '' : 'disabled';
				const editTitle = canEdit ? 'Edit' : 'Only pending/declined requests can be edited';
				return `
                    <div class="d-flex justify-content-center gap-1">
					    <button class="btn btn-sm btn-info view-btn" data-id="${data}" title="View">
                            <i class="feather-eye"></i>
                        </button>
                        <button class="btn btn-sm btn-primary edit-btn" data-id="${data}" title="${editTitle}" ${editDisabled}>
                            <i class="feather-edit"></i>
                        </button>
                        <button class="btn btn-sm btn-danger delete-btn" data-id="${data}" title="Delete">
                            <i class="feather-trash"></i>
                        </button>
                    </div>
				`;
			}
		}
	],
	language: { emptyTable: "No records found." },
	order: [[0, 'asc']]
});

// --- 2. CREATE REQUEST LOGIC ---
$("#btnAddNewCustomerRequest").on("click", function () {
	$.get('/CustomerRequests/GetCreateCustomerRequestsModal', function (response) {
		$("#modalContainer").html(response);

		// Initialize Select2 after injection
		initSelect2('#createCustomerRequestModal');

		var myModal = new bootstrap.Modal(document.getElementById('createCustomerRequestModal'));
		myModal.show();
	}).fail(() => sweetAlertPopup("Error", "Could not load the creation form.", "error"));
});


// Ensure that Account Name and Branch are filled before allowing form submission
function validateAutopopulatedFields($form) {
	let isValid = true;

	// Use correct id selectors and trim values
	const selectors = [
		'#txtT24CustomerName',
		'#txtAccountBranchName',
		'#txtModifiedCustomerName',
		'#txtModifiedCustomerName2',
		'#txtBookType',
		'#txtQuantity'
	];

	selectors.forEach((selector) => {
		const $f = $form.find(selector);

		// If the field doesn't exist, skip or log (depends on your needs)
		if ($f.length === 0) {
			// console.warn(`Field not found: ${selector}`);
			return;
		}

		// If you only want to enforce required on the first two,
		// you can either add required in HTML or enforce here:
		const value = ($f.val() ?? '').toString().trim();

		// Example rule: first two must be filled, the latter two optional
		const mustBeFilled = selector === '#txtT24CustomerName' || selector === '#txtAccountBranchName';

		if (mustBeFilled && !value) {
			$f.addClass('is-invalid').removeClass('is-valid');
			isValid = false;
		} else {
			// Only set valid if it passes (or is optional and present)
			if (value) {
				$f.addClass('is-valid').removeClass('is-invalid');
			} else {
				// optional empty: clear classes to avoid red/green
				$f.removeClass('is-invalid is-valid');
			}
		}
	});

	return isValid;
}

// Handle Create Submit (delegation) submitFormBtn
$(document).on('submit', '#customerRequestForm', function (e) {
	e.preventDefault();

	const $form = $(this);

	// Run custom validation first
	const customValid = validateAutopopulatedFields($form);

	// Run built-in HTML5 validation
	const nativeValid = $form[0].checkValidity();

	if (!customValid || !nativeValid) {
		e.preventDefault();          // stop navigation
		e.stopPropagation();         // stop bubbling
		$form.addClass('was-validated');
		return;                      // do not proceed
	}

	// Collect Input Values Correctly
	var mData = {
		"AccountNumber": $("#txtAccountNumber").val(),
		"AccountBankBranchID": $("#txtAccountBranchName").val(),
		"T24CustomerName": $("#txtT24CustomerName").val(),
		"ModifiedCustomerName_1": $("#txtModifiedCustomerName").val(),
		"ModifiedCustomerName_2": $("#txtModifiedCustomerName2").val(),
		"BookTypeID": $("#txtBookType").val(),
		"Quantity": $("#txtQuantity").val()
	};

	$.ajax({
		url: "/CustomerRequests/CreateRequest",
		type: "POST",
		data: mData,  // <-- Correct way to send the model
		headers: {
			"RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val()
		},
		success: function (res) {
			if (res.success) {
				bootstrap.Modal.getInstance(
					document.getElementById('createCustomerRequestModal')
				).hide();

				dataTable.ajax.reload();
				sweetAlertPopup("Success", "Request added successfully!", "success");
			} else {
				sweetAlertPopup("Error", res.message || "Error saving request.", "error");
			}
		},
		error: function () {
			sweetAlertPopup("Error", "Server error occurred.", "error");
		}
	});
});

// --- 3. EDIT REQUEST LOGIC ---
$('#requestsTable').on('click', '.edit-btn', function () {
	const requestId = $(this).data('id');
	const rowData = dataTable.rows().data().toArray().find(row => row.id === requestId);

	$.get('/CustomerRequests/GetEditCustomerRequestsModal', function (response) {
		$("#modalContainer").html(response);

		// Populate the fields
		$('#EditRequestId').val(rowData.id);
		$('#txtAccountNumber').val(rowData.accountNumber);
		$('#txtT24CustomerName').val(rowData.accountName);
		$('#txtAccountBranchName').val(rowData.accountBranchName);
		$('#txtBookType').val(rowData.bookType);
		$('#txtQuantity').val(rowData.quantity);

		initSelect2('#editCustomerRequestModal');

		var myModal = new bootstrap.Modal(document.getElementById('editCustomerRequestModal'));
		myModal.show();
	}).fail(() => Swal.fire("Error", "Could not load the edit form.", "error"));
});

// Handle Edit Submit
$(document).on('submit', '#editRequestForm', function (e) {
	e.preventDefault();
	const $form = $(this);

	if (!this.checkValidity()) {
		$form.addClass('was-validated');
		return;
	}

	$.post('@Url.Action("UpdateRequest", "CustomerRequest")', $form.serialize())
		.done(function (res) {
			if (res.success) {
				bootstrap.Modal.getInstance(document.getElementById('editCustomerRequestModal')).hide();
				dataTable.ajax.reload();
				Swal.fire("Updated!", "Request updated successfully.", "success");
			} else {
				Swal.fire("Error", res.message || "Error updating request.", "error");
			}
		});
});

// --- 4. DELETE REQUEST LOGIC ---
$('#requestsTable').on('click', '.delete-btn', function () {
	const requestId = $(this).data('id');
	$.get('/CustomerRequests/GetDeleteCustomerRequestsModal', function (response) {
		$("#modalContainer").html(response);
		$('#deleteRequestId').val(requestId);

		var myModal = new bootstrap.Modal(document.getElementById('deleteReasonModal'));
		myModal.show();
	});
});

$(document).on('click', '#confirmDeleteBtn', function () {
	const reason = $('#deleteReasonText').val().trim();
	const requestId = $('#deleteRequestId').val();
	const token = $('input[name="__RequestVerificationToken"]').val();

	if (!reason) {
		$('#deleteReasonText').addClass('is-invalid');
		return;
	}

	$.post('@Url.Action("DeleteRequest", "CustomerRequest")', {
		id: requestId,
		reason: reason,
		__RequestVerificationToken: token
	}).done(function (res) {
		if (res.success) {
			bootstrap.Modal.getInstance(document.getElementById('deleteReasonModal')).hide();
			dataTable.ajax.reload();
			Swal.fire("Deleted!", "Request has been removed.", "success");
		}
	});
});

// --- 5. SHARED HELPERS & ACCOUNT SEARCH ---
function initSelect2(parentSelector) {
	$(parentSelector + ' select').select2({
		theme: 'bootstrap-5',
		width: '100%',
		dropdownParent: $(parentSelector)
	});
}

// Manual refresh button for the datatable
$('#refreshTableBtn').on('click', () => dataTable.ajax.reload());

// Verify Account Name
$(document).on('click', '#searchAccountBtn', function (e) {
	e.preventDefault(); // Stop any default form action
	var branchId = $("#txtAccountBranchName").val();
	var accountNumber = $('#txtAccountNumber').val();

	$.ajax({
		url: "/CustomerRequests/GetVerifiedAccount",
		type: 'GET',
		data: {
			branchId: branchId,
			accountNumber: accountNumber
		},
		success: function (response) {
			if (response.success) {
				$('#txtT24CustomerName').val(response.data.customerName);
				$('#txtModifiedCustomerName').val(response.modifiedName1);
				$('#txtModifiedCustomerName2').val(response.modifiedName2);

				Swal.fire({
					icon: 'success',
					title: 'Success',
					text: response.message,
					confirmButtonColor: '#3085d6'
				});
			} else {
				Swal.fire({
					icon: 'warning',
					title: 'Verification Failed',
					text: response.message,
					confirmButtonColor: '#d33'
				});
			}
		},
		error: function (xhr, status, error) {
			Swal.fire({
				icon: 'error',
				title: 'Error',
				text: 'Something went wrong: ' + error,
				confirmButtonColor: '#d33'
			});
		}
	});
});

// Clear the verified name whenever the account number or branch changes
$('#txtAccountNumber, #txtAccountBranchName').on('input change', function () {
	var $nameField = $('#txtT24CustomerName');

	// Only clear if it actually has a value to avoid unnecessary jumps
	if ($nameField.val() !== "") {
		$nameField.val("");

		// Optional: Add a visual hint that they need to re-verify
		$nameField.addClass('is-invalid');
	}
});

// Clear form fields when "Clear Form" button is clicked
$(document).on('click', '#clearFormBtn', function (e) {
	$('#txtAccountBranchName').val("").trigger("change");
	$('#txtBookType').val("").trigger("change");
});