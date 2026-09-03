window.ShowToastr = (type, message) => {
    if (type === "success") {
        toastr.success(message, "Operation Successful", { timeOut: 5000 });
    }
    if (type === "error") {
        toastr.error(message, "Operation Failed", { timeOut: 5000 });
    }
}


window.ShowSwal = (type, message) => {
    if (type === "success") {
        Swal.fire(
            'Success Notification!',
            message,
            'success'
        )
    }
    if (type === "error") {
        Swal.fire(
            'Error Notification!',
            message,
            'error'
        )
    }
}

function ShowDeleteConfirmationModal() {
    $('#deleteConfirmationModal').modal('show');
}

function HideDeleteConfirmationModal() {
    $('#deleteConfirmationModal').modal('hide');
}

// Auto Scroll window to the bottom (Ref: Used in progress tracker, enrollment)
// Null-safe: the target panel may not be rendered on the active tab.
function scrollToBottom(elementId) {
    var element = document.getElementById(elementId);
    if (element) {
        element.scrollTop = element.scrollHeight;
    }
}

// Scroll the page so the given element comes into view (Ref: Used in Programme Plan "load into editor")
// Null-safe: the target element may not be rendered yet.
function scrollElementIntoView(elementId) {
    var element = document.getElementById(elementId);
    if (element) {
        element.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
}


// Ensure the 'testt' function is called when the page has finished loading
document.addEventListener('DOMContentLoaded', function () {
    testt();
});

function testt() {
    window.clientFunctions = {
        logMessage: function (message) {
            console.log(message); // Logging the message to the browser console
        }
    }
}

