// Home Page JavaScript

document.addEventListener('DOMContentLoaded', function() {
    
    // Animate stats cards on scroll
    function animateStatsCards() {
        const cards = document.querySelectorAll('.stats-card');
        
        const observer = new IntersectionObserver((entries) => {
            entries.forEach((entry, index) => {
                if (entry.isIntersecting) {
                    setTimeout(() => {
                        entry.target.classList.add('animate-in');
                    }, index * 200);
                }
            });
        });

        cards.forEach(card => observer.observe(card));
    }

    // Counter animation for numbers
    function animateCounters() {
        const counters = document.querySelectorAll('[data-count]');
        
        counters.forEach(counter => {
            const target = parseInt(counter.getAttribute('data-count'));
            const duration = 2000;
            const increment = target / (duration / 16);
            let current = 0;

            const timer = setInterval(() => {
                current += increment;
                
                if (current >= target) {
                    current = target;
                    clearInterval(timer);
                }
                
                counter.textContent = Math.floor(current);
            }, 16);
        });
    }

    // Parallax effect for floating icons
    function initParallax() {
        const floatingElements = document.querySelectorAll('.floating-icon');
        
        window.addEventListener('scroll', () => {
            const scrolled = window.pageYOffset;
            const rate = scrolled * -0.5;
            
            floatingElements.forEach(element => {
                element.style.transform = `translateY(${rate}px)`;
            });
        });
    }

    // Quick action buttons hover effects
    function initQuickActions() {
        const quickBtns = document.querySelectorAll('.quick-add-btn');
        
        quickBtns.forEach(btn => {
            btn.addEventListener('mouseenter', function() {
                this.style.transform = 'translateY(-5px) scale(1.02)';
            });
            
            btn.addEventListener('mouseleave', function() {
                this.style.transform = 'translateY(0) scale(1)';
            });
        });
    }

    // Book card interactions
    function initBookCards() {
        const bookCards = document.querySelectorAll('.book-card');
        
        bookCards.forEach(card => {
            card.addEventListener('mouseenter', function() {
                this.style.transform = 'translateY(-8px) scale(1.02)';
                this.style.boxShadow = '0 15px 35px rgba(0, 0, 0, 0.2)';
            });
            
            card.addEventListener('mouseleave', function() {
                this.style.transform = 'translateY(0) scale(1)';
                this.style.boxShadow = '0 4px 15px rgba(0, 0, 0, 0.1)';
            });
        });
    }

    // Welcome message animation
    function initWelcomeAnimation() {
        const welcomeBanner = document.querySelector('.welcome-banner');
        
        if (welcomeBanner) {
            setTimeout(() => {
                welcomeBanner.classList.add('animate-in');
            }, 500);
        }
    }

    // Smooth scroll for internal links
    function initSmoothScroll() {
        const links = document.querySelectorAll('a[href^="#"]');
        
        links.forEach(link => {
            link.addEventListener('click', function(e) {
                e.preventDefault();
                const target = document.querySelector(this.getAttribute('href'));
                
                if (target) {
                    target.scrollIntoView({
                        behavior: 'smooth',
                        block: 'start'
                    });
                }
            });
        });
    }

    // Loading states for quick actions
    function initLoadingStates() {
        const actionBtns = document.querySelectorAll('.quick-add-btn');
        
        actionBtns.forEach(btn => {
            btn.addEventListener('click', function() {
                const originalText = this.innerHTML;
                this.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Yükleniyor...';
                this.disabled = true;
                
                // Simulate loading (actual navigation will happen)
                setTimeout(() => {
                    this.innerHTML = originalText;
                    this.disabled = false;
                }, 500);
            });
        });
    }

    // Initialize all functions
    animateStatsCards();
    animateCounters();
    initParallax();
    initQuickActions();
    initBookCards();
    initWelcomeAnimation();
    initSmoothScroll();
    initLoadingStates();

    // Add some console info for developers
    console.log('🏠 Home page JavaScript loaded successfully!');
    console.log('📚 BookTracker v1.0 - Personal Library Management System');
});