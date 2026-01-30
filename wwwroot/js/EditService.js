// Add some interactive form enhancements
document.addEventListener('DOMContentLoaded', function () {
    // Add focus effect to form inputs
    const inputs = document.querySelectorAll('.form-control');
    inputs.forEach(input => {
        input.addEventListener('focus', function () {
            this.parentElement.classList.add('focused');
        });

        input.addEventListener('blur', function () {
            this.parentElement.classList.remove('focused');
        });
    });

    // Add animation to button click
    const saveButton = document.querySelector('.btn-save');
    if (saveButton) {
        saveButton.addEventListener('click', function (e) {
            // Check if form is valid
            const form = this.closest('form');
            if (form.checkValidity()) {
                // Add loading effect
                this.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Saving Changes...';
                this.disabled = true;

                // In a real application, you would submit the form here
                // For demo purposes, revert after 2 seconds
                setTimeout(() => {
                    this.innerHTML = '<i class="fas fa-check"></i> Changes Saved!';
                    setTimeout(() => {
                        this.innerHTML = '<i class="fas fa-save"></i> Save Changes';
                        this.disabled = false;
                    }, 1500);
                }, 2000);
            }
        });
    }
});