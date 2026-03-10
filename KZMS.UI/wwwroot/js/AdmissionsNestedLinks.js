document.addEventListener('DOMContentLoaded', function () {
    const parentLink = document.querySelector('.parent-link');
    parentLink.addEventListener('click', function (event) {
        event.preventDefault(); // Prevent the default anchor behavior
        parentLink.classList.toggle('active'); // Toggle the active class
    });
});