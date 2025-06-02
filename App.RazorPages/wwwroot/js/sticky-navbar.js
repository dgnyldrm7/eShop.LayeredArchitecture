// Sticky Navbar JavaScript
// Makes the navbar follow when scrolling down the page

(function() {
    'use strict';

    // Initialize sticky navbar when DOM is loaded
    document.addEventListener('DOMContentLoaded', function() {
        initStickyNavbar();
    });

    function initStickyNavbar() {
        const header = document.querySelector('.header');
        if (!header) {
            console.warn('Header element not found');
            return;
        }

        let lastScrollTop = 0;
        let isScrolling = false;

        // Throttled scroll handler for better performance
        function handleScroll() {
            if (!isScrolling) {
                requestAnimationFrame(updateNavbar);
                isScrolling = true;
            }
        }

        function updateNavbar() {
            const scrollTop = window.pageYOffset || document.documentElement.scrollTop;
            
            // Add scrolled class when scrolling down
            if (scrollTop > 100) {
                header.classList.add('scrolled');
            } else {
                header.classList.remove('scrolled');
            }

            // Optional: Hide navbar when scrolling down, show when scrolling up
            // Uncomment the following lines if you want this behavior
            /*
            if (scrollTop > lastScrollTop && scrollTop > 200) {
                // Scrolling down - hide navbar
                header.classList.add('navbar-hidden');
            } else if (scrollTop < lastScrollTop) {
                // Scrolling up - show navbar
                header.classList.remove('navbar-hidden');
            }
            */

            lastScrollTop = scrollTop <= 0 ? 0 : scrollTop; // For Mobile or negative scrolling
            isScrolling = false;
        }

        // Add scroll event listener
        window.addEventListener('scroll', handleScroll, { passive: true });

        // Handle resize events
        window.addEventListener('resize', function() {
            // Recalculate navbar positioning if needed
            updateNavbar();
        });

        console.log('Sticky navbar initialized successfully');
    }

    // Optional: Add smooth scrolling for anchor links
    function initSmoothScrolling() {
        const navLinks = document.querySelectorAll('.header__menu a[href^="#"]');
        
        navLinks.forEach(link => {
            link.addEventListener('click', function(e) {
                const href = this.getAttribute('href');
                const target = document.querySelector(href);
                
                if (target) {
                    e.preventDefault();
                    
                    const headerHeight = document.querySelector('.header').offsetHeight;
                    const targetPosition = target.offsetTop - headerHeight - 20; // 20px extra space
                    
                    window.scrollTo({
                        top: targetPosition,
                        behavior: 'smooth'
                    });
                }
            });
        });
    }

    // Initialize smooth scrolling
    document.addEventListener('DOMContentLoaded', function() {
        initSmoothScrolling();
    });

})();
