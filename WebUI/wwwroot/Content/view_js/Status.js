// Clear specific form fields
function clearFormFields() {
    $("#txtId, #txtCreatedUser, #txtName, #txtDescription").val("");
}

// Call clear function when Clear button is clicked
$("#btn-clear").on("click", function () {
    clearFormFields();
});

// Initialize DataTable for Status records
$("#statusList").DataTable({
    ajax: {
        url: "/Status/GetStatusRecordsData",
        type: "GET",
        dataType: "JSON",
        dataSrc: function (json) {
			// Handle unauthorized access
            if (json.success === false) {
                sweetAlertPopup(json.message || 'You are not authorized to view this data.', json.messages, 'error');
				return [];
            }
			// Return data for DataTable
            return json?.data ?? [];
        },
        error: function (xhr, status, error) {
            // Handle HTTP/network errors
            let msg = 'An error occurred while loading data.';
            if (xhr.status === 403 && xhr.responseJSON) {
                msg = xhr.responseJSON.message || 'You are not authorized.';
            }
            sweetAlertPopup('Access Denied', msg, 'error');
        }
    },
    columns: [ 
        { data: "name", title: "Name" },
        { data: "description", title: "Description" },
        {
            data: "id",
			orderable: false,
            render: function (data, type, row) {
                //data - bs - toggle="modal" data - bs - target="#edit-status"
                return `
                    <div class="d-flex justify-content-start gap-1">
                        <button class="btn btn-sm btn-info view-btn" data-id="${data}" title="View">
						    <i class="feather-eye"></i>
					    </button>
					    <button class="btn btn-sm btn-primary edit-btn" data-id="${data}" title="Edit" >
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
    language: {
        emptyTable: "No Status records available, , Please click on <b>Add New</b> Button"
    }
});

// Save button click event
$("#btn-save").on("click", function (e) {
    e.preventDefault();

    var form = $("#frmStatus");
    form.parsley().validate();

	var getName = $("#txtName").val(); // Get the value of the Name field
	var getDescription = $("#txtDescription").val(); // Get the value of the Description field

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/Status/CreateStatus",
            data: {
                Name: getName,
                Description: getDescription
            },
            success: function (response) {
                if (response.success) {
                    $('#statusList').DataTable().ajax.reload(); // Reload DataTable to show new record
                    clearFormFields(); // Clear fields after successful submission
					$('#add-status').modal('hide'); // Close modal after submission

                    sweetAlertPopup('Good job!', response.messages, 'success')
                        .then(() => location.reload()); // Optional: Reload the page after alert
                } else {
					sweetAlertPopup('Oops...', response.messages, 'error');
                }
            }
        });
    }
});

// ================================================================
// View Button Click Event - Opens View Modal with Status Details
// ================================================================
$(document).on("click", ".view-btn", function () {
    var statusId = $(this).data("id");

    $.ajax({
        url: "/Status/GetStatusById",
        type: "GET",
        data: { id: statusId },
        success: function (response) {
            if (response.success) {
                var status = response.data;

                // Populate the view modal fields (read-only)
                $("#viewName").val(status.name || "");
                $("#viewDescription").val(status.description || "");
                $("#viewCreatedBy").val(status.createdByName || "N/A");
                $("#viewDateCreated").val(formatDate(status.dateCreated) || "N/A");

                // Open the view modal
                $("#view-status").modal("show");

            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load status details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching status details.", "error");
        }
    });
});

// ================================================================
// Helper Function: Format Date
// ================================================================
function formatDate(dateString) {
    if (!dateString) return "N/A";

    var date = new Date(dateString);
    var options = {
        year: "numeric",
        month: "long",
        day: "numeric",
        hour: "2-digit",
        minute: "2-digit"
    };
    return date.toLocaleDateString("en-US", options);
}

// ================================================================
// Clear View Modal on Close
// ================================================================
$("#view-status").on("hidden.bs.modal", function () {
    $("#viewName").val("");
    $("#viewDescription").val("");
    $("#viewCreatedBy").val("");
    $("#viewDateCreated").val("");
});

// ================================================================
// Edit Button Click Event - Opens Add Modal with Status Details
// ================================================================
$(document).on("click", ".edit-btn", function () {
    var statusId = $(this).data("id");

    $.ajax({
        url: "/Status/GetStatusById",
        type: "GET",
        data: { id: statusId },
        success: function (response) {
            if (response.success) {
                var status = response.data;

                // Populate the form fields
                $("#txtId").val(status.id || "");
                $("#txtName").val(status.name || "");
                $("#txtDescription").val(status.description || "");

                // Show Update button, Hide Save button
                $("#btn-save").hide();
                $("#btn-update").show();

                // Open the add-status modal
                $("#add-status").modal("show");

            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load status details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching status details.", "error");
        }
    });
});

// ================================================================
// Update Button Click Event - Updates Status Record
// ================================================================
$("#btn-update").on("click", function (e) {
    e.preventDefault();

    var form = $("#frmStatus");
    form.parsley().validate();

    var getId = $("#txtId").val();
    var getName = $("#txtName").val();
    var getDescription = $("#txtDescription").val();

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/Status/UpdateStatus",
            data: {
                Id: getId,
                Name: getName,
                Description: getDescription
            },
            success: function (response) {
                if (response.success) {
                    $('#statusList').DataTable().ajax.reload();
                    clearFormFields();
                    $('#add-status').modal('hide');

                    // Reset buttons
                    $("#btn-save").show();
                    $("#btn-update").hide();

                    sweetAlertPopup('Good job!', response.messages, 'success');
                } else {
                    sweetAlertPopup('Oops...', response.messages, 'error');
                }
            },
            error: function (xhr, status, error) {
                sweetAlertPopup("Error", "An error occurred while updating status.", "error");
            }
        });
    }
});

// ================================================================
// Reset Modal When Closed - Show Save Button, Hide Update Button
// ================================================================
$("#add-status").on("hidden.bs.modal", function () {
    clearFormFields();
    $("#btn-save").show();
    $("#btn-update").hide();
});

let currentDeleteId = null; // Store ID globally within the script

// 1. When the Delete button in the table is clicked
$(document).on("click", ".delete-btn", function () {
    currentDeleteId = $(this).data("id"); // Capture the encrypted ID
    $("#deleteReasonText").val(""); // Clear any previous text
    $("#deleteReasonModal").modal("show"); // Show the modal
});

// 2. When the "Confirm Delete" button INSIDE the modal is clicked
$("#confirmDeleteBtn").on("click", function () {
    var reason = $("#deleteReasonText").val().trim();

    // Basic validation to ensure a reason is provided
    if (reason === "") {
        $("#deleteReasonText").addClass("is-invalid");
        return;
    }
    $("#deleteReasonText").removeClass("is-invalid");

    // Execute the AJAX call
    $.ajax({
        url: "/Status/DeleteStatus",
        type: "POST",
        data: {
            id: currentDeleteId,
            reason: reason // Send the reason to the controller
        },
        success: function (res) {
            if (res.success) {
                $('#deleteReasonModal').modal('hide'); // Hide modal on success
                $('#statusList').DataTable().ajax.reload(); // Reload table
                sweetAlertPopup('Deleted!', res.messages, 'success');
            } else {
                sweetAlertPopup('Oops...', res.messages, 'error');
            }
        },
        error: function () {
            sweetAlertPopup("Error", "An error occurred while deleting.", "error");
        }
    });
});

/* Add Parsley <-> Bootstrap integration near the top of the file (or at the end inside DOM ready) */

// Integrate Parsley with Bootstrap invalid classes and show messages in the designated container
if (window.Parsley) {
    // When a field fails validation
    window.Parsley.on('field:error', function () {
        var $el = $(this.$element);
        $el.addClass('is-invalid');
        var messages = this.getErrorsMessages().join(' ');
        // find the container that we configured in HTML
        var $container = $($el.attr('data-parsley-errors-container') || $el.closest('.mb-3').find('.invalid-feedback'));
        if ($container && $container.length) {
            $container.text(messages).show();
        }
    });

    // When a field is valid again
    window.Parsley.on('field:success', function () {
        var $el = $(this.$element);
        $el.removeClass('is-invalid');
        var $container = $($el.attr('data-parsley-errors-container') || $el.closest('.mb-3').find('.invalid-feedback'));
        if ($container && $container.length) {
            $container.hide().text('');
        }
    });
}

// Helper: show a small bootstrap toast for overall form error (optional)
function showFormErrorToast(title, message) {
    // create a one-off toast element
    var toastHtml = `
      <div class="toast align-items-center text-bg-danger border-0" role="alert" aria-live="assertive" aria-atomic="true" data-bs-delay="4000">
        <div class="d-flex">
          <div class="toast-body">
            <strong>${title}</strong><div>${message}</div>
          </div>
          <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
        </div>
      </div>`;
    var $t = $(toastHtml).appendTo('body');
    var toast = new bootstrap.Toast($t[0]);
    toast.show();
    $t.on('hidden.bs.toast', function () {
        $t.remove();
    });
}

/* Example usage: when you try to save but form invalid, call showFormErrorToast('Fix fields', 'Please complete the highlighted fields'); */

/* Keep the rest of your existing Status.js - this snippet is additive and will improve styling of required messages */