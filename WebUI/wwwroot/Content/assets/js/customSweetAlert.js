// SweetAlert2 Custom Popup Function
function sweetAlertPopup(title, message, type) {
    return Swal.fire({
        title: title,
        text: message,
        icon: type
    });
}