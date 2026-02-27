// State
var currentReviewUserId = null;
var currentReviewUserName = '';
var reviewModalInstance = null;

// Remove leftover backdrops
$('.modal-backdrop').remove();
$('body').removeClass('modal-open modal-blur-active').css({ overflow: '', 'padding-right': '' });

// DataTable reference if present (initialized inside _Table.cshtml)
var dataTable = $.fn.DataTable.isDataTable('#usersTable') ? $('#usersTable').DataTable() : null;

// Render single user row (matches markup in _Table.cshtml)
function renderUserRow(u) {
	var status = u.status || 'Pending';
	var badgeClass = {
		'Pending': 'bg-warning',
		'Approved': 'bg-success',
		'Declined': 'bg-danger'
	}[status] || 'bg-secondary';

	return `
				<tr class="single-item">
					<td>
						<div class="item-checkbox ms-1">
							<div class="custom-control custom-checkbox">
								<input type="checkbox" class="custom-control-input checkbox" id="checkBox_${u.id}">
								<label class="custom-control-label" for="checkBox_${u.id}"></label>
							</div>
						</div>
					</td>
					<td>
						<a href="javascript:void(0)" class="hstack gap-3">
							<div class="avatar-image avatar-md">${u.avatarHtml || ''}</div>
							<div>
								<span class="text-truncate-1-line">${u.fullName}</span>
								<small class="fs-12 fw-normal text-muted">${u.email || ''}</small>
							</div>
						</a>
					</td>
					<td>${u.bank || ''}</td>
					<td>${u.branch || ''}</td>
					<td><span class="badge ${badgeClass}" data-status-badge="${u.id}">${status}</span></td>
					<td>
						<div class="users-actions-cell hstack gap-2 justify-content-end">
							<button type="button" 
									class="btn btn-primary btn-sm preview-btn"
									data-id="${u.id}"
									data-fullname="${escapeHtml(u.fullName)}"
									data-email="${escapeHtml(u.email || '')}"
									data-role="${escapeHtml(u.role || 'NormalUser')}"
									data-bank="${escapeHtml(u.bank || '')}"
									data-branch="${escapeHtml(u.branch || '')}"
									data-status="${escapeHtml(status)}">
								<i class="feather feather-eye me-1"></i> Preview
							</button>
						</div>
					</td>
				</tr>
			`;
}

// Escape helper for attributes
function escapeHtml(s) {
	return String(s || '').replace(/"/g, '&quot;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
}

// Load pending users from server and populate table
function loadPendingUsers() {
	return $.get('/RCB/GetPendingUsers')
		.then(function (users) {
			if (!Array.isArray(users)) users = users || [];

			var html = users.map(u => {
				// Optional avatar: initials
				u.avatarHtml = `<div class="avatar-image avatar-md ${u.avatarClass || ''}">${getInitials(u.fullName)}</div>`;
				return renderUserRow(u);
			}).join('');

			$('#usersTableBody').html(html);

			// If DataTable is active, re-draw to pick up new DOM rows
			if (dataTable) {
				try {
					dataTable.rows().invalidate('dom');
					dataTable.draw(false);
				} catch (e) {
					// fallback: destroy & reinit if necessary (rare)
					console.warn('DataTable redraw failed, attempting reinit', e);
					try {
						dataTable.destroy();
						// The inline DataTable init in _Table.cshtml will still be present; trigger a page reload if needed
					} catch (err) { /* ignore */ }
				}
			}
		})
		.fail(function (xhr) {
			console.error('Failed to load pending users', xhr);
			Swal.fire('Error', 'Failed to load users. Check network or server.', 'error');
		});
}

// Initial load
loadPendingUsers();

// Refresh button
$('#refreshUserBtn').off('click').on('click', function () {
	var $btn = $(this).prop('disabled', true);
	loadPendingUsers().always(function () {
		$btn.prop('disabled', false);
		sweetalert2popup && typeof sweetalert2popup === 'function'
			? sweetalert2popup('Success', 'User list refreshed successfully', 'success')
			: Swal.fire('Success', 'User list refreshed successfully', 'success');
	});
});

// Delegated preview button handler
$(document).off('click', '.preview-btn').on('click', '.preview-btn', function (e) {
	e.preventDefault();
	var $b = $(this);

	var userData = {
		userId: $b.data('id'),
		fullName: $b.data('fullname'),
		email: $b.data('email'),
		role: $b.data('role'),
		bank: $b.data('bank'),
		branch: $b.data('branch'),
		status: $b.data('status')
	};

	// Request modal partial then populate and show
	$.get('/UserRecords/GetReviewUserRecordsModal')
		.done(function (response) {
			$('#modalContainer').html(response);
			populateAndShowModal(userData);
			var modalEl = document.getElementById('reviewUserModal');
			if (modalEl) {
				reviewModalInstance = new bootstrap.Modal(modalEl, { backdrop: true });
				reviewModalInstance.show();
			} else {
				console.error('Review modal element not found after injecting partial.');
			}
		})
		.fail(function (xhr) {
			console.error('Failed to load review modal partial', xhr);
			Swal.fire('Error', 'Could not load the review modal.', 'error');
		});
});

// Populate modal fields and wire approve/decline handlers
function populateAndShowModal(userData) {
	currentReviewUserId = userData.userId;
	currentReviewUserName = userData.fullName || '';

	// Map modal fields - IDs used in the partial: _ReviewModal.cshtml
	$('#m_fullName').val(userData.fullName || '');
	$('#m_role').val(userData.role || '');
	$('#m_bank').val(userData.bank || '');
	$('#m_branch').val(userData.branch || '');
	$('#m_userId').text(userData.userId || '--');
	$('#m_status').removeClass('bg-warning bg-success bg-danger').addClass(getStatusBadgeClass(userData.status)).text(userData.status || 'Pending');

	$('#m_avatar').html(getInitials(userData.fullName));
	$('#roleBadge').html(getRoleBadge(userData.role));

	// Attach data to approve/decline buttons
	$('#approveBtn').data('userId', userData.userId).data('userName', userData.fullName);
	$('#declineBtn').data('userId', userData.userId).data('userName', userData.fullName);

	// Wire decline confirm inside modal (delegated to avoid duplicates)
	$(document).off('click', '#approveBtn').on('click', '#approveBtn', function (ev) {
		ev.preventDefault();
		var id = $(this).data('userId');
		var name = $(this).data('userName');
		confirmApprove(id, name);
	});

	$(document).off('click', '#declineBtn').on('click', '#declineBtn', function (ev) {
		ev.preventDefault();

		// Request decline modal partial from the same controller (UserRecords)
		$.ajax({
			url: '/UserRecords/GetDeclineReasonModal',
			type: 'GET',
			success: function (response) {
				// Replace modal container with decline modal partial
				$("#modalContainer").html(response);

				// Set data on confirm button before showing modal
				$('#confirmDeclineBtn').data('userId', userData.userId).data('userName', userData.fullName);

				// Show the decline modal
				var declineModalEl = document.getElementById('declineReasonModal');
				if (declineModalEl) {
					var myModal = new bootstrap.Modal(declineModalEl);
					myModal.show();
				} else {
					console.error('Decline modal element not found after injecting partial.');
					Swal.fire('Error', 'Decline modal could not be shown.', 'error');
				}
			},
			error: function (xhr) {
				console.error('Could not load decline modal partial', xhr);
				Swal.fire("Error", "Could not load the decline modal form.", "error");
			}
		});
	});

	// Confirm decline handler
	$(document).off('click', '#confirmDeclineBtn').on('click', '#confirmDeclineBtn', function (ev) {
		ev.preventDefault();
		var reason = $('#declineReasonText').val() || '';
		if (!reason.trim()) {
			$('#declineReasonText').addClass('is-invalid');
			return;
		}
		var id = $(this).data('userId'), name = $(this).data('userName');
		declineUserWithName(id, name, reason);
	});
}

// Approve flow (AJAX)
function confirmApprove(userId, userName) {
	if (!userId) return;
	if (reviewModalInstance) reviewModalInstance.hide();

	Swal.fire({
		icon: 'question',
		title: 'Approve user?',
		text: 'Are you sure you want to approve ' + (userName || 'this user') + '?',
		showCancelButton: true,
		confirmButtonText: 'Yes, approve',
		allowOutsideClick: false,
		showLoaderOnConfirm: true,
		preConfirm: function () {
			return $.ajax({
				url: '/RCB/ApproveUserAction',
				type: 'POST',
				dataType: 'json',
				data: {
					id: userId,
					__RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
				}
			});
		}
	}).then(function (result) {
		if (result.isConfirmed && result.value && result.value.success) {
			updateTableRowStatus(userId, 'Approved');
			Swal.fire('Success', result.value.message || 'User approved.', 'success').then(function () {
				// optional: reload or keep dynamic
				loadPendingUsers();
			});
		} else if (result.dismiss === Swal.DismissReason.cancel) {
			// cancelled
		} else {
			Swal.fire('Error', 'Failed to approve user.', 'error');
		}
	}).catch(function (err) {
		console.error(err);
		Swal.fire('Error', 'Failed to approve user.', 'error');
	});
}

// Decline flow (AJAX)
function declineUserWithName(userId, userName, reason) {
	if (!userId) return;
	// hide any open modals first
	if (reviewModalInstance) reviewModalInstance.hide();

	Swal.fire({
		title: 'Declining user...',
		didOpen: () => Swal.showLoading(),
		allowOutsideClick: false
	});

	$.ajax({
		url: '/RCB/DeclineUser',
		type: 'POST',
		dataType: 'json',
		data: {
			id: userId,
			reason: reason,
			__RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
		}
	}).done(function (resp) {
		Swal.close();
		if (resp && resp.success) {
			updateTableRowStatus(userId, 'Declined');
			Swal.fire('Declined', resp.message || (userName + ' has been declined.'), 'success').then(function () {
				loadPendingUsers();
			});
		} else {
			Swal.fire('Error', resp && resp.message ? resp.message : 'Failed to decline user.', 'error');
		}
	}).fail(function (xhr) {
		Swal.close();
		console.error('Decline error', xhr);
		Swal.fire('Error', 'Failed to decline user.', 'error');
	});
}

// Helpers (from previous file)
function getInitials(fullName) {
	if (!fullName) return '??';
	var names = (fullName || '').split(' ');
	if (names.length >= 2) return (names[0].charAt(0) + names[names.length - 1].charAt(0)).toUpperCase();
	return (fullName || '').substring(0, 2).toUpperCase();
}

function getRoleBadge(role) {
	var badgeClasses = {
		'SystemAdmin': 'badge bg-danger',
		'Supervisor': 'badge bg-warning',
		'NormalUser': 'badge bg-primary',
		'Viewer': 'badge bg-info',
		'Teller': 'badge bg-success',
		'Manager': 'badge bg-purple'
	};
	var badgeClass = badgeClasses[role] || 'badge bg-secondary';
	return '<span class="' + badgeClass + '">' + (role || 'Unknown') + '</span>';
}

function getStatusBadgeClass(status) {
	return {
		'Pending': 'bg-warning',
		'Approved': 'bg-success',
		'Declined': 'bg-danger'
	}[status] || 'bg-secondary';
}

function updateTableRowStatus(userId, newStatus) {
	var statusBadgeClass = getStatusBadgeClass(newStatus);
	var $badge = $('[data-status-badge="' + userId + '"]');
	if ($badge.length) {
		$badge.removeClass('bg-warning bg-success bg-danger bg-secondary')
			.addClass(statusBadgeClass)
			.text(newStatus);

		// Update preview button data-status
		$('.preview-btn[data-id="' + userId + '"]').data('status', newStatus);
	}
}
