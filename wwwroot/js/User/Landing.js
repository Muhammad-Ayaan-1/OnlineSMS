//// Mobile menu toggle
//document.querySelector('.mobile-menu-btn').addEventListener('click', function () {
//    const nav = document.querySelector('nav ul');
//    nav.style.display = nav.style.display === 'flex' ? 'none' : 'flex';
//});

//// Smooth scrolling for navigation links
//document.querySelectorAll('nav a').forEach(link => {
//    link.addEventListener('click', function (e) {
//        e.preventDefault();
//        const targetId = this.getAttribute('href');
//        const targetSection = document.querySelector(targetId);

//        window.scrollTo({
//            top: targetSection.offsetTop - 80,
//            behavior: 'smooth'
//        });

//        // Close mobile menu if open
//        if (window.innerWidth <= 768) {
//            document.querySelector('nav ul').style.display = 'none';
//        }
//    });
//});

// Add animation to feature cards on scroll
const observerOptions = {
    threshold: 0.2
};

const observer = new IntersectionObserver((entries) => {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.style.opacity = '1';
            entry.target.style.transform = 'translateY(0)';
        }
    });
}, observerOptions);

// Observe feature cards
document.querySelectorAll('.feature-card').forEach(card => {
    card.style.opacity = '0';
    card.style.transform = 'translateY(20px)';
    card.style.transition = 'opacity 0.5s, transform 0.5s';
    observer.observe(card);
});

// Chat bubbles animation in hero section
const chatBubbles = document.querySelectorAll('.chat-bubble');
chatBubbles.forEach((bubble, index) => {
    bubble.style.opacity = '0';
    bubble.style.transform = 'translateY(20px)';

    setTimeout(() => {
        bubble.style.transition = 'opacity 0.5s, transform 0.5s';
        bubble.style.opacity = '1';
        bubble.style.transform = 'translateY(0)';
    }, 500 + (index * 300));
});