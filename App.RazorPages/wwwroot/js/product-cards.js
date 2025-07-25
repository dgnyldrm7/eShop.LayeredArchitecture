/**
 * Modern E-commerce Product Cards JavaScript
 * Handles interactive features for product cards
 */

class ProductCardManager {
    constructor() {
        this.init();
    }    init() {
        this.bindEvents();
        this.handleLoadingStates();
        this.setupQuickView();
        this.setupAddToCart();
        this.setupNotifyMe();
        this.setupFavorites();
        this.setupCategoryFilters();
    }

    bindEvents() {
        // Add to cart buttons
        document.addEventListener('click', (e) => {
            if (e.target.classList.contains('btn-add-to-cart')) {
                this.handleAddToCart(e.target);
            }
        });

        // Notify me buttons
        document.addEventListener('click', (e) => {
            if (e.target.classList.contains('btn-notify-me')) {
                this.handleNotifyMe(e.target);
            }
        });        // Quick view buttons
        document.addEventListener('click', (e) => {
            if (e.target.classList.contains('btn-quick-view')) {
                e.preventDefault();
                this.handleQuickView(e.target);
            }
        });        // Favorite buttons
        document.addEventListener('click', (e) => {
            if (e.target.classList.contains('btn-favorite') || e.target.closest('.btn-favorite')) {
                e.preventDefault();
                e.stopPropagation();
                const button = e.target.classList.contains('btn-favorite') ? e.target : e.target.closest('.btn-favorite');
                this.handleFavorite(button);
            }
        });

        // Fullscreen buttons
        document.addEventListener('click', (e) => {
            if (e.target.classList.contains('btn-fullscreen') || e.target.closest('.btn-fullscreen')) {
                e.preventDefault();
                e.stopPropagation();
                const button = e.target.classList.contains('btn-fullscreen') ? e.target : e.target.closest('.btn-fullscreen');
                this.handleFullscreen(button);
            }        });

        // Category filter buttons
        document.addEventListener('click', (e) => {
            if (e.target.classList.contains('category-btn')) {
                this.handleCategoryFilter(e.target);
            }
        });

        // Keyboard navigation support
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Enter' || e.key === ' ') {
                if (e.target.classList.contains('product-card')) {
                    const quickViewBtn = e.target.querySelector('.btn-quick-view');
                    if (quickViewBtn) {
                        e.preventDefault();
                        this.handleQuickView(quickViewBtn);
                    }
                }
            }
        });
    }




    handleAddToCart(button) {
        const productId = button.getAttribute('data-product-id');
        const productCard = button.closest('.product-card');

        this.setLoadingState(button, 'Ekleniyor...');
        productCard.classList.add('loading');

        const formData = new FormData();
        formData.append('productId', productId);

        setTimeout(() => {
            fetch('/api/BasketManager/product/add-basket', {
                method: 'POST',
                body: formData
            })
                .then(response => {
                    if (response.status === 401 || response.status === 403 || response.status === 500) {
                        // oturum açma sayfasına yönlendir ve zinciri kır
                        window.location.href = "/User/Login";
                        throw new Error("Oturum açmanız gerekiyor.");
                    }

                    if (!response.ok) {
                        throw new Error("İstek başarısız.");
                    }

                    return response.text();
                })
                .then(message => {
                    this.showSuccessMessage("Seçtiğin Ürün Sepete Eklendi ❤️");

                    if (typeof updateNavbarCounts === 'function') {
                        updateNavbarCounts();
                    } else if (typeof this.updateCartCount === 'function') {
                        this.updateCartCount();
                    }
                })
                .catch(error => {
                    // Eğer login yönlendirmesi yapıldıysa burada ekstra işlem yapma
                    if (error.message !== "Oturum açmanız gerekiyor.") {
                        this.showErrorMessage(error.message);
                    }
                })
                .finally(() => {
                    this.removeLoadingState(button, 'Sepete Ekle');
                    productCard.classList.remove('loading');
                });
        }, 1000);

        this.trackEvent('add_to_cart', {
            product_id: productId,
            source: 'product_grid'
        });
    }









    handleNotifyMe(button) {
        const productId = button.getAttribute('data-product-id');
        const productCard = button.closest('.product-card');
        
        // Show email input modal or redirect to notification signup
        this.showNotifyModal(productId);
        
        // Track analytics event
        this.trackEvent('notify_me', {
            product_id: productId,
            source: 'product_grid'
        });
    }    handleQuickView(button) {
        const productUrl = button.getAttribute('href');
        const productCard = button.closest('.product-card');
        const productId = button.getAttribute('data-product-id');
        
        // Add pulse animation to button
        button.classList.add('animate-view');
        
        // Add loading state to card
        productCard.classList.add('loading');
        
        // Track analytics event
        this.trackEvent('quick_view', {
            product_id: productId,
            source: 'product_grid'
        });
        
        // Open product in modal or redirect
        this.openQuickView(productUrl);
        
        setTimeout(() => {
            productCard.classList.remove('loading');
            button.classList.remove('animate-view');
        }, 500);
    }






    



    async handleFavorite(button) {

        const productId = button.getAttribute('data-product-id');
        const icon = button.querySelector('i');

        button.classList.add('animate-heart');

        try {
            const formData = new FormData();
            formData.append('productId', productId);

            const response = await fetch('/api/favoritemanager/product/add-favorite', {
                method: 'POST',
                body: formData
            });

            if (response.status === 500) {
                window.location.href = "User/Login";
                return;
            }

            const result = await response.text();

            if (!response.ok) throw new Error(result);

            const isRemoving = result.toLowerCase().includes('çıkarıldı');
            const isAdding = result.toLowerCase().includes('eklendi');

            if (isRemoving) {
                button.classList.remove('favorited');
                icon.classList.remove('fas');
                icon.classList.add('far');
                this.showSuccessMessage('Favorilerden Silindi :(');
                this.trackEvent('remove_favorite', { product_id: productId });
                this.saveFavoriteState(productId, false);
                await updateNavbarCounts();

            } else if (isAdding) {
                button.classList.add('favorited');
                icon.classList.remove('far');
                icon.classList.add('fas');
                this.showSuccessMessage('Favorilere Eklendi ❤️');
                this.trackEvent('add_favorite', { product_id: productId });
                this.saveFavoriteState(productId, true);
                await updateNavbarCounts();

            } else {
                this.showSuccessMessage(result);
            }

        } catch (error) {
            this.showSuccessMessage('İşlem başarısız: Ürün bulunamadı!');
        }

        setTimeout(() => {
            button.classList.remove('animate-heart');
        }, 600);
    }





    handleFullscreen(button) {
        const productId = button.getAttribute('data-product-id');
        const imageUrl = button.getAttribute('data-image-url');
        
        // Add expand animation
        button.classList.add('animate-expand');
        
        // Create and show fullscreen modal
        this.showFullscreenModal(imageUrl, productId);
        
        // Remove animation class after animation completes
        setTimeout(() => {
            button.classList.remove('animate-expand');
        }, 400);
        
        // Track analytics event
        this.trackEvent('fullscreen_view', {
            product_id: productId,
            source: 'product_grid'
        });
    }

    setLoadingState(button, text) {
        button.disabled = true;
        button.textContent = text;
        button.style.opacity = '0.7';
    }

    removeLoadingState(button, originalText) {
        button.disabled = false;
        button.textContent = originalText;
        button.style.opacity = '1';
    }

    showSuccessMessage(message) {
        // Create toast notification
        const toast = document.createElement('div');
        toast.className = 'success-toast';
        toast.textContent = message;
        toast.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            background: #2ecc71;
            color: white;
            padding: 12px 20px;
            border-radius: 4px;
            z-index: 1000;
            font-size: 0.9rem;
            font-weight: 500;
            opacity: 0;
            transform: translateX(100%);
            transition: all 0.3s ease;
        `;
        
        document.body.appendChild(toast);
        
        // Animate in
        setTimeout(() => {
            toast.style.opacity = '1';
            toast.style.transform = 'translateX(0)';
        }, 100);
        
        // Remove after 3 seconds
        setTimeout(() => {
            toast.style.opacity = '0';
            toast.style.transform = 'translateX(100%)';
            setTimeout(() => {
                document.body.removeChild(toast);
            }, 300);
        }, 3000);
    }    showNotifyModal(productId) {
        // Simple implementation - in real app, use a proper modal library
        const email = prompt('Enter your email to be notified when this product is back in stock:');
        
        if (email && this.isValidEmail(email)) {
            // Simulate API call to save notification request
            this.showSuccessMessage('We\'ll notify you when this product is available!');
            
            // Track analytics
            this.trackEvent('notify_signup', {
                product_id: productId,
                email: email
            });
        } else if (email) {
            alert('Please enter a valid email address.');
        }
    }

    showFullscreenModal(imageUrl, productId) {
        // Create fullscreen modal overlay
        const modal = document.createElement('div');
        modal.className = 'fullscreen-modal';
        modal.innerHTML = `
            <div class="fullscreen-overlay">
                <div class="fullscreen-content">
                    <button class="fullscreen-close" aria-label="Close fullscreen">
                        <i class="fas fa-times"></i>
                    </button>
                    <img src="${imageUrl}" alt="Product Image" class="fullscreen-image">
                </div>
            </div>
        `;
        
        // Add modal styles
        modal.style.cssText = `
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, 0.9);
            z-index: 9999;
            display: flex;
            align-items: center;
            justify-content: center;
            opacity: 0;
            transition: opacity 0.3s ease;
        `;
        
        // Style the content
        const overlay = modal.querySelector('.fullscreen-overlay');
        overlay.style.cssText = `
            position: relative;
            max-width: 90vw;
            max-height: 90vh;
            display: flex;
            align-items: center;
            justify-content: center;
        `;
        
        const closeBtn = modal.querySelector('.fullscreen-close');
        closeBtn.style.cssText = `
            position: absolute;
            top: 20px;
            right: 20px;
            background: rgba(255, 255, 255, 0.9);
            border: none;
            border-radius: 50%;
            width: 40px;
            height: 40px;
            display: flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
            z-index: 10;
            transition: all 0.3s ease;
        `;
        
        const image = modal.querySelector('.fullscreen-image');
        image.style.cssText = `
            max-width: 100%;
            max-height: 100%;
            object-fit: contain;
            border-radius: 8px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.5);
        `;
        
        // Add to DOM
        document.body.appendChild(modal);
        document.body.style.overflow = 'hidden';
        
        // Animate in
        setTimeout(() => {
            modal.style.opacity = '1';
        }, 10);
        
        // Close modal function
        const closeModal = () => {
            modal.style.opacity = '0';
            setTimeout(() => {
                document.body.removeChild(modal);
                document.body.style.overflow = '';
            }, 300);
        };
        
        // Event listeners
        closeBtn.addEventListener('click', closeModal);
        modal.addEventListener('click', (e) => {
            if (e.target === modal) {
                closeModal();
            }
        });
        
        // ESC key to close
        const handleEsc = (e) => {
            if (e.key === 'Escape') {
                closeModal();
                document.removeEventListener('keydown', handleEsc);
            }
        };
        document.addEventListener('keydown', handleEsc);
    }

    openQuickView(productUrl) {
        // In a real application, this would open a modal with product details
        // For now, just navigate to the product page
        window.location.href = productUrl;
    }

    updateCartCount() {
        // Update cart counter in header
        const cartCounter = document.querySelector('.cart-counter');
        if (cartCounter) {
            const currentCount = parseInt(cartCounter.textContent) || 0;
            cartCounter.textContent = currentCount + 1;
            
            // Add bounce animation
            cartCounter.style.transform = 'scale(1.2)';
            setTimeout(() => {
                cartCounter.style.transform = 'scale(1)';
            }, 200);
        }
    }

    isValidEmail(email) {
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return emailRegex.test(email);
    }

    trackEvent(eventName, data) {
        // Analytics tracking - replace with your analytics service
        if (typeof gtag !== 'undefined') {
            gtag('event', eventName, data);
        } else if (typeof fbq !== 'undefined') {
            fbq('track', 'CustomEvent', {
                eventName: eventName,
                ...data
            });
        }
        
        // Console log for development
        console.log('Analytics Event:', eventName, data);
    }

    handleLoadingStates() {
        // Handle image loading
        const productImages = document.querySelectorAll('.product-image');
        productImages.forEach(img => {
            if (!img.complete) {
                const card = img.closest('.product-card');
                card.classList.add('loading');
                
                img.addEventListener('load', () => {
                    card.classList.remove('loading');
                });
                
                img.addEventListener('error', () => {
                    card.classList.remove('loading');
                    // Replace with placeholder image
                    img.src = 'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMzIwIiBoZWlnaHQ9IjI0MCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMTAwJSIgaGVpZ2h0PSIxMDAlIiBmaWxsPSIjZGRkIi8+PHRleHQgeD0iNTAlIiB5PSI1MCUiIGZvbnQtc2l6ZT0iMTgiIGZpbGw9IiM5OTkiIGR5PSIuM2VtIiB0ZXh0LWFuY2hvcj0ibWlkZGxlIj5JbWFnZSBub3QgYXZhaWxhYmxlPC90ZXh0Pjwvc3ZnPg==';
                });
            }
        });
    }

    setupQuickView() {
        // Add hover effects and accessibility
        const productCards = document.querySelectorAll('.product-card');
        productCards.forEach(card => {
            // Make cards focusable for keyboard navigation
            card.setAttribute('tabindex', '0');
            card.setAttribute('role', 'button');
            card.setAttribute('aria-label', 'View product details');
        });
    }

    setupAddToCart() {
        // Initialize add to cart functionality
        console.log('Add to cart functionality initialized');
    }    setupNotifyMe() {
        // Initialize notify me functionality
        console.log('Notify me functionality initialized');
    }

    saveFavoriteState(productId, isFavorited) {
        let favorites = JSON.parse(localStorage.getItem('favorites') || '[]');
        
        if (isFavorited) {
            // Add to favorites
            if (!favorites.includes(productId)) {
                favorites.push(productId);
            }
        } else {
            // Remove from favorites
            favorites = favorites.filter(id => id !== productId);
        }
        
        localStorage.setItem('favorites', JSON.stringify(favorites));
    }

    loadFavoriteStates() {
        const favorites = JSON.parse(localStorage.getItem('favorites') || '[]');
        
        favorites.forEach(productId => {
            const favoriteBtn = document.querySelector(`[data-product-id="${productId}"].btn-favorite`);
            if (favoriteBtn) {
                favoriteBtn.classList.add('favorited');
                const icon = favoriteBtn.querySelector('i');
                if (icon) {
                    icon.classList.remove('far');
                    icon.classList.add('fas');
                }
            }
        });
    }    setupFavorites() {
        // Load saved favorite states on page load
        this.loadFavoriteStates();
        console.log('Favorites functionality initialized');
    }

    // ============================================
    // CATEGORY FILTERING FUNCTIONALITY
    // ============================================

    setupCategoryFilters() {
        // Initialize category filtering
        this.currentCategory = 'All';
        console.log('Category filters initialized');
    }    handleCategoryFilter(button) {
        const category = button.getAttribute('data-category');
        
        // Don't filter if already selected
        if (this.currentCategory === category) return;
        
        // Add loading state to clicked button
        button.classList.add('loading');
        
        // Update active button after a short delay for better UX
        setTimeout(() => {
            document.querySelectorAll('.category-btn').forEach(btn => {
                btn.classList.remove('active', 'loading');
            });
            button.classList.add('active');
            button.classList.remove('loading');
        }, 150);
        
        // Update current category
        this.currentCategory = category;
        
        // Apply filter with smooth animation
        this.filterProductsByCategory(category);
        
        // Track analytics
        this.trackEvent('category_filter', {
            category: category,
            source: 'hot_deals_section',
            transition_duration: '1200ms'
        });
    }filterProductsByCategory(category) {
        const productCards = document.querySelectorAll('.product-card');
        const grid = document.querySelector('.products-grid');
        
        // Add filtering class to prevent interactions during animation
        grid.classList.add('filtering');
        
        // Show loading indicator
        this.showFilteringState(true);
        
        // Phase 1: Fade out products that don't match (300ms)
        productCards.forEach((card, index) => {
            const productCategory = card.getAttribute('data-category');
            const shouldShow = category === 'All' || productCategory === category;
            
            if (!shouldShow) {
                // Stagger the fade out animation
                setTimeout(() => {
                    card.classList.add('fade-out');
                }, index * 50);
            }
        });
        
        // Phase 2: After fade out, hide and show matching products (600ms delay)
        setTimeout(() => {
            let visibleIndex = 0;
            
            productCards.forEach(card => {
                const productCategory = card.getAttribute('data-category');
                const shouldShow = category === 'All' || productCategory === category;
                
                if (shouldShow) {
                    card.classList.remove('hidden', 'fade-out');
                    // Reset animation delay for staggered entrance
                    card.style.animationDelay = `${visibleIndex * 0.1}s`;
                    card.classList.add('fade-in');
                    visibleIndex++;
                } else {
                    card.classList.add('hidden');
                    card.classList.remove('fade-out');
                }
            });
            
            // Phase 3: Clean up after all animations complete (1200ms total)
            setTimeout(() => {
                grid.classList.remove('filtering');
                this.showFilteringState(false);
                
                // Clean up animation classes and reset delays
                productCards.forEach(card => {
                    card.classList.remove('fade-in');
                    card.style.animationDelay = '';
                });
                
                // Trigger AOS refresh if available
                if (typeof AOS !== 'undefined') {
                    AOS.refresh();
                }
            }, 800);
            
        }, 300);
        
        // Update product count display
        setTimeout(() => {
            this.updateProductCount(category);
        }, 600);
    }

    showFilteringState(show) {
        const grid = document.querySelector('.products-grid');
        
        if (show) {
            // Add subtle loading indicator
            if (!document.querySelector('.filter-loading')) {
                const loader = document.createElement('div');
                loader.className = 'filter-loading';
                loader.innerHTML = `
                    <div class="loading-spinner"></div>
                    <span>Filtering products...</span>
                `;
                loader.style.cssText = `
                    position: absolute;
                    top: 50%;
                    left: 50%;
                    transform: translate(-50%, -50%);
                    z-index: 10;
                    background: rgba(255, 255, 255, 0.95);
                    padding: 20px;
                    border-radius: 8px;
                    box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
                    display: flex;
                    align-items: center;
                    gap: 12px;
                    font-size: 0.9rem;
                    color: #666;
                    opacity: 0;
                    transition: opacity 0.3s ease;
                `;
                
                const spinner = loader.querySelector('.loading-spinner');
                spinner.style.cssText = `
                    width: 20px;
                    height: 20px;
                    border: 2px solid #f3f3f3;
                    border-top: 2px solid #1a1a1a;
                    border-radius: 50%;
                    animation: spin 1s linear infinite;
                `;
                
                // Add spinner animation
                const style = document.createElement('style');
                style.textContent = `
                    @keyframes spin {
                        0% { transform: rotate(0deg); }
                        100% { transform: rotate(360deg); }
                    }
                `;
                document.head.appendChild(style);
                
                grid.style.position = 'relative';
                grid.appendChild(loader);
                
                // Fade in loader
                setTimeout(() => {
                    loader.style.opacity = '1';
                }, 10);
            }
        } else {
            const loader = document.querySelector('.filter-loading');
            if (loader) {
                loader.style.opacity = '0';
                setTimeout(() => {
                    if (loader.parentNode) {
                        loader.parentNode.removeChild(loader);
                    }
                }, 300);
            }
        }
    }    updateProductCount(category) {
        const productCards = document.querySelectorAll('.product-card');
        let visibleCount = 0;
        let totalCount = productCards.length;
        
        productCards.forEach(card => {
            const productCategory = card.getAttribute('data-category');
            if (category === 'All' || productCategory === category) {
                visibleCount++;
            }
        });
        
        // Update section title with count and smooth animation
        const sectionTitle = document.querySelector('.section-title');
        if (sectionTitle) {
            const baseTitle = 'Avantajlı Ürünler';
            let newTitle;
            
            if (category === 'All') {
                newTitle = `${baseTitle} (${totalCount} products)`;
            } else {
                newTitle = `${baseTitle} - ${category} (${visibleCount} product${visibleCount !== 1 ? 's' : ''})`;
            }
            
            // Animate title change
            sectionTitle.style.transition = 'opacity 0.3s ease';
            sectionTitle.style.opacity = '0.7';
            
            setTimeout(() => {
                sectionTitle.textContent = newTitle;
                sectionTitle.style.opacity = '1';
            }, 150);
        }
        
        // Update category button with count if desired
        this.updateCategoryButtonCounts();
        
        // Track filter results
        this.trackEvent('category_filter_complete', {
            category: category,
            visible_products: visibleCount,
            total_products: totalCount,
            filter_efficiency: ((visibleCount / totalCount) * 100).toFixed(1) + '%'
        });
    }

    updateCategoryButtonCounts() {
        const categoryButtons = document.querySelectorAll('.category-btn');
        const productCards = document.querySelectorAll('.product-card');
        
        categoryButtons.forEach(button => {
            const category = button.getAttribute('data-category');
            let count = 0;
            
            if (category === 'All') {
                count = productCards.length;
            } else {
                productCards.forEach(card => {
                    if (card.getAttribute('data-category') === category) {
                        count++;
                    }
                });
            }
            
            // Add count to button text if not already present
            const buttonText = button.textContent.split(' (')[0]; // Remove existing count
            const originalText = button.getAttribute('data-original-text') || buttonText;
            button.setAttribute('data-original-text', originalText);
            
            // Only show count for non-active buttons to keep design clean
            if (!button.classList.contains('active')) {
                button.textContent = `${originalText} (${count})`;
            } else {
                button.textContent = originalText;
            }
        });
    }
}

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', () => {
    new ProductCardManager();
});

// Export for use in other modules
if (typeof module !== 'undefined' && module.exports) {
    module.exports = ProductCardManager;
}
