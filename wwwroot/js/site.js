/**
 * BookTracker - Modern JavaScript Effects
 */

// Global BookTracker object
window.BookTracker = {
    // Toast notification system
    showToast: function(type, message, duration = 5000) {
        const toastClass = type === 'success' ? 'bg-success' : 
                          type === 'warning' ? 'bg-warning' : 
                          type === 'info' ? 'bg-info' : 'bg-danger';
        const iconClass = type === 'success' ? 'fa-check-circle' : 
                         type === 'warning' ? 'fa-exclamation-triangle' : 
                         type === 'info' ? 'fa-info-circle' : 'fa-exclamation-circle';
        const title = type === 'success' ? 'Başarılı' : 
                     type === 'warning' ? 'Uyarı' : 
                     type === 'info' ? 'Bilgi' : 'Hata';
        
        const toast = $(`
            <div class="toast border-0 ${toastClass} text-white" role="alert">
                <div class="toast-header ${toastClass} text-white border-0">
                    <i class="fas ${iconClass} me-2"></i>
                    <strong class="me-auto">${title}</strong>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="toast"></button>
                </div>
                <div class="toast-body">${message}</div>
            </div>
        `);
        
        // Ensure toast container exists
        if ($('.toast-container').length === 0) {
            $('body').append('<div class="toast-container position-fixed top-0 end-0 p-3" style="z-index: 1055;"></div>');
        }
        
        $('.toast-container').append(toast);
        const bsToast = new bootstrap.Toast(toast[0], { autohide: true, delay: duration });
        bsToast.show();
        
        toast.on('hidden.bs.toast', function() {
            $(this).remove();
        });
        
        return bsToast;
    },

    // Loading state management
    setLoading: function(element, loading = true) {
        const $el = $(element);
        
        if (loading) {
            $el.prop('disabled', true).addClass('loading');
            if (!$el.data('original-html')) {
                $el.data('original-html', $el.html());
            }
            $el.html('<i class="fas fa-spinner fa-spin me-2"></i>Yükleniyor...');
        } else {
            $el.prop('disabled', false).removeClass('loading');
            const originalHtml = $el.data('original-html');
            if (originalHtml) {
                $el.html(originalHtml);
            }
        }
    },

    // Debounce function
    debounce: function(func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    }
};

// DOM Ready initialization
$(document).ready(function() {
    
    // Initialize tooltips
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function(tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
    
    // Card hover effects
    $('.card').hover(
        function() {
            $(this).addClass('shadow-lg').css('transform', 'translateY(-2px)');
        },
        function() {
            $(this).removeClass('shadow-lg').css('transform', 'translateY(0)');
        }
    );
    
    // Smooth scroll for anchor links
    $('a[href^="#"]').click(function(e) {
        e.preventDefault();
        const target = $(this.getAttribute('href'));
        if (target.length) {
            $('html, body').animate({
                scrollTop: target.offset().top - 80
            }, 800);
        }
    });
    
    // Form enhancements
    $('form').on('submit', function() {
        const $submitBtn = $(this).find('button[type="submit"]');
        if ($submitBtn.length) {
            BookTracker.setLoading($submitBtn, true);
            setTimeout(() => BookTracker.setLoading($submitBtn, false), 10000);
        }
    });
    
    // Animation on scroll
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('animate-in');
            }
        });
    }, { threshold: 0.1 });
    
    document.querySelectorAll('.fade-in-up, .slide-in-left, .scale-in').forEach(el => {
        observer.observe(el);
    });
    
    // Character counter for textareas
    $('textarea[maxlength]').each(function() {
        const $textarea = $(this);
        const maxLength = parseInt($textarea.attr('maxlength'));
        const $counter = $('<div class="character-counter text-muted small mt-1"></div>');
        $textarea.after($counter);
        
        function updateCounter() {
            const currentLength = $textarea.val().length;
            $counter.text(`${currentLength}/${maxLength}`);
            
            if (currentLength > maxLength * 0.9) {
                $counter.removeClass('text-muted').addClass('text-warning');
            } else if (currentLength > maxLength * 0.95) {
                $counter.removeClass('text-warning').addClass('text-danger');
            } else {
                $counter.removeClass('text-warning text-danger').addClass('text-muted');
            }
        }
        
        $textarea.on('input', updateCounter);
        updateCounter();
    });
    
    // Password strength indicator
    $('input[type="password"]').on('input', function() {
        const password = $(this).val();
        let strength = 0;
        
        if (password.length >= 8) strength += 25;
        if (/[a-z]/.test(password)) strength += 20;
        if (/[A-Z]/.test(password)) strength += 20;
        if (/[0-9]/.test(password)) strength += 20;
        if (/[^A-Za-z0-9]/.test(password)) strength += 15;
        
        let $indicator = $(this).siblings('.password-strength');
        if ($indicator.length === 0) {
            $indicator = $('<div class="password-strength mt-2"></div>');
            $(this).after($indicator);
        }
        
        const strengthText = strength < 40 ? 'Zayıf' : 
                            strength < 70 ? 'Orta' : 
                            strength < 90 ? 'Güçlü' : 'Çok Güçlü';
        
        const strengthClass = strength < 40 ? 'bg-danger' : 
                             strength < 70 ? 'bg-warning' : 
                             strength < 90 ? 'bg-info' : 'bg-success';
        
        $indicator.html(`
            <div class="progress" style="height: 5px;">
                <div class="progress-bar ${strengthClass}" style="width: ${strength}%"></div>
            </div>
            <small class="text-muted">Şifre gücü: ${strengthText}</small>
        `);
    });
    
    // Live search with debouncing
    $('input[data-live-search]').each(function() {
        const $input = $(this);
        const debouncedSearch = BookTracker.debounce(function(value) {
            // Implement live search logic here
            console.log('Searching for:', value);
        }, 300);
        
        $input.on('input', function() {
            debouncedSearch($(this).val());
        });
    });
    
    // Auto-resize textareas
    $('textarea.auto-resize').each(function() {
        const $textarea = $(this);
        
        function resize() {
            $textarea.css('height', 'auto');
            $textarea.css('height', $textarea[0].scrollHeight + 'px');
        }
        
        $textarea.on('input', resize);
        resize();
    });
});

// Custom easing for jQuery animations
$.easing.easeInOutCubic = function(x) {
    return x < 0.5 ? 4 * x * x * x : 1 - Math.pow(-2 * x + 2, 3) / 2;
};