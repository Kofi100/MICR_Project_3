$(document).ready(function () {
    // Toggle password visibility function
    function togglePasswordVisibility(inputId, iconId) {
        var input = $(inputId);
        var icon = $(iconId);

        if (input.attr('type') === 'password') {
            input.attr('type', 'text');
            icon.removeClass('feather-eye').addClass('feather-eye-off');
        } else {
            input.attr('type', 'password');
            icon.removeClass('feather-eye-off').addClass('feather-eye');
        }
    }

    // Old password toggle
    $('#toggleOldPassword').on('click', function () {
        togglePasswordVisibility('#txtOldPassword', '#oldPasswordIcon');
    });

    // New password toggle
    $('#toggleNewPassword').on('click', function () {
        togglePasswordVisibility('#txtNewPassword', '#newPasswordIcon');
    });

    // Confirm password toggle
    $('#toggleConfirmPassword').on('click', function () {
        togglePasswordVisibility('#txtConfirmPassword', '#confirmPasswordIcon');
    });

    $('#userSelfPasswordChangeForm').on('submit', function (e) {
        e.preventDefault();

        const form = this;

        // Clear previous inline errors
        $('#txtOldPasswordError').hide().text('');
        $('#txtNewPasswordError').hide().text('');
        $('#txtConfirmPasswordError').hide().text('');
        $('#formValidationSummary').addClass('d-none').text('');

        // Check browser validation for all required fields
        if (!form.checkValidity()) {
            form.reportValidity();
            return;
        }

        // Check if passwords match
        var newPassword = $('#txtNewPassword').val();
        var confirmPassword = $('#txtConfirmPassword').val();

        if (newPassword !== confirmPassword) {
            // show inline error on confirm field
            $('#txtConfirmPasswordError').text('Passwords do not match.').show();
            Swal.fire({
                icon: 'error',
                title: 'Passwords Do Not Match',
                text: 'Please ensure both password fields match.',
                allowOutsideClick: false,
                allowEscapeKey: false
            });
            return;
        }

        // All validations passed, proceed with AJAX
        $.ajax({
            url: $(form).attr('action') || '@Url.Action("SysAdminSelfPasswordChange", "RCB")',
            type: 'POST',
            data: $(form).serialize(),
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            success: function () {
                Swal.fire({
                    title: "Success!",
                    text: "Password changed successfully.",
                    icon: "success",
                    allowOutsideClick: false,
                    allowEscapeKey: false
                }).then(() => {
                    window.location.href = '@Url.Action("SysAdminDashboard", "RCB")';
                });
            },
            error: function (xhr) {
                console.error('Self password change request failed.', xhr);
                // Optionally surface server-side validation into the summary container
                var msg = "Password change failed. Please try again.";
                try {
                    var json = JSON.parse(xhr.responseText || '{}');
                    if (json && json.message) msg = json.message;
                } catch (e) { /* ignore parse errors */ }

                $('#formValidationSummary').removeClass('d-none').text(msg);

                Swal.fire({
                    title: "Error!",
                    text: msg,
                    icon: "error",
                    allowOutsideClick: false,
                    allowEscapeKey: false
                }).then(() => {
                    window.location.href = '@Url.Action("SysAdminDashboard", "RCB")';
                });
            }
        });
    });
});