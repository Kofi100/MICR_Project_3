

// Snapshot of the latest data returned by the last search
var loadedUserSnapshot = null;
var bypassMismatchCheck = false;

// Users dropdown
$('#userDropdown').select2({
	theme: 'bootstrap-5',
	placeholder: '-- Select User --',
	width: '100%',
	minimumResultsForSearch: 0
});

// Status dropdown with colored dots
$('#txtStatus').select2({
	theme: 'bootstrap-5',
	width: '100%',
	minimumResultsForSearch: 0,
	templateResult: formatStatus,
	templateSelection: formatStatus
});

//Reset Button  
$('#btnReset').on('click', function () {
	$('#fullName').val('');
	$('#bank').val('');
	$('#branch').val('');
	$('#txtStatus').val('').trigger('change');
})

function formatStatus(state) {
	if (!state.id) return state.text;

	let color =
		state.id === 'Active' ? 'bg-success' :
			state.id === 'Inactive' ? 'bg-danger' :
				'bg-warning';

	return $(`
                    <span class="d-flex align-items-center gap-2">
                        <span class="rounded-circle ${color}" style="width:10px;height:10px;"></span>
                        ${state.text}
                    </span>
                `);
}

// Load users initially
$.get('/RCB/GetUsers', function (users) {
	$.each(users, function (i, user) {
		$('#userDropdown').append(
			`<option value="${user.id}">${user.name}</option>`
		);
	});
	// Ensure Select2 knows about the new options
	$('#userDropdown').trigger('change');
});

$("#refreshUserBtn").on('click', function () {

	$('#userDropdown').val('').trigger('change');
	$('#userDropdown').empty().append('<option value="">-- Select User --</option>');


	// Load users initially
	$.get('/RCB/GetUsers', function (users) {
		$.each(users, function (i, user) {
			$('#userDropdown').append(
				`<option value="${user.id}">${user.name}</option>`
			);
		});

		$('#fullName').val('');
		$('#bank').val('');
		$('#branch').val('');
		$('#txtStatus').trigger('change');

		// Ensure Select2 knows about the new options


		$('#userDropdown').trigger('change');
		sweetAlertPopup("Success", "User list refreshed successfully.", "success");
	});
});


// Load user details on button click
$('#searchUserBtn').on('click', function () {
	// Read value from the dropdown, not the button
	let userId = $('#userDropdown').val();
	if (!userId) {
		Swal.fire({
			icon: 'warning',
			title: 'Action Needed',
			text: 'Please select a user first.'
		});
		return;
	}

	$.get('/RCB/GetUserDetails', { userId: userId }, function (data) {
		// Populate fields
		$('#fullName').val(data.fullName || '');
		$('#bank').val(data.currentBank || data.bank || '');
		$('#branch').val(data.currentBranch || data.branch || '');
		$('#txtStatus').val(data.status).trigger('change');

		// Save snapshot for later comparison
		loadedUserSnapshot = {
			userId: String(userId),
			fullName: data.fullName || '',
			bank: data.currentBank || data.bank || '',
			branch: data.currentBranch || data.branch || '',
			status: data.status || ''
		};
	}).fail(function () {
		//console.error('Failed to load user details for', userId);
		sweetAlertPopup("Error", "Failed to load user details", "error");
	});
});

// Compare two user snapshots
function snapshotsEqual(a, b) {
	if (!a || !b) return false;
	return String(a.fullName || '') === String(b.fullName || '')
		&& String(a.bank || '') === String(b.bank || '')
		&& String(a.branch || '') === String(b.branch || '')
		&& String(a.status || '') === String(b.status || '');
}

// Intercept form submit
$('#userStatusForm').on('submit', function (e) {
	e.preventDefault();
	var form = this;

	// Check browser validation for all required fields
	if (!form.checkValidity()) {
		form.reportValidity();
		return;
	}

	var userId = $('#userDropdown').val();
	var status = $('#txtStatus').val();
	// Additional validation check
	if (!userId) {
		Swal.fire({
			icon: 'warning',
			title: 'Action Needed',
			text: 'Please select a user before submitting.',
			allowOutsideClick: false,
			allowEscapeKey: false
		});
		return;
	}

	if (!status) {
		Swal.fire({
			icon: 'warning',
			title: 'Action Needed',
			text: 'Please select a status.',
			allowOutsideClick: false,
			allowEscapeKey: false
		});
		return;
	}

	submitUserStatusAjax();
});

// Optional: auto-load when selection changes
$('#userDropdown').on('select2:select', function () {
	$('#searchUserBtn').click();
});

function submitUserStatusAjax() {

	$.ajax({
		url: $('#userStatusForm').attr('action'),
		type: 'POST',
		data: $('#userStatusForm').serialize(),
		headers: {
			'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
		},
		success: function () {
			Swal.fire({
				title: "Status Updated!",
				text: "User status has been successfully updated!",
				icon: "success",
				allowOutsideClick: false,
				allowEscapeKey: false
			});
		},
		error: function (xhr) {
			console.error('Status update request failed.', xhr);
			Swal.fire({
				title: "Update Failed!",
				text: "The system could not update the user status. Please try again.",
				icon: "error",
				allowOutsideClick: false,
				allowEscapeKey: false
			})
				;
		}
	});
}