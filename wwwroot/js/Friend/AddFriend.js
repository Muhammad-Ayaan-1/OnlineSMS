// Add Font Awesome if not already included
if (!document.querySelector('link[href*="font-awesome"]')) {
    const faLink = document.createElement('link');
    faLink.rel = 'stylesheet';
    faLink.href = 'https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css';
    document.head.appendChild(faLink);
}

document.addEventListener('DOMContentLoaded', function () {
    // Search functionality
    const searchInput = document.getElementById('friendSearch');
    const tableRows = document.querySelectorAll('.friend-row');
    const emptyState = document.querySelector('.empty-state');

    if (searchInput) {
        searchInput.addEventListener('input', function () {
            const searchTerm = this.value.toLowerCase().trim();
            let visibleRows = 0;

            tableRows.forEach(row => {
                const username = row.cells[0].textContent.toLowerCase();
                const email = row.cells[1].textContent.toLowerCase();

                if (username.includes(searchTerm) || email.includes(searchTerm)) {
                    row.style.display = '';
                    visibleRows++;
                } else {
                    row.style.display = 'none';
                }
            });

            // Show empty state if no rows are visible
            if (visibleRows === 0 && searchTerm !== '') {
                emptyState.style.display = 'block';
            } else {
                emptyState.style.display = 'none';
            }
        });
    }

    // Button loading effect
    const buttons = document.querySelectorAll('.send-request-btn');
    buttons.forEach(button => {
        button.addEventListener('click', function (e) {
            // Store the original href
            const originalHref = this.href;
            const originalText = this.innerHTML;

            // Show loading state
            this.innerHTML = '<span class="loading"></span>Sending Request...';
            this.classList.add('disabled');
            this.style.pointerEvents = 'none';

            // Prevent immediate navigation
            e.preventDefault();

            // Simulate API call delay
            setTimeout(() => {
                // Restore button
                this.innerHTML = '<i class="fas fa-check"></i> Request Sent';
                this.style.background = 'linear-gradient(to right, #4CAF50, #2E7D32)';

                // Navigate after showing success state
                setTimeout(() => {
                    window.location.href = originalHref;
                }, 1500);
            }, 1000);
        });
    });
});