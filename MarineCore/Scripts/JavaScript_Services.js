function viewDetailsForService(itemId) {
    alert("Front-end caught the ID: " + itemId);
    window.location.href ("ServiceHistory.aspx?serviceID=" + itemId);
    // Return false if you want to stop the page from reloading
    return false;

}

function viewDetailsForSpecificService(itemId) {
    alert("Front-end caught the ID: " + itemId);
    window.location.href `/Pages/Admin/ServiceHistory.aspx?serviceID=${itemId}`;
    // Return false if you want to stop the page from reloading
    return false;

}




// Select elements
const buttons = document.querySelectorAll('.functioning_button_purple');
const overlay = document.getElementById('popupOverlay');
const closeBtn = document.getElementById('BtnClose');

// Loop through every button and attach a click event
buttons.forEach(button => {
    button.addEventListener('click', () => {
        overlay.classList.add('show-popup');
    });
});

// Close popup when clicking the Close button
closeBtn.addEventListener('click', () => {
    overlay.classList.remove('show-popup');
});

// Optional: Close popup when clicking outside the box
overlay.addEventListener('click', (e) => {
    if (e.target === overlay) {
        overlay.classList.remove('show-popup');
    }
});
function showSpinner() {
    document.getElementById('loadingContainer').style.display = 'block';
}

