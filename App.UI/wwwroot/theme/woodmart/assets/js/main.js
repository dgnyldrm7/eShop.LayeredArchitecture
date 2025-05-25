// Woodmart Theme JavaScript - Improved Version

// Mobile Menu Controller
const MobileMenu = {
    init: function() {
        this.bindEvents();
        this.setupTabs();
    },
    
    bindEvents: function() {
        // Hamburger menu click
        const hamburger = document.querySelector('.humbeger');
        const overlay = document.querySelector('.overlay');
        const closeBtn = document.querySelector('.over');
        const mobileWrap = document.querySelector('.mobi__wrap');
        
        if (hamburger && mobileWrap) {
            hamburger.addEventListener('click', () => {
                this.openMenu();
            });
        }
        
        if (closeBtn) {
            closeBtn.addEventListener('click', () => {
                this.closeMenu();
            });
        }
        
        if (overlay) {
            overlay.addEventListener('click', () => {
                this.closeMenu();
            });
        }
        
        // ESC key to close menu
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') {
                this.closeMenu();
            }
        });
    },
    
    openMenu: function() {
        const mobileWrap = document.querySelector('.mobi__wrap');
        const overlay = document.querySelector('.overlay');
        
        if (mobileWrap) {
            mobileWrap.classList.add('showMenu');
            document.body.style.overflow = 'hidden';
        }
        
        if (overlay) {
            overlay.classList.add('show');
        }
    },
    
    closeMenu: function() {
        const mobileWrap = document.querySelector('.mobi__wrap');
        const overlay = document.querySelector('.overlay');
        
        if (mobileWrap) {
            mobileWrap.classList.remove('showMenu');
            document.body.style.overflow = '';
        }
        
        if (overlay) {
            overlay.classList.remove('show');
        }
    },
    
    setupTabs: function() {
        // Tab functionality
        window.openCity = function(evt, cityName) {
            const tabcontent = document.getElementsByClassName("tabcontent");
            const tablinks = document.getElementsByClassName("tablinks");
            
            // Hide all tab content
            for (let i = 0; i < tabcontent.length; i++) {
                tabcontent[i].classList.remove("active");
            }
            
            // Remove active class from all tabs
            for (let i = 0; i < tablinks.length; i++) {
                tablinks[i].classList.remove("active");
            }
            
            // Show selected tab content and mark tab as active
            const selectedTab = document.getElementById(cityName);
            if (selectedTab) {
                selectedTab.classList.add("active");
            }
            
            if (evt && evt.currentTarget) {
                evt.currentTarget.classList.add("active");
            }
        };
        
        // Initialize first tab as active
        const defaultTab = document.getElementById('defaultOpen');
        if (defaultTab) {
            defaultTab.click();
        }
    }
};

// Category Menu Controller
const CategoryMenu = {
    init: function() {
        this.bindEvents();
    },
    
    bindEvents: function() {
        const bannerList = document.querySelector('.banner__list');
        const categoryList = document.querySelector('.banner__list .list__about');
        
        if (!bannerList || !categoryList) return;
        
        // Toggle category menu
        const toggleElements = bannerList.querySelectorAll('.humbeger, p, .fa-angle-down');
        let isOpen = false;
        
        const toggle = () => {
            isOpen = !isOpen;
            categoryList.style.display = isOpen ? 'block' : 'none';
            
            if (isOpen) {
                categoryList.style.animation = 'slideDown 0.3s ease';
            }
        };
        
        toggleElements.forEach(element => {
            if (element) {
                element.addEventListener('click', toggle);
            }
        });
        
        // Close when clicking outside
        document.addEventListener('click', (e) => {
            if (!bannerList.contains(e.target) && isOpen) {
                isOpen = false;
                categoryList.style.display = 'none';
            }
        });
        
        // Subcategory hover effects
        const categoryItems = bannerList.querySelectorAll('.list___item');
        categoryItems.forEach(item => {
            const child = item.querySelector('.chil');
            
            if (child) {
                item.addEventListener('mouseenter', () => {
                    child.style.display = 'block';
                });
                
                item.addEventListener('mouseleave', () => {
                    child.style.display = 'none';
                });
            }
        });
    }
};

// Search Controller
const SearchController = {
    init: function() {
        this.bindEvents();
    },
    
    bindEvents: function() {
        // Main search form
        const searchForm = document.querySelector('.search-form');
        if (searchForm) {
            searchForm.addEventListener('submit', this.handleSearch);
        }
        
        // Mobile search
        const mobileSearch = document.querySelector('.mobi__wrap .search');
        if (mobileSearch) {
            const searchIcon = mobileSearch.querySelector('i');
            const searchInput = mobileSearch.querySelector('input');
            
            if (searchIcon && searchInput) {
                searchIcon.addEventListener('click', () => {
                    this.performSearch(searchInput.value);
                });
                
                searchInput.addEventListener('keypress', (e) => {
                    if (e.key === 'Enter') {
                        this.performSearch(searchInput.value);
                    }
                });
            }
        }
    },
    
    handleSearch: function(e) {
        e.preventDefault();
        const form = e.target;
        const searchTerm = form.querySelector('input[name="search"]').value;
        const category = form.querySelector('select[name="category"]').value;
        
        SearchController.performSearch(searchTerm, category);
    },
    
    performSearch: function(term, category = '') {
        if (!term.trim()) {
            alert('Please enter a search term');
            return;
        }
        
        let searchUrl = '/Search?q=' + encodeURIComponent(term);
        if (category) {
            searchUrl += '&category=' + encodeURIComponent(category);
        }
        
        window.location.href = searchUrl;
    }
};

// Product Card Controller
const ProductController = {
    init: function() {
        this.bindEvents();
    },
    
    bindEvents: function() {
        // Add to cart buttons
        document.addEventListener('click', (e) => {
            if (e.target.classList.contains('add-to-cart-btn') || 
                e.target.closest('.add-to-cart-btn')) {
                this.handleAddToCart(e);
            }
            
            // Wishlist buttons
            if (e.target.closest('.product-actions .btn[title="Add to Wishlist"]')) {
                this.handleWishlist(e);
            }
            
            // Quick view buttons
            if (e.target.closest('.product-actions .btn[title="Quick View"]')) {
                this.handleQuickView(e);
            }
        });
    },
    
    handleAddToCart: function(e) {
        e.preventDefault();
        const btn = e.target.closest('.add-to-cart-btn');
        const originalText = btn.innerHTML;
        
        // Show loading state
        btn.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Adding...';
        btn.disabled = true;
        
        // Simulate API call
        setTimeout(() => {
            btn.innerHTML = '<i class="fas fa-check me-2"></i>Added!';
            btn.classList.remove('btn-primary');
            btn.classList.add('btn-success');
            
            // Update cart count (placeholder)
            this.updateCartCount();
            
            // Reset button after 2 seconds
            setTimeout(() => {
                btn.innerHTML = originalText;
                btn.classList.remove('btn-success');
                btn.classList.add('btn-primary');
                btn.disabled = false;
            }, 2000);
        }, 1000);
    },
    
    handleWishlist: function(e) {
        e.preventDefault();
        const btn = e.target.closest('.btn');
        const icon = btn.querySelector('i');
        
        if (icon.classList.contains('far')) {
            icon.classList.remove('far');
            icon.classList.add('fas');
            btn.classList.add('text-danger');
            this.showToast('Added to wishlist');
        } else {
            icon.classList.remove('fas');
            icon.classList.add('far');
            btn.classList.remove('text-danger');
            this.showToast('Removed from wishlist');
        }
    },
    
    handleQuickView: function(e) {
        e.preventDefault();
        // Placeholder for quick view modal
        this.showToast('Quick view feature coming soon!');
    },
    
    updateCartCount: function() {
        const cartIcon = document.querySelector('.cart-icon[data-notify]');
        if (cartIcon) {
            let currentCount = parseInt(cartIcon.getAttribute('data-notify')) || 0;
            cartIcon.setAttribute('data-notify', currentCount + 1);
        }
    },
    
    showToast: function(message) {
        // Simple toast notification
        const toast = document.createElement('div');
        toast.className = 'toast-notification';
        toast.textContent = message;
        toast.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            background: #83B735;
            color: white;
            padding: 12px 20px;
            border-radius: 4px;
            z-index: 9999;
            animation: slideInRight 0.3s ease;
        `;
        
        document.body.appendChild(toast);
        
        setTimeout(() => {
            toast.style.animation = 'slideOutRight 0.3s ease';
            setTimeout(() => {
                document.body.removeChild(toast);
            }, 300);
        }, 3000);
    }
};

// Newsletter Controller
const NewsletterController = {
    init: function() {
        this.bindEvents();
    },
    
    bindEvents: function() {
        const newsletterForms = document.querySelectorAll('.newsletter-form');
        
        newsletterForms.forEach(form => {
            form.addEventListener('submit', this.handleSubmit);
        });
    },
    
    handleSubmit: function(e) {
        e.preventDefault();
        const form = e.target;
        const email = form.querySelector('input[type="email"]').value;
        const btn = form.querySelector('button');
        
        if (!email || !email.includes('@')) {
            alert('Please enter a valid email address');
            return;
        }
        
        // Show loading state
        const originalText = btn.innerHTML;
        btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i>';
        btn.disabled = true;
        
        // Simulate API call
        setTimeout(() => {
            btn.innerHTML = '<i class="fas fa-check"></i>';
            btn.classList.add('btn-success');
            form.querySelector('input').value = '';
            
            // Show success message
            ProductController.showToast('Successfully subscribed to newsletter!');
            
            // Reset button
            setTimeout(() => {
                btn.innerHTML = originalText;
                btn.classList.remove('btn-success');
                btn.disabled = false;
            }, 2000);
        }, 1500);
    }
};

// Utilities
const Utils = {
    // Debounce function for search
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
    },
    
    // Smooth scroll to element
    scrollTo: function(element) {
        if (element) {
            element.scrollIntoView({
                behavior: 'smooth',
                block: 'start'
            });
        }
    },
    
    // Format price
    formatPrice: function(price) {
        return new Intl.NumberFormat('en-US', {
            style: 'currency',
            currency: 'USD'
        }).format(price);
    }
};

// Initialize everything when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    MobileMenu.init();
    CategoryMenu.init();
    SearchController.init();
    ProductController.init();
    NewsletterController.init();
    
    // Add CSS animations
    const style = document.createElement('style');
    style.textContent = `
        @keyframes slideDown {
            from { opacity: 0; transform: translateY(-10px); }
            to { opacity: 1; transform: translateY(0); }
        }
        
        @keyframes slideInRight {
            from { transform: translateX(100%); }
            to { transform: translateX(0); }
        }
        
        @keyframes slideOutRight {
            from { transform: translateX(0); }
            to { transform: translateX(100%); }
        }
        
        .toast-notification {
            font-family: 'Lato', sans-serif;
            font-size: 14px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.15);
        }
    `;
    document.head.appendChild(style);
    
    console.log('Woodmart theme initialized successfully!');
});
        }


    }
}
tabcontent.init();
$('.owl-carousel').owlCarousel({
    loop: false,
    margin: 10,
    nav: true,
    dots: true,
    responsive: {
        0: {
            items: 1
        },
        600: {
            items: 1
        },
        1000: {
            items: 1
        }
    }
})



const gallery = {
    init: function() {
        gallery.clickFilter();
    },
    clickFilter: function() {
        $('.gallery_masonry').isotope({
            itemSelector: '.gallery__item',
            // layoutMode: 'fitRows'
        });
        $('.gallery-section .gallery__list li').click(function() {
            $('.gallery-section .gallery__list li').removeClass('gallery-active');
            $(this).addClass('gallery-active');
            var selector = $(this).attr('data-filter');
            $('.gallery_masonry').isotope({
                filter: selector
            });
            return false;
        });

    }
}
gallery.init();




function openCity(evt, cityName) {
    var i, tabcontent, tablinks;
    tabcontent = document.getElementsByClassName("tabcontent");
    for (i = 0; i < tabcontent.length; i++) {
        tabcontent[i].style.display = "none";
    }
    tablinks = document.getElementsByClassName("tablinks");
    for (i = 0; i < tablinks.length; i++) {
        tablinks[i].className = tablinks[i].className.replace(" active", "");
    }
    document.getElementById(cityName).style.display = "block";
    evt.currentTarget.className += " active";
}
// Get the element with id="defaultOpen" and click on it
document.getElementById("defaultOpen").click();