$(document).ready(function () {
	const auditTable = $('#auditTable').DataTable({
		ajax: {
			url: '/ApexCustomerService/GetAuditLogs', // Direct URL instead of // [at symbol]Url.Action
			dataSrc: ''
		},
		columns: [
			{
				data: 'timestamp',
				render: function (data) {
					return data ? new Date(data).toLocaleString() : 'N/A';
				}
			},
			{ data: 'performedBy' },
			{
				data: 'action',
				render: function (data) {
					let badgeClass = 'bg-soft-secondary text-secondary';
					if (data === 'DELETE') badgeClass = 'bg-soft-danger text-danger';
					if (data === 'CREATE') badgeClass = 'bg-soft-success text-success';
					if (data === 'EDIT') badgeClass = 'bg-soft-warning text-warning';

					return `<span class="badge ${badgeClass} text-uppercase">${data}</span>`;
				}
			},
			{ data: 'targetUser' },
			{ data: 'details' },
			{
				data: 'reason',
				render: function (data) {
					return data ? `<span class="text-muted italic small">${data}</span>` : '-';
				}
			}
		],
		order: [[0, 'desc']], // Newest logs at the top
		language: {
			emptyTable: "No system activity recorded yet.",
			processing: '<i class="feather-loader fa-spin"></i> Loading logs...'
		}
	});

	$('#refreshAuditBtn').on('click', function () {
		const $btn = $(this);
		$btn.find('i').addClass('fa-spin');
		auditTable.ajax.reload(() => $btn.find('i').removeClass('fa-spin'));
	});
});