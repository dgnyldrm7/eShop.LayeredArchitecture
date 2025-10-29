// Campaign Banner JavaScript - Clean Version
(function() {
    'use strict';
    
    // Wait for DOM to be ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
    
    function init() {
        initCountdownTimer();
        initAnimations();
    }
    
    // Countdown Timer Functionality
    function initCountdownTimer() {
        var countdownElement = document.querySelector('.countdown-timer');
        if (!countdownElement) return;
        
        function updateCountdown() {
            try {
                var endDate = new Date(countdownElement.dataset.endDate);
                var now = new Date();
                var timeLeft = endDate - now;

                if (timeLeft > 0) {
                    var days = Math.floor(timeLeft / (1000 * 60 * 60 * 24));
                    var hours = Math.floor((timeLeft % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
                    var minutes = Math.floor((timeLeft % (1000 * 60 * 60)) / (1000 * 60));
                    var seconds = Math.floor((timeLeft % (1000 * 60)) / 1000);

                    updateCountdownDisplay(days, hours, minutes, seconds);
                } else {
                    updateCountdownDisplay(0, 0, 0, 0);
                    handleExpiredCampaign();
                }
            } catch (error) {
                console.warn('Campaign banner countdown error:', error);
            }
        }

        function updateCountdownDisplay(days, hours, minutes, seconds) {
            var daysElement = countdownElement.querySelector('.days');
            var hoursElement = countdownElement.querySelector('.hours');
            var minutesElement = countdownElement.querySelector('.minutes');
            var secondsElement = countdownElement.querySelector('.seconds');

            if (daysElement) daysElement.textContent = days.toString().padStart(2, '0');
            if (hoursElement) hoursElement.textContent = hours.toString().padStart(2, '0');
            if (minutesElement) minutesElement.textContent = minutes.toString().padStart(2, '0');
            if (secondsElement) secondsElement.textContent = seconds.toString().padStart(2, '0');
        }

        function handleExpiredCampaign() {
            var bannerSection = document.querySelector('.campaign-banner-section');
            if (bannerSection && !bannerSection.querySelector('.expired-message')) {
                bannerSection.style.opacity = '0.6';
                var expiredMessage = document.createElement('div');
                expiredMessage.className = 'expired-message';
                expiredMessage.innerHTML = '<p>Bu kampanya sona erdi</p>';
                expiredMessage.style.cssText = 
                    'position: absolute; ' +
                    'top: 50%; ' +
                    'left: 50%; ' +
                    'transform: translate(-50%, -50%); ' +
                    'background: rgba(239, 68, 68, 0.9); ' +
                    'color: white; ' +
                    'padding: 1rem 2rem; ' +
                    'border-radius: 50px; ' +
                    'font-weight: 600; ' +
                    'z-index: 10;';
                
                bannerSection.style.position = 'relative';
                bannerSection.appendChild(expiredMessage);
            }
        }

        // Start countdown
        updateCountdown();
        setInterval(updateCountdown, 1000);
    }

    // Animation Effects
    function initAnimations() {
        var banner = document.querySelector('.campaign-banner');
        
        if (banner) {
            // Entrance animation
            banner.style.opacity = '0';
            banner.style.transform = 'translateY(20px)';
            banner.style.transition = 'all 0.6s ease';
            
            setTimeout(function() {
                banner.style.opacity = '1';
                banner.style.transform = 'translateY(0)';
            }, 100);
        }
        
        // Countdown hover effects
        var countdownItems = document.querySelectorAll('.countdown-item');
        countdownItems.forEach(function(item) {
            item.addEventListener('mouseenter', function() {
                this.style.transform = 'translateY(-3px) scale(1.05)';
            });
            
            item.addEventListener('mouseleave', function() {
                this.style.transform = 'translateY(0) scale(1)';
            });
        });
        
        // CTA button ripple effect
        var ctaButton = document.querySelector('.campaign-btn');
        if (ctaButton) {
            ctaButton.addEventListener('click', function(e) {
                createRippleEffect(this, e);
            });
        }
    }
    
    function createRippleEffect(button, event) {
        var ripple = document.createElement('span');
        var rect = button.getBoundingClientRect();
        var size = Math.max(rect.width, rect.height);
        var x = event.clientX - rect.left - size / 2;
        var y = event.clientY - rect.top - size / 2;
        
        ripple.style.cssText = 
            'position: absolute; ' +
            'width: ' + size + 'px; ' +
            'height: ' + size + 'px; ' +
            'left: ' + x + 'px; ' +
            'top: ' + y + 'px; ' +
            'background: rgba(255, 255, 255, 0.3); ' +
            'border-radius: 50%; ' +
            'transform: scale(0); ' +
            'animation: campaignRipple 0.6s ease-out; ' +
            'pointer-events: none;';
        
        button.style.position = 'relative';
        button.style.overflow = 'hidden';
        button.appendChild(ripple);
        
        setTimeout(function() {
            if (ripple.parentNode) {
                ripple.parentNode.removeChild(ripple);
            }
        }, 600);
    }
    
    // Add ripple animation CSS
    var style = document.createElement('style');
    style.textContent = 
        '@keyframes campaignRipple { ' +
        'to { transform: scale(2); opacity: 0; } ' +
        '}';
    document.head.appendChild(style);
    
})();
