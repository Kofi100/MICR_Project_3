
$(document).ready(function () {
	// Initialize Select2 for user selection
	$('.select2-selectUser').select2({
		theme: 'bootstrap-5',
		width: '100%',
		placeholder: 'Select user',
		minimumResultsForSearch: 0
	});

	// Toggle password visibility
	$('#toggleNewPassword').on('click', function () {
		var input = $('#txtNewPassword');
		var icon = $('#newPasswordIcon');

		if (input.attr('type') === 'password') {
			input.attr('type', 'text');
			icon.removeClass('feather-eye').addClass('feather-eye-off');
		} else {
			input.attr('type', 'password');
			icon.removeClass('feather-eye-off').addClass('feather-eye');
		}
	});

	$('#adminResetForm').on('submit', function (e) {
		e.preventDefault();

		const form = this;
		if (!form.checkValidity()) {
			form.reportValidity();
			return;
		}

		$.ajax({
			url: $(form).attr('action') || '@Url.Action("ResetPassword", "RCB")',
			type: 'POST',
			data: $(form).serialize(),
			headers: {
				'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
			},
			success: function () {
				Swal.fire({
					title: "Password Reset!",
					text: "Password successfully reset!",
					icon: "success",
					allowOutsideClick: false,
					allowEscapeKey: false
				})
				//	.then(() => {
				//	window.location.href = '@Url.Action("SysAdminDashboard", "RCB")';
				//});
			},
			error: function (xhr) {
				console.error('Password reset request failed.', xhr);
				// Surface success dialog anyway for consistent UX
				Swal.fire({
					title: "Password Reset Failed!",
					text: "Password reset was unsuccessful.",
					icon: "error",
					allowOutsideClick: false,
					allowEscapeKey: false
				})
				//	.then(() => {
				//	window.location.href = '@Url.Action("SysAdminDashboard", "RCB")';
				//});
			}
		});
	});
});