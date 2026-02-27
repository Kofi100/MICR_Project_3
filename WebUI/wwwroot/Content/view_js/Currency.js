// ================================================================
// Currency.js - Matches Status.js Pattern Exactly
// ================================================================

// Clear specific form fields
function clearFormFields() {
    $("#txtId, #txtCreatedUser, #txtCode, #txtName, #txtSymbol").val("");
    $("#txtIsActive").val("").trigger('change'); // Reset to Default Value
}

// Call clear function when Clear button is clicked
$("#btn-clear").on("click", function () {
    clearFormFields();
});

// Initialize DataTable for Currency records
$("#currencyList").DataTable({
    ajax: {
        url: "/Currency/GetCurrencyRecordsData",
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
        { data: "currencyCode", title: "Code" },
        { data: "currencyName", title: "Name" },
        { data: "symbol", title: "Symbol" },
        {
            data: "statusName",
            title: "Status",
            render: function (data, type, row) {
                var badgeClass = (data === "Active") ? "bg-success" : "bg-warning";
                //if (data === "Active") {
                    return `<span class="badge ${badgeClass}">${data}</span>`;
                //} else {
                //    return '<span class="badge bg-warning">Inactive</span>';
                //}
            }
        },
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
        emptyTable: "No Currency records available. Please click on <b>Add Currency</b> Button"
    }
});

// Refresh Table Button
$("#refreshTableBtn").on("click", function () {
    $('#currencyList').DataTable().ajax.reload();
    sweetAlertPopup('Refreshed!', 'Currency list has been refreshed.', 'success');
});

// ================================================================
// Save Button Click Event - Creates New Currency
// ================================================================
$("#btn-save").on("click", function (e) {
    e.preventDefault();

    var form = $("#frmCurrency");
    form.parsley().validate();

    var getCode = $("#txtCode").val();
    var getName = $("#txtName").val();
    var getSymbol = $("#txtSymbol").val();
    var getIsActive = $("#txtIsActive").val(); // Convert to boolean,now to long

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/Currency/CreateCurrency",
            data: {
                CurrencyCode: getCode,
                CurrencyName: getName,
                Symbol: getSymbol,
                IsActive: getIsActive
            },
            success: function (response) {
                if (response.success) {
                    $('#currencyList').DataTable().ajax.reload();
                    clearFormFields();
                    $('#addCurrency').modal('hide');

                    sweetAlertPopup('Good job!', response.messages, 'success')
                        .then(() => location.reload());
                } else {
                    sweetAlertPopup('Oops...', response.messages || 'Failed to create currency.', 'error');
                }
            },
            error: function (xhr, status, error) {
                console.error("AJAX Error:", xhr.responseText);
                sweetAlertPopup('Error!', 'An error occurred while creating the currency.', 'error');
            }
        });
    }
});

// ================================================================
// View Button Click Event - Opens View Modal with Currency Details
// ================================================================
$(document).on("click", ".view-btn", function () {
    var currencyId = $(this).data("id");

    $.ajax({
        url: "/Currency/GetCurrencyById",
        type: "GET",
        data: { id: currencyId },
        success: function (response) {
            if (response.success) {
                var currency = response.data;

                // Populate the view modal fields (read-only)
                $("#viewCode").val(currency.currencyCode || "");
                $("#viewName").val(currency.currencyName || "");
                $("#viewSymbol").val(currency.symbol || "");
                $("#viewIsActive").val(currency.statusName || "");
                $("#viewCreatedBy").val(currency.createdByName || "N/A");
                $("#viewDateCreated").val(formatDate(currency.dateCreated) || "N/A");

                // Open the view modal
                $("#view-currency").modal("show");

            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load currency details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching currency details.", "error");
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
$("#view-currency").on("hidden.bs.modal", function () {
    $("#viewCode").val("");
    $("#viewName").val("");
    $("#viewSymbol").val("");
    $("#viewIsActive").val("");
    $("#viewCreatedBy").val("");
    $("#viewDateCreated").val("");
});

// ================================================================
// Edit Button Click Event - Opens Add Modal with Currency Details
// ================================================================
$(document).on("click", ".edit-btn", function () {
    var currencyId = $(this).data("id");

    $.ajax({
        url: "/Currency/GetCurrencyById",
        type: "GET",
        data: { id: currencyId },
        success: function (response) {
            if (response.success) {
                var currency = response.data;

                // Populate the form fields
                $("#txtId").val(currency.id || "");
                $("#txtCode").val(currency.currencyCode || "");
                $("#txtName").val(currency.currencyName || "");
                $("#txtSymbol").val(currency.symbol || "");
                $("#txtIsActive").val(currency.isActive || "").trigger("change");

                // Show Update button, Hide Save button
                $("#btn-save").hide();
                $("#btn-update").show();

                // Open the addCurrency modal
                $("#addCurrency").modal("show");

            } else {
                sweetAlertPopup("Oops...", response.messages || "Failed to load currency details.", "error");
            }
        },
        error: function (xhr, status, error) {
            sweetAlertPopup("Error", "An error occurred while fetching currency details.", "error");
        }
    });
});

// ================================================================
// Update Button Click Event - Updates Currency Record
// ================================================================
$("#btn-update").on("click", function (e) {
    e.preventDefault();

    var form = $("#frmCurrency");
    form.parsley().validate();

    var getId = $("#txtId").val();
    var getCode = $("#txtCode").val();
    var getName = $("#txtName").val();
    var getSymbol = $("#txtSymbol").val();
    var getIsActive = $("#txtIsActive").val() ; // Convert to boolean ,now to long

    if (form.parsley().isValid()) {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/Currency/UpdateCurrency",
            data: {
                Id: getId,
                CurrencyCode: getCode,
                CurrencyName: getName,
                Symbol: getSymbol,
                IsActive: getIsActive
            },
            success: function (response) {
                console.log(getIsActive);
                if (response.success) {
                    $('#currencyList').DataTable().ajax.reload();
                    clearFormFields();
                    $('#addCurrency').modal('hide');

                    // Reset buttons
                    $("#btn-save").show();
                    $("#btn-update").hide();

                    sweetAlertPopup('Good job!', response.messages, 'success');
                } else {
                    sweetAlertPopup('Oops...', response.messages, 'error');
                }
            },
            error: function (xhr, status, error) {
                sweetAlertPopup("Error", "An error occurred while updating currency.", "error");
            }
        });
    }
});

// ================================================================
// Reset Modal When Closed - Show Save Button, Hide Update Button
// ================================================================
$("#addCurrency").on("hidden.bs.modal", function () {
    clearFormFields();
    $("#btn-save").show();
    $("#btn-update").hide();
});

// ================================================================
// Delete Button Click Event - Deletes Currency Record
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
        url: "/Currency/DeleteCurrency",
        type: "POST",
        data: {
            id: currentDeleteId,
            reason: reason // Send the reason to the controller
        },
        success: function (res) {
            if (res.success) {
                $('#deleteReasonModal').modal('hide'); // Hide modal on success
                $('#currencyList').DataTable().ajax.reload(); // Reload table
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