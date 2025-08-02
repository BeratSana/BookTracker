// Statistics Page JavaScript

document.addEventListener('DOMContentLoaded', function() {
    
    // Animate counters
    function animateCounters() {
        const counters = document.querySelectorAll('.counter');
        
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const counter = entry.target;
                    const target = parseInt(counter.getAttribute('data-target') || counter.textContent);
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
                    
                    observer.unobserve(counter);
                }
            });
        }, { threshold: 0.5 });

        counters.forEach(counter => observer.observe(counter));
    }

    // Animate statistics cards
    function animateStatCards() {
        const cards = document.querySelectorAll('.animated-stat-card');
        
        cards.forEach((card, index) => {
            setTimeout(() => {
                card.classList.add('animate-in');
            }, index * 200);
        });
    }

    // Initialize progress rings
    function initProgressRings() {
        const rings = document.querySelectorAll('.progress-ring');
        
        rings.forEach(ring => {
            const circle = ring.querySelector('.progress-ring-circle');
            const percentage = ring.getAttribute('data-percentage') || 0;
            const circumference = 283; // 2 * π * r (r = 45)
            const offset = circumference - (percentage / 100) * circumference;
            
            setTimeout(() => {
                circle.style.strokeDashoffset = offset;
                circle.style.stroke = getProgressColor(percentage);
            }, 500);
        });
    }

    // Get progress color based on percentage
    function getProgressColor(percentage) {
        if (percentage >= 80) return '#28a745';
        if (percentage >= 60) return '#ffc107';
        if (percentage >= 40) return '#fd7e14';
        return '#dc3545';
    }

    // Initialize chart animations (if Chart.js is available)
    function initChartAnimations() {
        if (typeof Chart !== 'undefined') {
            // Status Chart Animation
            const statusCtx = document.getElementById('statusChart');
            if (statusCtx) {
                const statusChart = new Chart(statusCtx, {
                    type: 'doughnut',
                    data: {
                        labels: ['Okudum', 'Şu An Okuyorum', 'Okumak İstiyorum', 'Yarıda Bıraktım'],
                        datasets: [{
                            data: [
                                parseInt(document.querySelector('[data-read-count]')?.getAttribute('data-read-count') || 0),
                                parseInt(document.querySelector('[data-reading-count]')?.getAttribute('data-reading-count') || 0),
                                parseInt(document.querySelector('[data-want-count]')?.getAttribute('data-want-count') || 0),
                                parseInt(document.querySelector('[data-dnf-count]')?.getAttribute('data-dnf-count') || 0)
                            ],
                            backgroundColor: ['#28a745', '#ffc107', '#6c757d', '#dc3545'],
                            borderWidth: 0
                        }]
                    },
                    options: {
                        responsive: true,
                        animation: {
                            animateRotate: true,
                            duration: 2000
                        },
                        plugins: {
                            legend: {
                                position: 'bottom'
                            }
                        }
                    }
                });
            }

            // Monthly Chart Animation
            const monthlyCtx = document.getElementById('monthlyChart');
            if (monthlyCtx) {
                const monthlyChart = new Chart(monthlyCtx, {
                    type: 'line',
                    data: {
                        labels: ['Oca', 'Şub', 'Mar', 'Nis', 'May', 'Haz'],
                        datasets: [{
                            label: 'Okunan Kitap',
                            data: [2, 5, 3, 8, 4, 6],
                            borderColor: '#667eea',
                            backgroundColor: 'rgba(102, 126, 234, 0.1)',
                            fill: true,
                            tension: 0.4
                        }]
                    },
                    options: {
                        responsive: true,
                        animation: {
                            duration: 2000,
                            easing: 'easeInOutQuart'
                        },
                        scales: {
                            y: {
                                beginAtZero: true
                            }
                        }
                    }
                });
            }
        }
    }

    // Animate achievement badges
    function animateAchievements() {
        const badges = document.querySelectorAll('.achievement-badge');
        
        badges.forEach((badge, index) => {
            setTimeout(() => {
                badge.style.animation = 'badgePulse 2s infinite';
                badge.style.opacity = '1';
                badge.style.transform = 'scale(1)';
            }, index * 300);
        });
    }

    // Reading timeline animation
    function animateTimeline() {
        const timelineItems = document.querySelectorAll('.timeline-item');
        
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.style.opacity = '1';
                    entry.target.style.transform = 'translateX(0)';
                }
            });
        }, { threshold: 0.3 });

        timelineItems.forEach(item => {
            item.style.opacity = '0';
            item.style.transform = 'translateX(-50px)';
            item.style.transition = 'all 0.6s ease';
            observer.observe(item);
        });
    }

    // Goal progress animation
    function animateGoalProgress() {
        const progressBars = document.querySelectorAll('.goal-progress-fill');
        
        progressBars.forEach(bar => {
            const targetWidth = bar.getAttribute('data-width') || '0%';
            
            setTimeout(() => {
                bar.style.width = targetWidth;
            }, 1000);
        });
    }

    // Book hover effects in grid
    function initBookHoverEffects() {
        const miniBooks = document.querySelectorAll('.mini-book-cover');
        
        miniBooks.forEach(book => {
            book.addEventListener('mouseenter', function() {
                this.style.transform = 'scale(1.1) rotate(2deg)';
                this.style.zIndex = '10';
            });
            
            book.addEventListener('mouseleave', function() {
                this.style.transform = 'scale(1) rotate(0deg)';
                this.style.zIndex = '1';
            });
        });
    }

    // Trend arrow animations
    function animateTrendArrows() {
        const arrows = document.querySelectorAll('.trend-arrow');
        
        arrows.forEach(arrow => {
            const isUp = arrow.classList.contains('trend-up');
            const isDown = arrow.classList.contains('trend-down');
            
            if (isUp) {
                arrow.style.animation = 'bounce 1s infinite';
            } else if (isDown) {
                arrow.style.animation = 'bounce 1s infinite reverse';
            }
        });
    }

    // Intersection observer for scroll animations
    function initScrollAnimations() {
        const elements = document.querySelectorAll('[data-animate]');
        
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const animation = entry.target.getAttribute('data-animate');
                    entry.target.classList.add(animation);
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.2 });

        elements.forEach(element => observer.observe(element));
    }

    // Loading state management
    function showLoadingState() {
        const containers = document.querySelectorAll('.chart-container');
        
        containers.forEach(container => {
            container.innerHTML = `
                <div class="stats-loading">
                    <div class="loading-spinner"></div>
                    <span class="ms-3">İstatistikler yükleniyor...</span>
                </div>
            `;
        });
    }

    // Export statistics data
    function initExportFunctionality() {
        const exportBtn = document.querySelector('#exportStats');
        
        if (exportBtn) {
            exportBtn.addEventListener('click', function() {
                const statsData = {
                    totalBooks: document.querySelector('[data-total-books]')?.textContent || 0,
                    readBooks: document.querySelector('[data-read-books]')?.textContent || 0,
                    currentlyReading: document.querySelector('[data-reading-books]')?.textContent || 0,
                    wantToRead: document.querySelector('[data-want-books]')?.textContent || 0,
                    exportDate: new Date().toISOString()
                };
                
                const dataStr = JSON.stringify(statsData, null, 2);
                const dataBlob = new Blob([dataStr], {type: 'application/json'});
                const url = URL.createObjectURL(dataBlob);
                
                const link = document.createElement('a');
                link.href = url;
                link.download = 'booktracker-stats.json';
                link.click();
                
                URL.revokeObjectURL(url);
            });
        }
    }

    // Initialize all functions
    animateCounters();
    animateStatCards();
    initProgressRings();
    initChartAnimations();
    animateAchievements();
    animateTimeline();
    animateGoalProgress();
    initBookHoverEffects();
    animateTrendArrows();
    initScrollAnimations();
    initExportFunctionality();

    console.log('📊 Statistics page JavaScript loaded successfully!');
    console.log('📈 Interactive charts and animations ready!');
});