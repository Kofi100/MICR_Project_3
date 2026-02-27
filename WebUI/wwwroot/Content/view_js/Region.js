// Clear specific form fields
function clearFormFields() {
    $("#txtId, #txtCreatedUser, #txtName, #txtDescription").val("");
}


// Initialize DataTable for Region records
$("#regionList").DataTable({
    ajax: {
        url: "/Region/GetRegionRecordsData",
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





// Call clear function when Clear button is clicked
$("#btn-clear").on("click", function () {
    clearFormFields();
});

// Save button click event
$("#btn-save").on("click", function (e) {
    e.preventDefault

    var form = $("#frmRegion");
    form.parsley().validate();

    var getName = $("#txtName").val(); // Get the value of the Name field
    var getDescription = $("#txtDescription").val(); // Get the value of the Description field

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/Region/CreateRegion",
            data: {
                Name: getName,
                Description: getDescription
            },
            success: function (response) {
                if (response.success) {
                    $('#regionList').DataTable().ajax.reload(); // Reload DataTable to show new record
                    clearFormFields(); // Clear fields after successful submission
                    $('#add-region').modal('hide'); // Close modal after submission

                    sweetAlertPopup('Good job!', response.messages, 'success')
                        .then(() => location.reload()); // Optional: Reload the page after alert
                } else {
                    sweetAlertPopup('Oops...', response.messages, 'error');
                }
            }
        });
    }
});

$(document).on("click", ".view-btn", function () {
    var regionId = $(this).data("id");

    $.ajax({
        url: "/Region/GetRegionById",
        type: "GET",
        data: { id: regionId },
        success: function (response) {
            if (response.success) {
                var region = response.data;

                // Populate the view modal fields (read-only)
                $("#viewName").val(region.name || "");
                $("#viewDescription").val(region.description || "");
                $("#viewCreatedBy").val(region.createdByName || "N/A");
                $("#viewDateCreated").val(formatDate(region.dateCreated) || "N/A");

                // Open the view modal
                $("#view-region").modal("show");

            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load region details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching status details.", "error");
        }
    });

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
    $("#view-region").on("hidden.bs.modal", function () {
        $("#viewName").val("");
        $("#viewDescription").val("");
        $("#viewCreatedBy").val("");
        $("#viewDateCreated").val("");
    });
});

// ================================================================
// Edit Button Click Event - Opens Add Modal with Region Details
// ================================================================
$(document).on("click", ".edit-btn", function () {
    var regionId = $(this).data("id");

    $.ajax({
        url: "/Region/GetRegionById",
        type: "GET",
        data: { id: regionId },
        success: function (response) {
            if (response.success) {
                var region = response.data;

                // Populate the form fields
                $("#txtId").val(region.id || "");
                $("#txtName").val(region.name || "");
                $("#txtDescription").val(region.description || "");

                // Show Update button, Hide Save button
                $("#btn-save").hide();
                $("#btn-update").show();

                // Open the add-region modal
                $("#add-region").modal("show");

            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load region details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching region details.", "error");
        }
    });
});

// ================================================================
// Update Button Click Event - Updates Region Record
// ================================================================
$("#btn-update").on("click", function (e) {
    e.preventDefault();

    var form = $("#frmRegion");
    form.parsley().validate();

    var getId = $("#txtId").val();
    var getName = $("#txtName").val();
    var getDescription = $("#txtDescription").val();

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/Region/UpdateRegion",
            data: {
                Id: getId,
                Name: getName,
                Description: getDescription
            },
            success: function (response) {
                if (response.success) {
                    $('#regionList').DataTable().ajax.reload();
                    clearFormFields();
                    $('#add-region').modal('hide');

                    // Reset buttons
                    $("#btn-save").show();
                    $("#btn-update").hide();

                    sweetAlertPopup('Good job!', response.messages, 'success');
                } else {
                    sweetAlertPopup('Oops...', response.messages, 'error');
                }
            },
            error: function (xhr, status, error) {
                sweetAlertPopup("Error", "An error occurred while updating region.", "error");
            }
        });
    }
});


// ================================================================
// Delete Button Click Event - Deletes Region Record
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
        url: "/Region/DeleteRegion",
        type: "POST",
        data: {
            id: currentDeleteId,
            reason: reason // Send the reason to the controller
        },
        success: function (res) {
            if (res.success) {
                $('#deleteReasonModal').modal('hide'); // Hide modal on success
                $('#regionList').DataTable().ajax.reload(); // Reload table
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