// ================================================================
// BookType.js - Complete CRUD Operations (No AJAX dropdown loading)
// ================================================================

// ================================================================
// Clear Form Fields
// ================================================================
function clearFormFields() {
    $("#txtId, #txtCode, #txtName").val("");
    $("#txtAccountType").val("");
    $("#txtTransactionCode").val("");
    $("#txtNumberOfLeaflet").val("");

    // Reset Buttons: Show Save, Hide Update
    $("#btn-save").show();
    $("#btn-update").hide();

    // Change Modal Title back to default
    $("#add-bookType .modal-title").text("Book Type");
}

// Clear button event
$("#btn-clear").on("click", function () {
    clearFormFields();
});

// ================================================================
// Initialize DataTable for BookType records
// ================================================================
$("#bookTypeList").DataTable({
    ajax: {
        url: "/BookType/GetBookTypeRecordsData",
        type: "GET",
        dataType: "JSON",
        dataSrc: function (json) {
            if (json.Success === false) {
                sweetAlertPopup(json.message || 'You are not authorized to view this data.', json.messages, 'error');
                return [];
            }
            return json?.data ?? [];
        },
        error: function (xhr, status, error) {
            let msg = 'An error occurred while loading data.';
            if (xhr.status === 403 && xhr.responseJSON) {
                msg = xhr.responseJSON.message || 'You are not authorized.';
            }
            sweetAlertPopup('Access Denied', msg, 'error');
        }
    },
    columns: [
        { data: "bookTypeCode", title: "Code" },
        { data: "bookTypeName", title: "Name" },
        { data: "accountTypeName", title: "Account Type" },
        { data: "transactionCode", title: "Transaction Code" },
        { data: "numberOfLeaflet", title: "No. of Leaflet" },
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
        emptyTable: "No Book Type records available. Please click on <b>Add Book Type</b> Button"
    }
});

// Refresh Table Button
$("#refreshTableBtn").on("click", function () {
    $('#bookTypeList').DataTable().ajax.reload();
    sweetAlertPopup('Refreshed!', 'Book Type list has been refreshed.', 'success');
});

// ================================================================
// Save Button Click Event - Creates New Book Type
// ================================================================
$("#btn-save").on("click", function (e) {
    e.preventDefault();

    var form = $("#frmBookType");
    form.parsley().validate();

    var getCode = $("#txtCode").val();
    var getName = $("#txtName").val();
    var getAccountType = $("#txtAccountType").val();
    var getTransactionCode = $("#txtTransactionCode").val();
    var getNumberOfLeaflet = $("#txtNumberOfLeaflet").val();

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/BookType/CreateBookType",
            data: {
                BookTypeCode: getCode,
                BookTypeName: getName,
                AccountTypeID: getAccountType,
                TransactionCodeID: getTransactionCode || null,
                NumberOfLeafletID: getNumberOfLeaflet
            },
            success: function (response) {
                if (response.success) {
                    $('#bookTypeList').DataTable().ajax.reload();
                    clearFormFields();
                    $('#add-bookType').modal('hide');

                    sweetAlertPopup('Good job!', response.messages, 'success')
                        .then(() => location.reload());
                } else {
                    sweetAlertPopup('Oops...', response.messages || 'Failed to create book type.', 'error');
                }
            },
            error: function (xhr, status, error) {
                console.error("AJAX Error:", xhr.responseText);
                sweetAlertPopup('Error!', 'An error occurred while creating the book type.', 'error');
            }
        });
    }
});

// ================================================================
// View Button Click Event - Opens View Modal with Book Type Details
// ================================================================
$(document).on("click", ".view-btn", function () {
    var bookTypeId = $(this).data("id");

    $.ajax({
        url: "/BookType/GetBookTypeById",
        type: "GET",
        data: { id: bookTypeId },
        success: function (response) {
            if (response.success) {
                var bookType = response.data;

                $("#viewCode").val(bookType.bookTypeCode || "");
                $("#viewName").val(bookType.bookTypeName || "");
                $("#viewAccountType").val(bookType.accountTypeName || "");
                $("#viewTransactionCode").val(bookType.transactionCode || "N/A");
                $("#viewNumberOfLeaflet").val(bookType.numberOfLeaflet || "");
                $("#viewCreatedBy").val(bookType.createdByName || "N/A");
                $("#viewDateCreated").val(formatDate(bookType.dateCreated) || "N/A");

                $("#view-bookType").modal("show");
            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load book type details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching book type details.", "error");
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
$("#view-bookType").on("hidden.bs.modal", function () {
    $("#viewCode").val("");
    $("#viewName").val("");
    $("#viewAccountType").val("");
    $("#viewTransactionCode").val("");
    $("#viewNumberOfLeaflet").val("");
    $("#viewCreatedBy").val("");
    $("#viewDateCreated").val("");
});

// ================================================================
// Edit Button Click Event - Opens Add Modal with Book Type Details
// ================================================================
$(document).on("click", ".edit-btn", function () {
    var bookTypeId = $(this).data("id");

    $.ajax({
        url: "/BookType/GetBookTypeById",
        type: "GET",
        data: { id: bookTypeId },
        success: function (response) {
            if (response.success) {
                var bookType = response.data;

                $("#txtId").val(bookType.id || "");
                $("#txtCode").val(bookType.bookTypeCode || "");
                $("#txtName").val(bookType.bookTypeName || "");
                $("#txtAccountType").val(bookType.accountTypeId || "");
                $("#txtTransactionCode").val(bookType.transactionCodeId || "");
                $("#txtNumberOfLeaflet").val(bookType.numberOfLeafletId || "");

                $("#add-bookType .modal-title").text("Edit Book Type");

                $("#btn-save").hide();
                $("#btn-update").show();

                $("#add-bookType").modal("show");
            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load book type details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching book type details.", "error");
        }
    });
});

// ================================================================
// Update Button Click Event - Updates Book Type Record
// ================================================================
$("#btn-update").on("click", function (e) {
    e.preventDefault();

    var form = $("#frmBookType");
    form.parsley().validate();

    var getId = $("#txtId").val();
    var getCode = $("#txtCode").val();
    var getName = $("#txtName").val();
    var getAccountType = $("#txtAccountType").val();
    var getTransactionCode = $("#txtTransactionCode").val();
    var getNumberOfLeaflet = $("#txtNumberOfLeaflet").val();

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/BookType/UpdateBookType",
            data: {
                Id: getId,
                BookTypeCode: getCode,
                BookTypeName: getName,
                AccountTypeID: getAccountType,
                TransactionCodeID: getTransactionCode || null,
                NumberOfLeafletID: getNumberOfLeaflet
            },
            success: function (response) {
                if (response.success) {
                    $('#bookTypeList').DataTable().ajax.reload();
                    clearFormFields();
                    $('#add-bookType').modal('hide');

                    $("#btn-save").show();
                    $("#btn-update").hide();

                    sweetAlertPopup('Good job!', response.messages, 'success');
                } else {
                    sweetAlertPopup('Oops...', response.messages, 'error');
                }
            },
            error: function (xhr, status, error) {
                sweetAlertPopup("Error", "An error occurred while updating book type.", "error");
            }
        });
    }
});

// ================================================================
// Reset Modal When Closed - Show Save Button, Hide Update Button
// ================================================================
$("#add-bookType").on("hidden.bs.modal", function () {
    clearFormFields();

    // Reset Parsley validation UI
    if (window.Parsley) {
        $("#frmBookType").parsley().reset();
        $(".invalid-feedback").hide().text("");
        $(".form-control").removeClass("is-invalid is-valid");
    }
});

// ================================================================
// Delete Button Click Event - Deletes Book Type Record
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
//                url: "/BookType/DeleteBookType",
//                type: "POST",
//                data: { id: deleteId },
//                success: function (res) {
//                    if (res.success) {
//                        $('#bookTypeList').DataTable().ajax.reload();
//                        sweetAlertPopup('Deleted!', res.messages, 'success');
//                    } else {
//                        sweetAlertPopup('Oops...', res.messages, 'error');
//                    }
//                },
//                error: function () {
//                    sweetAlertPopup("Error", "An error occurred while deleting book type.", "error");
//                }
//            });
//        }
//    });
//});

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
        url: "/BookType/DeleteBookType",
        type: "POST",
        data: {
            id: currentDeleteId,
            reason: reason // Send the reason to the controller
        },
        success: function (res) {
            if (res.success) {
                $('#deleteReasonModal').modal('hide'); // Hide modal on success
                $('#bookTypeList').DataTable().ajax.reload(); // Reload table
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