//// Simple form input enhancement
//document.addEventListener('DOMContentLoaded', function () {
//    const formControls = document.querySelectorAll('.form-control');

//    formControls.forEach(control => {
//        // Add focus effect
//        control.addEventListener('focus', function () {
//            this.parentElement.style.transform = 'scale(1.02)';
//        });

//        control.addEventListener('blur', function () {
//            this.parentElement.style.transform = 'scale(1)';
//        });

//        // Add value detection for label effect
//        if (control.value) {
//            control.parentElement.classList.add('has-value');
//        }

//        control.addEventListener('input', function () {
//            if (this.value) {
//                this.parentElement.classList.add('has-value');
//            } else {
//                this.parentElement.classList.remove('has-value');
//            }
//        });
//    });
//});