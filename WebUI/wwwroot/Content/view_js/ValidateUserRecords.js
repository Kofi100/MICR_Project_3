let pendingRecordId = null;
const previewModal = new bootstrap.Modal(document.getElementById('previewRecordModal'));
const declineModal = new bootstrap.Modal(document.getElementById('declineReasonModal'));

// Initialize Select2
$('#bankFilterDropdown').select2({
	theme: 'bootstrap-5',
	placeholder: 'All Banks',
	width: '100%'
});

loadBankFilter();
loadPendingRecords();

$('#applyFilterBtn, #refreshBtn').on('click', function () {
	loadPendingRecords();
	sweetAlertPopup("Success", "Pending records loaded successfully.", "success");
});

function loadPendingRecords() {
	const bankFilter = $('#bankFilterDropdown').val();
	$.get('@Url.Action("GetPendingRecords", "ValidateUserRecords")', { bankFilter: bankFilter }, function (records) {
		const $tbody = $('#recordsTableBody');
		$tbody.empty();
		$('#recordCount').text(records.length + ' records');

		if (records.length === 0) {
			$tbody.append(`<tr><td colspan="6" class="text-center py-4"><div class="text-muted"><i class="feather-inbox display-1"></i><p>No pending records found.</p></div></td></tr>`);
			return;
		}

		records.forEach(function (record) {
			$tbody.append(`
							<tr>
								<td>${record.bankName}</td>
								<td>${record.accountNumber}</td>
								<td>${record.bookType}</td>
								<td>${record.numberOfCopies}</td>
								<td>${record.branch || ''}</td>
								<td class="text-end">
									<button type="button" class="btn btn-sm btn-primary preview-btn" data-id="${record.id}">
										<i class="feather-eye me-1"></i> Preview
									</button>
								</td>
							</tr>
						`);
		});

		$('.preview-btn').on('click', function () {
			showPreviewModal($(this).data('id'));
		});
	});
}

function showPreviewModal(recordId) {
	$.get('@Url.Action("GetRecordDetails", "ValidateUserRecords")', { id: recordId }, function (record) {
		if (record && record.success === false) {
			sweetAlertPopup("Error", record.message || "Record not found.", "error");
			return;
		}

		$('#preview_recordId').val(record.id);
		$('#preview_bankName').val(record.bankName);
		$('#preview_accountNumber').val(record.accountNumber);
		$('#preview_accountName').val(record.accountName);
		$('#preview_accountType').val(record.accountType);
		$('#preview_transactionCode').val(record.transactionCode);
		$('#preview_bookType').val(record.bookType);
		$('#preview_numberOfCopies').val(record.numberOfCopies);
		$('#preview_quantity').val(record.quantity);
		$('#preview_branch').val(record.branch || '');
		previewModal.show();
	});
}

$('#approveBtn').on('click', function () {
	const id = $('#preview_recordId').val();

	Swal.fire({
		title: 'Confirm Approval',
		text: "Are you sure you want to approve this request?",
		icon: 'question',
		showCancelButton: true,
		confirmButtonColor: '#28a745',
		cancelButtonColor: '#6c757d',
		confirmButtonText: 'Yes, Approve It'
	}).then((result) => {
		if (result.isConfirmed) {
			$.ajax({
				url: '@Url.Action("ApproveRecord", "ValidateUserRecords")',
				type: 'POST',
				data: { id: id, __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val() },
				success: function (response) {
					if (response.success) {
						previewModal.hide();
						loadPendingRecords();
						sweetAlertPopup("Approved!", "The record has been moved to the next stage.", "success");
					} else {
						sweetAlertPopup("Error", response.message || "Approval failed.", "error");
					}
				}
			});
		}
	});
});

$('#declineBtn').on('click', function () {
	pendingRecordId = $('#preview_recordId').val();
	previewModal.hide();
	$('#previewRecordModal').one('hidden.bs.modal', function () {
		$('#declineReasonText').val('').removeClass('is-invalid');
		declineModal.show();
	});
});

$('#declineReasonText').on('input', function () {
	if ($(this).val().trim() !== '') {
		$(this).removeClass('is-invalid');
	}
});

$('#confirmDeclineBtn').on('click', function () {
	const reason = $('#declineReasonText').val().trim();

	if (!reason) {
		$('#declineReasonText').addClass('is-invalid');
		return false;
	}

	const $btn = $(this);
	$btn.prop('disabled', true).html('<i class="feather-loader fa-spin me-2"></i>Declining...');

	$.ajax({
		url: '@Url.Action("DeclineRecord", "ValidateUserRecords")',
		type: 'POST',
		data: {
			id: pendingRecordId,
			reason: reason,
			__RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
		},
		success: function (response) {
			if (response.success) {
				declineModal.hide();
				loadPendingRecords();
				sweetAlertPopup("Record Declined", "The request has been rejected successfully.", "success");
			} else {
				sweetAlertPopup("Error", response.message || "Could not decline record.", "error");
			}
		},
		error: function () {
			sweetAlertPopup("System Error", "Connection to the server failed.", "error");
		},
		complete: function () {
			$btn.prop('disabled', false).html('<i class="feather-x me-2"></i>Confirm Decline');
		}
	});
});

function loadBankFilter() {
	$.get('@Url.Action("GetBankNames", "ValidateUserRecords")', function (banks) {
		const $dropdown = $('#bankFilterDropdown');
		$dropdown.empty().append('<option value="">All Banks</option>');
		banks.forEach(b => $dropdown.append(new Option(b.text, b.value)));
	});
}
