$(document).ready(function () {

	var customerRequestModal = null;
	var declineReasonModal = null;
	var currentCustomerRequestId = null;

	var customerRequestModalElement = document.getElementById('authorizeCustomerRequestModal');
	if (customerRequestModalElement) {
		customerRequestModal = new bootstrap.Modal(customerRequestModalElement);
	}

	var declineReasonModalElement = document.getElementById('declineCustomerRequestReasonModal');
	if (declineReasonModalElement) {
		declineReasonModal = new bootstrap.Modal(declineReasonModalElement);
	}

	var $customerRequestsBody = $('#authorizeCustomerRequestsTableBody');
	var statusClasses = {
		Pending: 'bg-warning',
		Approved: 'bg-success',
		Declined: 'bg-danger'
	};

	// 1. Initialize DataTable
	const table = $('#customerRequestsDataTable').DataTable({
		ajax: {
			url: '@Url.Action("GetSupervisorRequests", "RCB")',
			dataSrc: ''
		},
		columns: [
			{ data: 'accountNumber', className: 'fw-bold' },
			{ data: 'accountName' },
			{ data: 'bookType' },
			{ data: 'quantity', className: 'text-center' },
			{
				data: 'status',
				render: function (data) {
					let badge = 'bg-soft-warning text-warning';
					if (data === 'Approved') badge = 'bg-soft-success text-success';
					if (data === 'Declined') badge = 'bg-soft-danger text-danger';
					return `<span class="badge ${badge} text-uppercase">${data}</span>`;
				}
			},
			{
				data: null,
				orderable: false,
				className: 'text-end',
				render: function (data, type, row) {
					// Pass the whole row object to the preview function
					return `<button class="btn btn-sm btn-primary" onclick='showPreviewRecord(${JSON.stringify(row)})'>
									<i class="feather-eye me-1"></i> Preview
								</button>`;
				}
			}
		],
		pageLength: 25,
		order: [[0, 'desc']]
	});

	// 2. Map Workflow Data to Preview Modal
	window.showPreviewRecord = function (record) {
		currentCustomerRequestId = record.id;

		// IDs must match those in _PreviewModal.cshtml
		$('#req_accountNumber').val(record.accountNumber);
		$('#req_accountName').val(record.accountName);
		$('#req_bookType').val(record.bookType);
		$('#req_quantity').val(record.quantity);
		$('#req_numberOfCopies').val(record.numberOfCopies);
		$('#req_accountType').val(record.accountType);
		$('#req_transactionCode').val(record.transactionCode);

		// Handling the Transfer Context
		$('#req_accountBranch').val(record.accountBranch || record.branch);
		$('#req_requestingBranch').val(record.requestingBranch);

		customerRequestModal.show();
	};

	// 3. Authorization with SweetAlert2
	$('#approveCustomerRequestBtn').on('click', function () {
		const id = currentCustomerRequestId;

		Swal.fire({
			title: 'Confirm Authorization',
			text: "Authorize this request for processing?",
			icon: 'question',
			showCancelButton: true,
			confirmButtonText: 'Yes, Authorize'
		}).then((result) => {
			if (result.isConfirmed) {
				$.post('@Url.Action("AuthorizeRequest", "RCB")', {
					id: id,
					__RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
				}, function (response) {
					if (response.success) {
						customerRequestModal.hide();
						table.ajax.reload();
						sweetalert2popup("Authorized", response.message, "success");
					}
				});
			}
		});
	});



	// Manual Refresh Functionality
	$('#refreshDataTableBtn').on('click', function () {
		const $btn = $(this);
		$btn.prop('disabled', true).html('<i class="feather-loader fa-spin me-2"></i>Syncing...');

		table.ajax.reload(function () {
			$btn.prop('disabled', false).html('<i class="feather-refresh-cw me-2"></i>Refresh Data');
			sweetalert2popup("Updated", "Table data synchronized with server.", "success");
		}, false); // 'false' maintains the current pagination page
	});



	function loadCustomerRequests() {
		$.get('@Url.Action("GetSupervisorRequests", "RCB")', function (customerRequests) {
			$customerRequestsBody.empty();
			if (!customerRequests || customerRequests.length === 0) {
				$customerRequestsBody.append(`
							<tr class="empty-state">
								<td colspan="6" class="text-center py-4">
									<div class="text-muted">
										<i class="feather-inbox display-1"></i>
										<p>No customer requests found.</p>
									</div>
								</td>
							</tr>
						`);
				return;
			}

			customerRequests.forEach(function (request) {
				var statusClass = statusClasses[request.status] || 'bg-warning';
				$customerRequestsBody.append(`
							<tr data-request-id="${request.id}" data-status="${request.status}">
								<td>${request.accountNumber}</td>
								<td>${request.accountName}</td>
								<td>${request.bookType}</td>
								<td>${request.quantity}</td>
								<td>
									<span class="badge ${statusClass}" data-request-status="${request.id}">${request.status}</span>
								</td>
								<td class="text-end">
									<div class="d-flex justify-content-end">
										<button class="btn btn-sm btn-primary preview-customer-request-btn"
												data-id="${request.id}"
												data-account-number="${request.accountNumber}"
												data-account-name="${request.accountName}"
												data-book-type="${request.bookType}"
												data-quantity="${request.quantity}"
												data-number-of-copies="${request.numberOfCopies}"
												data-account-type="${request.accountType}"
												data-transaction-code="${request.transactionCode}"
												data-account-branch="${request.accountBranch}"
												data-requesting-branch="${request.requestingBranch}">
											<i class="feather-eye me-1"></i> Preview
										</button>
									</div>
								</td>
							</tr>
						`);
			});
		});
	}

	loadCustomerRequests();

	$(document).on('click', '.preview-customer-request-btn', function (e) {
		e.preventDefault();
		e.stopPropagation();

		var $btn = $(this);
		currentCustomerRequestId = $btn.data('id');

		$('#req_accountNumber').val($btn.data('account-number'));
		$('#req_accountName').val($btn.data('account-name'));
		$('#req_bookType').val($btn.data('book-type'));
		$('#req_numberOfCopies').val($btn.data('number-of-copies'));
		$('#req_accountType').val($btn.data('account-type'));
		$('#req_transactionCode').val($btn.data('transaction-code'));
		$('#req_accountBranch').val($btn.data('account-branch'));
		$('#req_requestingBranch').val($btn.data('requesting-branch'));
		$('#req_quantity').val($btn.data('quantity'));

		if (customerRequestModal) {
			customerRequestModal.show();
		}
	});

	// $('#approveCustomerRequestBtn').off('click').on('click', function (e) {
	//     e.preventDefault();
	//     e.stopPropagation();

	//     if (!currentCustomerRequestId) {
	//         return;
	//     }

	//     Swal.fire({
	//         title: 'Approve Request?',
	//         text: 'Are you sure you want to authorize this customer request?',
	//         icon: 'question',
	//         showCancelButton: true,
	//         confirmButtonText: 'Yes, approve',
	//         cancelButtonText: 'Cancel',
	//         confirmButtonColor: '#3b5998',
	//         cancelButtonColor: '#6c757d',
	//         allowOutsideClick: false,
	//         allowEscapeKey: false
	//     }).then(function (result) {
	//         if (!result.isConfirmed) {
	//             return;
	//         }

	//         $.ajax({
	//             url: '/RCB/ApproveCustomerRequest',
	//             type: 'POST',
	//             dataType: 'json',
	//             data: {
	//                 id: currentCustomerRequestId,
	//                 __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
	//             },
	//             success: function (response) {
	//                 if (response && response.success) {
	//                     updateRequestStatus(currentCustomerRequestId, 'Approved');

	//                     if (customerRequestModal) {
	//                         customerRequestModal.hide();
	//                     }

	//                     Swal.fire({
	//                         title: 'User Authorization Successful',
	//                         text: 'The request has been approved and synchronized.',
	//                         icon: 'success',
	//                         confirmButtonColor: '#3b5998',
	//                         allowOutsideClick: false,
	//                         allowEscapeKey: false
	//                     });
	//                 } else {
	//                     Swal.fire({
	//                         title: 'Action Failed',
	//                         text: response && response.message ? response.message : 'Could not approve the request at this time.',
	//                         icon: 'error',
	//                         confirmButtonColor: '#d33',
	//                         allowOutsideClick: false,
	//                         allowEscapeKey: false
	//                     });
	//                 }
	//             },
	//             error: function () {
	//                 Swal.fire({
	//                     title: 'Action Failed',
	//                     text: 'Could not approve the request at this time.',
	//                     icon: 'error',
	//                     confirmButtonColor: '#d33',
	//                     allowOutsideClick: false,
	//                     allowEscapeKey: false
	//                 });
	//             }
	//         });
	//     });
	// });

	// Approve Button Logic
	$('#approveCustomerRequestBtn').on('click', function () {
		// Show loading state
		const $btn = $(this);
		$btn.prop('disabled', true).html('<i class="feather-loader fa-spin me-2"></i>Processing...');

		$.ajax({
			url: '@Url.Action("RCBSupervisorAuthorizeRequest", "RCB")',
			type: 'POST',
			data: {
				id: currentCustomerRequestId,
				__RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
			},
			success: function (response) {
				if (response.success) {
					customerRequestModal.hide();

					// Show SweetAlert2 Success Popup
					Swal.fire({
						title: 'Authorized!',
						text: 'The customer request has been successfully approved.',
						icon: 'success',
						confirmButtonColor: '#3085d6'
					});

					// Refresh table here
					// loadCustomerRequests();
					table.ajax.reload();
				} else {
					Swal.fire('Error', response.message || 'Authorization failed.', 'error');
				}
			},
			error: function () {
				Swal.fire('Error', 'A system error occurred. Please try again.', 'error');
			},
			complete: function () {
				$btn.prop('disabled', false).html('Authorize');
			}
		});
	});


	// $('#declineCustomerRequestBtn').off('click').on('click', function (e) {
	//     e.preventDefault();
	//     e.stopPropagation();

	//     if (!currentCustomerRequestId) {
	//         return;
	//     }

	//     if (customerRequestModal) {
	//         customerRequestModal.hide();
	//     }

	//     $('#declineCustomerRequestReasonText').val('').removeClass('is-invalid');

	//     if (declineReasonModal) {
	//         declineReasonModal.show();
	//     }
	// });

	$('#declineCustomerRequestBtn').on('click', function () {
		if (!customerRequestModal || !declineReasonModal) {
			return;
		}

		customerRequestModal.hide();
		$('#authorizeCustomerRequestModal').one('hidden.bs.modal', function () {
			$('#declineCustomerRequestReasonText').val('').removeClass('is-invalid');
			declineReasonModal.show();
		});
	});

	$('#declineCustomerRequestReasonText').on('input', function () {
		if ($(this).val().trim() !== '') {
			$(this).removeClass('is-invalid');
		}
	});

	$('#confirmDeclineCustomerRequestBtn').on('click', function () {
		var reason = $('#declineCustomerRequestReasonText').val().trim();
		if (!reason) {
			$('#declineCustomerRequestReasonText').addClass('is-invalid');
			return;
		}

		var $btn = $(this);
		$btn.prop('disabled', true).html('<i class="feather-loader fa-spin me-2"></i>Declining...');

		$.ajax({
			url: '@Url.Action("RCBSupervisorDeclineRequest", "RCB")',
			type: 'POST',
			data: {
				id: currentCustomerRequestId,
				reason: reason,
				__RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
			},
			success: function (response) {
				if (response.success) {
					declineReasonModal.hide();
					loadCustomerRequests();
					Swal.fire('Declined', 'The request has been rejected.', 'success');
				} else {
					Swal.fire('Error', response.message || 'Decline failed. Please try again.', 'error');
				}
			},
			error: function () {
				Swal.fire('Error', 'A system error occurred. Please try again.', 'error');
			},
			complete: function () {
				$btn.prop('disabled', false).html('<i class="feather-x me-2"></i>Confirm Decline');
			}
		});
	});
});