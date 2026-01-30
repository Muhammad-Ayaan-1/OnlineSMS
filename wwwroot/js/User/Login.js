// Add some interactive effects
$(document).ready(function () {
    // Add focus effect to form inputs
    $('.form-control').on('focus', function () {
        $(this).parent().find('i').css('color', '#449C8C');
    });

    $('.form-control').on('blur', function () {
        $(this).parent().find('i').css('color', '#A9CECC');
    });

    // Form submission animation
    $('form').on('submit', function () {
        $('.btn-primary').html('<i class="fas fa-spinner fa-spin"></i> Authenticating...');
        $('.btn-primary').prop('disabled', true);
    });
});