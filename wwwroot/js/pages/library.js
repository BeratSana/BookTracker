// Library Page JavaScript

document.addEventListener('DOMContentLoaded', function() {
    
    // Initialize masonry layout for book grid
    function initMasonryLayout() {
        const grid = document.querySelector('.book-grid');
        if (!grid) return;

        // Simple masonry-like layout
        function layoutBooks() {
            const items = grid.querySelectorAll('.book-item');
            const columns = Math.floor(grid.offsetWidth / 300);
            const columnHeights = new Array(columns).fill(0);
            
            items.forEach(item => {
                const shortestColumn = columnHeights.indexOf(Math.min(...columnHeights));
                item.style.transform = `translateY(${columnHeights[shortestColumn]}px)`;
                columnHeights[shortestColumn] += item.offsetHeight + 20;
            });
        }

        layoutBooks();
        window.addEventListener('resize', layoutBooks);
    }

    // Animate book cards on scroll
    function animateBookCards() {
        const cards = document.querySelectorAll('.book-item');
        
        const observer = new IntersectionObserver((entries) => {
            entries.forEach((entry, index) => {
                if (entry.isIntersecting) {
                    setTimeout(() => {
                        entry.target.style.opacity = '1';
                        entry.target.style.transform = 'translateY(0)';
                    }, index * 100);
                }
            });
        }, { threshold: 0.1 });

        cards.forEach(card => {
            card.style.opacity = '0';
            card.style.transform = 'translateY(30px)';
            card.style.transition = 'all 0.6s ease';
            observer.observe(card);
        });
    }

    // Filter functionality
    function initFilters() {
        const filterBtns = document.querySelectorAll('.filter-btn');
        const bookItems = document.querySelectorAll('.book-item');

        filterBtns.forEach(btn => {
            btn.addEventListener('click', function() {
                const filter = this.getAttribute('data-filter');
                
                // Update active button
                filterBtns.forEach(b => b.classList.remove('active'));
                this.classList.add('active');
                
                // Filter books
                bookItems.forEach(item => {
                    const status = item.getAttribute('data-status');
                    
                    if (filter === 'all' || status === filter) {
                        item.style.display = 'block';
                        setTimeout(() => {
                            item.style.opacity = '1';
                            item.style.transform = 'scale(1)';
                        }, 100);
                    } else {
                        item.style.opacity = '0';
                        item.style.transform = 'scale(0.8)';
                        setTimeout(() => {
                            item.style.display = 'none';
                        }, 300);
                    }
                });
            });
        });
    }

    // Search functionality
    function initSearch() {
        const searchInput = document.querySelector('.library-search');
        if (!searchInput) return;

        let searchTimeout;
        
        searchInput.addEventListener('input', function() {
            clearTimeout(searchTimeout);
            const query = this.value.toLowerCase();
            
            searchTimeout = setTimeout(() => {
                const bookItems = document.querySelectorAll('.book-item');
                
                bookItems.forEach(item => {
                    const title = item.querySelector('.book-title')?.textContent.toLowerCase() || '';
                    const author = item.querySelector('.book-author')?.textContent.toLowerCase() || '';
                    
                    if (title.includes(query) || author.includes(query) || query === '') {
                        item.style.display = 'block';
                        item.style.opacity = '1';
                    } else {
                        item.style.opacity = '0';
                        setTimeout(() => {
                            if (item.style.opacity === '0') {
                                item.style.display = 'none';
                            }
                        }, 300);
                    }
                });
            }, 300);
        });
    }

    // Book cover loading effects
    function initBookCoverLoading() {
        const bookCovers = document.querySelectorAll('.book-cover img');
        
        bookCovers.forEach(img => {
            if (!img.complete) {
                img.style.opacity = '0';
                img.addEventListener('load', function() {
                    this.style.transition = 'opacity 0.5s ease';
                    this.style.opacity = '1';
                });
            }
        });
    }

    // Reading progress indicators
    function initReadingProgress() {
        const progressBars = document.querySelectorAll('.reading-progress');
        
        progressBars.forEach(bar => {
            const progress = bar.getAttribute('data-progress');
            const progressFill = bar.querySelector('.progress-fill');
            
            if (progressFill) {
                setTimeout(() => {
                    progressFill.style.width = progress + '%';
                }, 500);
            }
        });
    }

    // Rating stars interaction
    function initRatingStars() {
        const starContainers = document.querySelectorAll('.rating-stars');
        
        starContainers.forEach(container => {
            const stars = container.querySelectorAll('.star');
            
            stars.forEach((star, index) => {
                star.addEventListener('mouseenter', function() {
                    for (let i = 0; i <= index; i++) {
                        stars[i].classList.add('star-hover');
                    }
                });
                
                star.addEventListener('mouseleave', function() {
                    stars.forEach(s => s.classList.remove('star-hover'));
                });
                
                star.addEventListener('click', function() {
                    const rating = index + 1;
                    container.setAttribute('data-rating', rating);
                    
                    stars.forEach((s, i) => {
                        if (i < rating) {
                            s.classList.add('star-filled');
                        } else {
                            s.classList.remove('star-filled');
                        }
                    });
                });
            });
        });
    }

    // Lazy loading for book covers
    function initLazyLoading() {
        const images = document.querySelectorAll('img[data-src]');
        
        const imageObserver = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const img = entry.target;
                    img.src = img.getAttribute('data-src');
                    img.classList.add('fade-in');
                    imageObserver.unobserve(img);
                }
            });
        });

        images.forEach(img => imageObserver.observe(img));
    }

    // Pagination smooth transitions
    function initPagination() {
        const paginationLinks = document.querySelectorAll('.pagination .page-link');
        
        paginationLinks.forEach(link => {
            link.addEventListener('click', function(e) {
                const url = this.getAttribute('href');
                if (url && url !== '#') {
                    e.preventDefault();
                    
                    // Add loading state
                    document.body.style.opacity = '0.7';
                    
                    // Navigate after animation
                    setTimeout(() => {
                        window.location.href = url;
                    }, 300);
                }
            });
        });
    }

    // Initialize all functions
    initMasonryLayout();
    animateBookCards();
    initFilters();
    initSearch();
    initBookCoverLoading();
    initReadingProgress();
    initRatingStars();
    initLazyLoading();
    initPagination();

    console.log('📚 Library page JavaScript loaded successfully!');
});