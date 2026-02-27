// 4. DELETE (Event Delegation) - Modal-based with mandatory reason (Replicated from Supervisor)
var currentDeleteRequestId = null;
var deleteReasonModal = null;

// Initialize the Delete Reason Modal instance
var deleteModalElement = document.getElementById('deleteReasonModal');
if (deleteModalElement) {
	deleteReasonModal = new bootstrap.Modal(deleteModalElement, {
		backdrop: 'static',
		keyboard: false
	});
}

// Delete button click - Show the reason modal instead of SweetAlert
$('#requestsTable').on('click', '.delete-btn', function () {
	const requestId = $(this).data('id');
	console.log('Delete clicked for ID:', requestId);

	// Store the request ID and clear previous reason text
	currentDeleteRequestId = requestId;
	$('#deleteRequestId').val(requestId);
	$('#deleteReasonText').val('').removeClass('is-invalid is-valid');

	// Show the delete reason modal
	if (deleteReasonModal) {
		deleteReasonModal.show();
	}
});

// Confirm Delete button handler (in the Delete Reason Modal)
$('#confirmDeleteBtn').off('click').on('click', function (e) {
	e.preventDefault();
	e.stopPropagation();

	var reason = $('#deleteReasonText').val().trim();
	var requestId = $('#deleteRequestId').val();

	// Validate that reason is not empty
	if (!reason || reason === '') {
		$('#deleteReasonText').addClass('is-invalid');
		return;
	}

	// Remove invalid class if validation passes
	$('#deleteReasonText').removeClass('is-invalid').addClass('is-valid');

	// Get anti-forgery token
	const antiForgeryToken = $('input[name="__RequestVerificationToken"]').first().val();

	if (!antiForgeryToken) {
		// Close modal first
		if (deleteReasonModal) {
			deleteReasonModal.hide();
		}
		$('#deleteReasonModal').one('hidden.bs.modal', function () {
			$('.modal-backdrop').remove();
			$('body').removeClass('modal-open').css({ 'overflow': '', 'padding-right': '' });
			
			Swal.fire({
				icon: 'error',
				title: 'Error',
				text: 'Security token not found. Please refresh the page.',
				allowOutsideClick: false,
				allowEscapeKey: false
			});
		});
		return;
	}

	// Close the delete reason modal
	if (deleteReasonModal) {
		deleteReasonModal.hide();
	}

	// Wait for modal to be fully hidden before executing AJAX
	$('#deleteReasonModal').one('hidden.bs.modal', function () {
		// Clean up any leftover backdrops
		$('.modal-backdrop').remove();
		$('body').removeClass('modal-open').css({ 'overflow': '', 'padding-right': '' });

		// Execute the delete request with reason
		$.ajax({
			url: '@Url.Action("DeleteRequest", "CustomerRequest")',
			type: 'POST',
			data: {
				id: requestId,
				reason: reason,
				__RequestVerificationToken: antiForgeryToken
			},
			dataType: 'json',
			headers: {
				'RequestVerificationToken': antiForgeryToken
			}
		})
		.done(function (res) {
			console.log('Delete response:', res);
			if (res.success) {
				dataTable.ajax.reload();
				Swal.fire({
					title: 'Deleted!',
					text: 'Request deleted successfully.',
					icon: 'success',
					allowOutsideClick: false,
					allowEscapeKey: false
				});
			} else {
				Swal.fire({
					icon: 'error',
					title: 'Action Denied',
					text: res.message || 'Error deleting request.',
					allowOutsideClick: false,
					allowEscapeKey: false
				});
			}
		})
		.fail(function () {
			Swal.fire({
				icon: 'error',
				title: 'Action Denied',
				text: 'Error deleting request. Please try again.',
				allowOutsideClick: false,
				allowEscapeKey: false
			});
		});
	});
});

// Clear validation on textarea input
$('#deleteReasonText').on('input', function () {
	if ($(this).val().trim() !== '') {
		$(this).removeClass('is-invalid').addClass('is-valid');
	}
});

// Clean up modal backdrop when modal is closed via Cancel or X button
$('#deleteReasonModal').on('hidden.bs.modal', function () {
	$('.modal-backdrop').remove();
	$('body').removeClass('modal-open').css({ 'overflow': '', 'padding-right': '' });
	$('#deleteReasonText').val('').removeClass('is-invalid is-valid');
	currentDeleteRequestId = null;
});
