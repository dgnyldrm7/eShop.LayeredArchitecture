// Mobile Menu JavaScript

class MobileMenuHandler {
    constructor() {
        this.mobileMenuTrigger = document.getElementById('mobile-menu-trigger');
        this.mobileMenu = document.getElementById('mobile-menu');
        this.mobileMenuClose = document.getElementById('mobile-menu-close');
        this.mobileMenuOverlay = document.getElementById('mobile-menu-bg-overlay');
        this.body = document.body;
        
        this.init();
    }
    
    init() {
        if (!this.mobileMenuTrigger || !this.mobileMenu) {
            console.warn('Mobile menu elements not found');
            return;
        }
        
        this.bindEvents();
        this.setupSubmenuToggles();
    }
    
    bindEvents() {
        // Hamburger menu click
        this.mobileMenuTrigger.addEventListener('click', (e) => {
            e.preventDefault();
            this.openMenu();
        });
        
        // Close button click
        if (this.mobileMenuClose) {
            this.mobileMenuClose.addEventListener('click', (e) => {
                e.preventDefault();
                this.closeMenu();
            });
        }
        
        // Overlay click to close
        if (this.mobileMenuOverlay) {
            this.mobileMenuOverlay.addEventListener('click', () => {
                this.closeMenu();
            });
        }
        
        // ESC key to close menu
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape' && this.isMenuOpen()) {
                this.closeMenu();
            }
        });
        
        // Window resize - close menu on larger screens
        window.addEventListener('resize', () => {
            if (window.innerWidth > 767 && this.isMenuOpen()) {
                this.closeMenu();
            }
        });
    }
    
    setupSubmenuToggles() {
        const submenuOpeners = this.mobileMenu.querySelectorAll('.wd-nav-opener');
        
        submenuOpeners.forEach(opener => {
            opener.addEventListener('click', (e) => {
                e.preventDefault();
                e.stopPropagation();
                
                const parentLi = opener.closest('.menu-item-has-children');
                const submenu = parentLi.querySelector('.wd-sub-menu');
                
                if (submenu) {
                    const isOpen = submenu.classList.contains('active');
                    
                    // Close all other submenus at the same level
                    const siblingItems = parentLi.parentNode.querySelectorAll('.menu-item-has-children');
                    siblingItems.forEach(item => {
                        if (item !== parentLi) {
                            const siblingSubmenu = item.querySelector('.wd-sub-menu');
                            const siblingOpener = item.querySelector('.wd-nav-opener');
                            if (siblingSubmenu) {
                                siblingSubmenu.classList.remove('active');
                                this.slideUp(siblingSubmenu);
                            }
                            if (siblingOpener) {
                                siblingOpener.classList.remove('wd-active');
                            }
                        }
                    });
                    
                    // Toggle current submenu
                    if (isOpen) {
                        submenu.classList.remove('active');
                        opener.classList.remove('wd-active');
                        this.slideUp(submenu);
                    } else {
                        submenu.classList.add('active');
                        opener.classList.add('wd-active');
                        this.slideDown(submenu);
                    }
                }
            });
        });
    }
    
    openMenu() {
        this.mobileMenu.classList.add('wd-opened');
        if (this.mobileMenuOverlay) {
            this.mobileMenuOverlay.classList.add('wd-close-side-opened');
        }
        this.body.classList.add('mobile-menu-open');
        
        // Trigger any custom events
        const event = new CustomEvent('mobileMenuOpened');
        document.dispatchEvent(event);
    }
    
    closeMenu() {
        this.mobileMenu.classList.remove('wd-opened');
        if (this.mobileMenuOverlay) {
            this.mobileMenuOverlay.classList.remove('wd-close-side-opened');
        }
        this.body.classList.remove('mobile-menu-open');
        
        // Close all open submenus
        const openSubmenus = this.mobileMenu.querySelectorAll('.wd-sub-menu.active');
        const activeOpeners = this.mobileMenu.querySelectorAll('.wd-nav-opener.wd-active');
        
        openSubmenus.forEach(submenu => {
            submenu.classList.remove('active');
            this.slideUp(submenu);
        });
        
        activeOpeners.forEach(opener => {
            opener.classList.remove('wd-active');
        });
        
        // Trigger any custom events
        const event = new CustomEvent('mobileMenuClosed');
        document.dispatchEvent(event);
    }
    
    isMenuOpen() {
        return this.mobileMenu.classList.contains('wd-opened');
    }
    
    // Smooth slide down animation
    slideDown(element) {
        element.style.display = 'block';
        element.style.height = '0px';
        element.style.overflow = 'hidden';
        element.style.transition = 'height 0.3s ease';
        
        // Get the full height
        const height = element.scrollHeight + 'px';
        
        // Trigger reflow
        element.offsetHeight;
        
        // Set the height
        element.style.height = height;
        
        // Clean up after animation
        setTimeout(() => {
            element.style.height = '';
            element.style.overflow = '';
            element.style.transition = '';
        }, 300);
    }
    
    // Smooth slide up animation
    slideUp(element) {
        element.style.height = element.scrollHeight + 'px';
        element.style.overflow = 'hidden';
        element.style.transition = 'height 0.3s ease';
        
        // Trigger reflow
        element.offsetHeight;
        
        // Set height to 0
        element.style.height = '0px';
        
        // Hide after animation
        setTimeout(() => {
            element.style.display = 'none';
            element.style.height = '';
            element.style.overflow = '';
            element.style.transition = '';
        }, 300);
    }
}

// Alternative simple implementation for compatibility
const SimpleMobileMenu = {
    init: function() {
        this.bindEvents();
    },
    
    bindEvents: function() {
        // Hamburger menu click
        const hamburger = document.querySelector('.canvas__open, #mobile-menu-trigger');
        const mobileMenu = document.querySelector('.mobile-nav, #mobile-menu');
        const closeBtn = document.querySelector('.close-side-widget, #mobile-menu-close');
        const overlay = document.querySelector('.wd-close-side, #mobile-menu-bg-overlay');
        
        if (hamburger && mobileMenu) {
            hamburger.addEventListener('click', (e) => {
                e.preventDefault();
                this.openMenu();
            });
        }
        
        if (closeBtn) {
            closeBtn.addEventListener('click', (e) => {
                e.preventDefault();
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
        
        // Submenu toggles
        this.setupSubmenus();
    },
    
    setupSubmenus: function() {
        const openers = document.querySelectorAll('.wd-nav-opener');
        
        openers.forEach(opener => {
            opener.addEventListener('click', (e) => {
                e.preventDefault();
                e.stopPropagation();
                
                const parentLi = opener.closest('.menu-item-has-children');
                const submenu = parentLi.querySelector('.wd-sub-menu');
                
                if (submenu) {
                    if (submenu.style.display === 'block') {
                        submenu.style.display = 'none';
                        opener.classList.remove('wd-active');
                    } else {
                        submenu.style.display = 'block';
                        opener.classList.add('wd-active');
                    }
                }
            });
        });
    },
    
    openMenu: function() {
        const mobileMenu = document.querySelector('.mobile-nav, #mobile-menu');
        const overlay = document.querySelector('.wd-close-side, #mobile-menu-bg-overlay');
        
        if (mobileMenu) {
            mobileMenu.classList.add('wd-opened');
        }
        
        if (overlay) {
            overlay.classList.add('wd-close-side-opened');
        }
        
        document.body.style.overflow = 'hidden';
    },
    
    closeMenu: function() {
        const mobileMenu = document.querySelector('.mobile-nav, #mobile-menu');
        const overlay = document.querySelector('.wd-close-side, #mobile-menu-bg-overlay');
        
        if (mobileMenu) {
            mobileMenu.classList.remove('wd-opened');
        }
        
        if (overlay) {
            overlay.classList.remove('wd-close-side-opened');
        }
        
        document.body.style.overflow = '';
        
        // Close all submenus
        const submenus = document.querySelectorAll('.wd-sub-menu');
        const openers = document.querySelectorAll('.wd-nav-opener');
        
        submenus.forEach(submenu => {
            submenu.style.display = 'none';
        });
        
        openers.forEach(opener => {
            opener.classList.remove('wd-active');
        });
    }
};

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', function() {
    // Try modern implementation first, fallback to simple
    try {
        new MobileMenuHandler();
    } catch (error) {
        console.warn('Using fallback mobile menu implementation');
        SimpleMobileMenu.init();
    }
});

// Also initialize on window load for safety
window.addEventListener('load', function() {
    // Check if mobile menu is already initialized
    const mobileMenu = document.querySelector('#mobile-menu');
    if (mobileMenu && !mobileMenu.hasAttribute('data-initialized')) {
        try {
            new MobileMenuHandler();
        } catch (error) {
            SimpleMobileMenu.init();
        }
        mobileMenu.setAttribute('data-initialized', 'true');
    }
});

// Export for global use
window.MobileMenuHandler = MobileMenuHandler;
window.SimpleMobileMenu = SimpleMobileMenu;
