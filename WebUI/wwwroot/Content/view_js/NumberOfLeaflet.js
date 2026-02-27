// Clear specific form fields
function clearFormFields() {
    $("#txtId, #txtCreatedUser, #txtName, #txtDescription").val("");
}

// Call clear function when Clear button is clicked
$("#btn-clear").on("click", function () {
    clearFormFields();
});

// Initialize DataTable for NumberOfLeaflet records
$("#numberOfLeafletList").DataTable({
    ajax: {
        url: "/NumberOfLeaflet/GetNumberOfLeafletRecordsData",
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
                return `
                    <div class="d-flex justify-content-start gap-1">
                        <button class="btn btn-sm btn-info view-btn" data-id="${data}" title="View">
                            <i class="feather-eye"></i>
                        </button>
                        <button class="btn btn-sm btn-primary edit-btn" data-id="${data}" title="Edit">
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
        emptyTable: "No Number of Leaflet records available. Please click on <b>Add New</b> Button"
    }
});

// Save button click event
$("#btn-save").on("click", function (e) {
    e.preventDefault();

    var form = $("#frmNumberOfLeaflet");
    form.parsley().validate();

    var getName = $("#txtName").val();
    var getDescription = $("#txtDescription").val();

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/NumberOfLeaflet/CreateNumberOfLeaflet",
            data: {
                Name: getName,
                Description: getDescription
            },
            success: function (response) {
                if (response.success) {
                    $('#numberOfLeafletList').DataTable().ajax.reload();
                    clearFormFields();
                    $('#add-numberOfLeaflet').modal('hide');

                    sweetAlertPopup('Good job!', response.messages, 'success')
                        .then(() => location.reload());
                } else {
                    sweetAlertPopup('Oops...', response.messages || 'Failed to create record.', 'error');
                }
            },
            error: function (xhr, status, error) {
                // This catches network/server errors
                console.error("AJAX Error:", xhr.responseText);
                var errorMsg = "An error occurred while creating the record.";

                if (xhr.responseJSON && xhr.responseJSON.messages) {
                    errorMsg = xhr.responseJSON.messages;
                } else if (xhr.responseText) {
                    errorMsg = xhr.responseText;
                }

                sweetAlertPopup('Error!', errorMsg, 'error');
            }
        });
    }
});

// ================================================================
// View Button Click Event - Opens View Modal with Details
// ================================================================
$(document).on("click", ".view-btn", function () {
    var leafletId = $(this).data("id");

    $.ajax({
        url: "/NumberOfLeaflet/GetNumberOfLeafletById",
        type: "GET",
        data: { id: leafletId },
        success: function (response) {
            if (response.success) {
                var leaflet = response.data;

                // Populate the view modal fields (read-only)
                $("#viewName").val(leaflet.name || "");
                $("#viewDescription").val(leaflet.description || "");
                $("#viewCreatedBy").val(leaflet.createdByName || "N/A");
                $("#viewDateCreated").val(formatDate(leaflet.dateCreated) || "N/A");

                // Open the view modal
                $("#view-numberOfLeaflet").modal("show");

            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching details.", "error");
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
$("#view-numberOfLeaflet").on("hidden.bs.modal", function () {
    $("#viewName").val("");
    $("#viewDescription").val("");
    $("#viewCreatedBy").val("");
    $("#viewDateCreated").val("");
});

// ================================================================
// Edit Button Click Event - Opens Add Modal with Details
// ================================================================
$(document).on("click", ".edit-btn", function () {
    var leafletId = $(this).data("id");

    $.ajax({
        url: "/NumberOfLeaflet/GetNumberOfLeafletById",
        type: "GET",
        data: { id: leafletId },
        success: function (response) {
            if (response.success) {
                var leaflet = response.data;

                // Populate the form fields
                $("#txtId").val(leaflet.id || "");
                $("#txtName").val(leaflet.name || "");
                $("#txtDescription").val(leaflet.description || "");

                // Show Update button, Hide Save button
                $("#btn-save").hide();
                $("#btn-update").show();

                // Open the add modal
                $("#add-numberOfLeaflet").modal("show");

            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching details.", "error");
        }
    });
});

// ================================================================
// Update Button Click Event - Updates Record
// ================================================================
$("#btn-update").on("click", function (e) {
    e.preventDefault();

    var form = $("#frmNumberOfLeaflet");
    form.parsley().validate();

    var getId = $("#txtId").val();
    var getName = $("#txtName").val();
    var getDescription = $("#txtDescription").val();

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/NumberOfLeaflet/UpdateNumberOfLeaflet",
            data: {
                Id: getId,
                Name: getName,
                Description: getDescription
            },
            success: function (response) {
                if (response.success) {
                    $('#numberOfLeafletList').DataTable().ajax.reload();
                    clearFormFields();
                    $('#add-numberOfLeaflet').modal('hide');

                    // Reset buttons
                    $("#btn-save").show();
                    $("#btn-update").hide();

                    sweetAlertPopup('Good job!', response.messages, 'success');
                } else {
                    sweetAlertPopup('Oops...', response.messages, 'error');
                }
            },
            error: function (xhr, status, error) {
                sweetAlertPopup("Error", "An error occurred while updating.", "error");
            }
        });
    }
});

// ================================================================
// Reset Modal When Closed - Show Save Button, Hide Update Button
// ================================================================
$("#add-numberOfLeaflet").on("hidden.bs.modal", function () {
    clearFormFields();
    $("#btn-save").show();
    $("#btn-update").hide();
});

// ================================================================
// Delete Button Click Event - Deletes Record
// ================================================================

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
        url: "/NumberOfLeaflet/DeleteNumberOfLeaflet",
        type: "POST",
        data: {
            id: currentDeleteId,
            reason: reason // Send the reason to the controller
        },
        success: function (res) {
            if (res.success) {
                $('#deleteReasonModal').modal('hide'); // Hide modal on success
                $('#numberOfLeafletList').DataTable().ajax.reload(); // Reload table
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