
    // Wait for the DOM to load
    document.addEventListener("DOMContentLoaded", function() {
        // Get the welcome message and all anchor tags
        var welcomeMessage = document.getElementById("welcomeMessage");
    var anchorTags = document.querySelectorAll(".content a");

    // Add click event listener to all anchor tags
    anchorTags.forEach(function(anchor) {
        anchor.addEventListener("click", function () {
            // Hide the welcome message when any anchor is clicked
            welcomeMessage.style.display = "none";
        });
        });
    });

