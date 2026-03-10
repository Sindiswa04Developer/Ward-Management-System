function closeAlert() {
    document.getElementById('alertContainer').style.display = 'none'; // Ensure it's hidden
}

document.addEventListener('DOMContentLoaded', function () {
    const alertContainer = document.getElementById('alertContainer');

    // Close alert when clicking outside of it
    alertContainer.addEventListener('click', function (event) {
        if (event.target === alertContainer) {
            closeAlert();
        }
    });
});

// Confirmation before delete
function confirmDelete(id) {
    if (confirm("Are you sure you want to delete this employee?")) {
        // If the user clicks "OK", proceed with the deletion
        window.location.href = '/YourController/Delete/' + id; // Adjust the URL accordingly
    }
}