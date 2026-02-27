// ================================================================
// TransactionCode.js - Complete CRUD Operations
// ================================================================

// Clear specific form fields
function clearFormFields() {
    $("#txtId, #txtCreatedUser, #txtCode, #txtDescription").val("");
}

// Call clear function when Clear button is clicked
$("#btn-clear").on("click", function () {
    clearFormFields();
});

// Initialize DataTable for Transaction Code records
$("#transactionCodeList").DataTable({
    ajax: {
        url: "/TransactionCode/GetTransactionCodeRecordsData",
        type: "GET",
        dataType: "JSON",
        dataSrc: function (json) {
            // Handle unauthorized access
            if (json.Success === false) {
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
        { data: "code", title: "Code" },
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
        emptyTable: "No Transaction Code records available. Please click on <b>Add Transaction Code</b> Button"
    }
});

// Refresh Table Button
$("#refreshTableBtn").on("click", function () {
    $('#transactionCodeList').DataTable().ajax.reload();
    sweetAlertPopup('Refreshed!', 'Transaction Code list has been refreshed.', 'success');
});

// ================================================================
// Save Button Click Event - Creates New Transaction Code
// ================================================================
$("#btn-save").on("click", function (e) {
    e.preventDefault();

    var form = $("#frmTransactionCode");
    form.parsley().validate();

    var getCode = $("#txtCode").val();
    var getDescription = $("#txtDescription").val();

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/TransactionCode/CreateTransactionCode",
            data: {
                Code: getCode,
                Description: getDescription
            },
            success: function (response) {
                if (response.success) {
                    $('#transactionCodeList').DataTable().ajax.reload();
                    clearFormFields();
                    $('#add-transactioncode').modal('hide');

                    sweetAlertPopup('Good job!', response.messages, 'success')
                        .then(() => location.reload());
                } else {
                    sweetAlertPopup('Oops...', response.messages || 'Failed to create transaction code.', 'error');
                }
            },
            error: function (xhr, status, error) {
                console.error("AJAX Error:", xhr.responseText);
                sweetAlertPopup('Error!', 'An error occurred while creating the transaction code.', 'error');
            }
        });
    }
});

// ================================================================
// View Button Click Event - Opens View Modal with Transaction Code Details
// ================================================================
$(document).on("click", ".view-btn", function () {
    var transactionCodeId = $(this).data("id");

    $.ajax({
        url: "/TransactionCode/GetTransactionCodeById",
        type: "GET",
        data: { id: transactionCodeId },
        success: function (response) {
            if (response.success) {
                var transactionCode = response.data;

                // Populate the view modal fields (read-only)
                $("#viewCode").val(transactionCode.code || "");
                $("#viewDescription").val(transactionCode.description || "");
                $("#viewCreatedBy").val(transactionCode.createdByName || "N/A");
                $("#viewDateCreated").val(formatDate(transactionCode.dateCreated) || "N/A");

                // Open the view modal
                $("#view-transactioncode").modal("show");

            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load transaction code details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching transaction code details.", "error");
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
$("#view-transactioncode").on("hidden.bs.modal", function () {
    $("#viewCode").val("");
    $("#viewDescription").val("");
    $("#viewCreatedBy").val("");
    $("#viewDateCreated").val("");
});

// ================================================================
// Edit Button Click Event - Opens Add Modal with Transaction Code Details
// ================================================================
$(document).on("click", ".edit-btn", function () {
    var transactionCodeId = $(this).data("id");

    $.ajax({
        url: "/TransactionCode/GetTransactionCodeById",
        type: "GET",
        data: { id: transactionCodeId },
        success: function (response) {
            if (response.success) {
                var transactionCode = response.data;

                // Populate the form fields
                $("#txtId").val(transactionCode.id || "");
                $("#txtCode").val(transactionCode.code || "");
                $("#txtDescription").val(transactionCode.description || "");

                // Show Update button, Hide Save button
                $("#btn-save").hide();
                $("#btn-update").show();

                // Open the add-transactioncode modal
                $("#add-transactioncode").modal("show");

            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load transaction code details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching transaction code details.", "error");
        }
    });
});

// ================================================================
// Update Button Click Event - Updates Transaction Code Record
// ================================================================
$("#btn-update").on("click", function (e) {
    e.preventDefault();

    var form = $("#frmTransactionCode");
    form.parsley().validate();

    var getId = $("#txtId").val();
    var getCode = $("#txtCode").val();
    var getDescription = $("#txtDescription").val();

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/TransactionCode/UpdateTransactionCode",
            data: {
                Id: getId,
                Code: getCode,
                Description: getDescription
            },
            success: function (response) {
                if (response.success) {
                    $('#transactionCodeList').DataTable().ajax.reload();
                    clearFormFields();
                    $('#add-transactioncode').modal('hide');

                    // Reset buttons
                    $("#btn-save").show();
                    $("#btn-update").hide();

                    sweetAlertPopup('Good job!', response.messages, 'success');
                } else {
                    sweetAlertPopup('Oops...', response.messages, 'error');
                }
            },
            error: function (xhr, status, error) {
                sweetAlertPopup("Error", "An error occurred while updating transaction code.", "error");
            }
        });
    }
});

// ================================================================
// Reset Modal When Closed - Show Save Button, Hide Update Button
// ================================================================
$("#add-transactioncode").on("hidden.bs.modal", function () {
    clearFormFields();
    $("#btn-save").show();
    $("#btn-update").hide();
});

// ================================================================
// Delete Button Click Event - Deletes Transaction Code Record
// ================================================================
//$(document).on("click", ".delete-btn", function (e) {
//    e.preventDefault();
//    e.stopPropagation();

//    var deleteId = $(this).data("id");

//    Swal.fire({
//        title: 'Are you sure?',
//        text: "You won't be able to revert this!",
//        icon: 'warning',
//        showCancelButton: true,
//        confirmButtonColor: '#d33',
//        cancelButtonColor: '#6c757d',
//        confirmButtonText: 'Yes, delete it!',
//        cancelButtonText: 'Cancel'
//    }).then(function (result) {
//        if (result.isConfirmed) {
//            $.ajax({
//                url: "/TransactionCode/DeleteTransactionCode",
//                type: "POST",
//                data: { id: deleteId },
//                success: function (res) {
//                    if (res.success) {
//                        $('#transactionCodeList').DataTable().ajax.reload();
//                        sweetAlertPopup('Deleted!', res.messages, 'success');
//                    } else {
//                        sweetAlertPopup('Oops...', res.messages, 'error');
//                    }
//                },
//                error: function () {
//                    sweetAlertPopup("Error", "An error occurred while deleting transaction code.", "error");
//                }
//            });
//        }
//    });
//});

// ================================================================
// Delete Button Click Event - Deletes TransactionCode Record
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
        url: "/TransactionCode/DeleteTransactionCode",
        type: "POST",
        data: {
            id: currentDeleteId,
            reason: reason // Send the reason to the controller
        },
        success: function (res) {
            if (res.success) {
                $('#deleteReasonModal').modal('hide'); // Hide modal on success
                $('#transactionCodeList').DataTable().ajax.reload(); // Reload table 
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


// ================================================================
// Parsley + Bootstrap Integration
// ================================================================
if (window.Parsley) {
    window.Parsley.on('field:error', function () {
        var $el = $(this.$element);
        $el.addClass('is-invalid');
        var messages = this.getErrorsMessages().join(' ');
        var $container = $($el.attr('data-parsley-errors-container') || $el.closest('.mb-3').find('.invalid-feedback'));
        if ($container && $container.length) {
            $container.text(messages).show();
        }
    });

    window.Parsley.on('field:success', function () {
        var $el = $(this.$element);
        $el.removeClass('is-invalid');
        var $container = $($el.attr('data-parsley-errors-container') || $el.closest('.mb-3').find('.invalid-feedback'));
        if ($container && $container.length) {
            $container.hide().text('');
        }
    });
}