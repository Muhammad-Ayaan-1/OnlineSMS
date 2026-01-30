// Add some interactive effects
document.addEventListener('DOMContentLoaded', function () {
    const formControls = document.querySelectorAll('.form-control');

    formControls.forEach(control => {
        // Add focus effect
        control.addEventListener('focus', function () {
            this.parentElement.classList.add('focused');
        });

        control.addEventListener('blur', function () {
            if (this.value === '') {
                this.parentElement.classList.remove('focused');
            }
        });

        // Check if field has value on page load
        if (control.value !== '') {
            control.parentElement.classList.add('focused');
        }
    });

    // Form submission animation
    const form = document.querySelector('form');
    form.addEventListener('submit', function (e) {
        const submitBtn = this.querySelector('button[type="submit"]');
        submitBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Saving...';
        submitBtn.disabled = true;
    });
});