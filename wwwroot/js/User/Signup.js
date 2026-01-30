// Enhanced responsive behavior
document.addEventListener('DOMContentLoaded', function () {
    const formControls = document.querySelectorAll('.form-control');
    const progressSteps = document.querySelectorAll('.progress-step');

    // Add focus effects for better UX
    formControls.forEach(control => {
        control.addEventListener('focus', function () {
            this.parentElement.style.transform = 'translateY(-2px)';
        });

        control.addEventListener('blur', function () {
            this.parentElement.style.transform = 'translateY(0)';
        });
    });

    // Simulate progress steps for multi-step form feel
    let currentStep = 0;

    function updateProgress() {
        progressSteps.forEach((step, index) => {
            if (index <= currentStep) {
                step.classList.add('active');
            } else {
                step.classList.remove('active');
            }
        });
    }

    // Simulate step progression on form interaction
    const form = document.querySelector('form');
    const firstSectionInputs = form.querySelector('.form-section:first-child .form-control');

    form.addEventListener('input', function (e) {
        // Simple logic to simulate multi-step form
        const target = e.target;
        if (target.value.length > 3 && currentStep === 0) {
            currentStep = 1;
            updateProgress();
        }
    });

    // Handle form submission for all screen sizes
    form.addEventListener('submit', function (e) {
        // Prevent actual submission for demo
        e.preventDefault();

        // Show success message
        const submitBtn = this.querySelector('.btn-primary');
        const originalText = submitBtn.innerHTML;
        submitBtn.innerHTML = '<i class="fas fa-check"></i> Account Created!';
        submitBtn.disabled = true;

        // Reset button after 3 seconds
        setTimeout(() => {
            submitBtn.innerHTML = originalText;
            submitBtn.disabled = false;

            // Simulate step completion
            currentStep = 2;
            updateProgress();
        }, 3000);
    });

    // Handle window resize for responsive adjustments
    let resizeTimer;
    window.addEventListener('resize', function () {
        clearTimeout(resizeTimer);
        resizeTimer = setTimeout(function () {
            // Adjust form layout on resize
            if (window.innerWidth < 768) {
                document.querySelectorAll('.form-row').forEach(row => {
                    row.style.flexDirection = 'column';
                });
            } else {
                document.querySelectorAll('.form-row').forEach(row => {
                    row.style.flexDirection = 'row';
                });
            }
        }, 250);
    });

    // Initialize progress indicator
    updateProgress();
});
    //Image preview
    document.getElementById('imageInput').onchange = function (evt) {
        const [file] = this.files;
        if (file) {
            const preview = document.getElementById('imagePreview');
            preview.src = URL.createObjectURL(file);
            preview.style.display = 'block';
        }
    }

    // Initialize progress indicator
    updateProgress();
});