// Product Detail Page JavaScript Functions

// Image Gallery Functions
function changeMainImage(imageSrc) {
    const mainImage = document.getElementById('mainProductImage');
    const modalImage = document.getElementById('modalImage');

    if (mainImage) {
        mainImage.src = imageSrc;
        // Add fade effect
        mainImage.style.opacity = '0.5';
        setTimeout(() => {
            mainImage.style.opacity = '1';
        }, 150);
    }

    if (modalImage) {
        modalImage.src = imageSrc;
    }
}

// Quantity Functions
function increaseQuantity() {
    const quantityInput = document.getElementById('quantity');
    const currentValue = parseInt(quantityInput.value);
    const maxValue = parseInt(quantityInput.max);

    if (currentValue < maxValue) {
        quantityInput.value = currentValue + 1;
        updateQuantityDisplay();
    }
}

function decreaseQuantity() {
    const quantityInput = document.getElementById('quantity');
    const currentValue = parseInt(quantityInput.value);

    if (currentValue > 1) {
        quantityInput.value = currentValue - 1;
        updateQuantityDisplay();
    }
}

function updateQuantityDisplay() {
    const quantity = document.getElementById('quantity').value;
    // Update any quantity displays if needed
}

// Cart Functions
function addToCart(productId = null) {
    // Get product ID from current page if not provided
    if (!productId) {
        const currentUrl = window.location.pathname;
        const matches = currentUrl.match(/\/product\/(\d+)/);
        productId = matches ? matches[1] : null;
    }

    const quantity = document.getElementById('quantity')?.value || 1;
    const selectedSize = document.querySelector('input[name="size"]:checked')?.value;
    const selectedColor = document.querySelector('input[name="color"]:checked')?.value;

    // Validate required selections
    if (!validateProductSelections()) {
        return false;
    }

    const cartData = {
        productId: productId,
        quantity: parseInt(quantity),
        size: selectedSize,
        color: selectedColor
    };

    // AJAX call to add to cart
    fetch('/api/cart/add', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': getAntiForgeryToken()
        },
        body: JSON.stringify(cartData)
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                showSuccessMessage('Product added to cart successfully!');
                updateCartCount(data.cartCount);

                // Optional: Show mini cart
                showMiniCart();
            } else {
                showErrorMessage(data.message || 'Failed to add product to cart');
            }
        })
        .catch(error => {
            console.error('Error adding to cart:', error);
            showErrorMessage('An error occurred while adding to cart');
        });

    return false;
}

function validateProductSelections() {
    const sizeOptions = document.querySelectorAll('input[name="size"]');
    const colorOptions = document.querySelectorAll('input[name="color"]');

    // Check if size selection is required
    if (sizeOptions.length > 0) {
        const selectedSize = document.querySelector('input[name="size"]:checked');
        if (!selectedSize) {
            showErrorMessage('Please select a size');
            return false;
        }
    }

    // Check if color selection is required
    if (colorOptions.length > 0) {
        const selectedColor = document.querySelector('input[name="color"]:checked');
        if (!selectedColor) {
            showErrorMessage('Please select a color');
            return false;
        }
    }

    return true;
}

// Wishlist Functions
function addToWishlist(productId) {
    if (!productId) {
        showErrorMessage('Product ID is required');
        return;
    }

    fetch('/api/wishlist/add', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': getAntiForgeryToken()
        },
        body: JSON.stringify({ productId: productId })
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                showSuccessMessage('Product added to wishlist!');
                updateWishlistIcon(productId, true);
            } else {
                showErrorMessage(data.message || 'Failed to add to wishlist');
            }
        })
        .catch(error => {
            console.error('Error adding to wishlist:', error);
            showErrorMessage('An error occurred while adding to wishlist');
        });
}

function removeFromWishlist(productId) {
    fetch('/api/wishlist/remove', {
        method: 'DELETE',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': getAntiForgeryToken()
        },
        body: JSON.stringify({ productId: productId })
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                showSuccessMessage('Product removed from wishlist!');
                updateWishlistIcon(productId, false);
            } else {
                showErrorMessage(data.message || 'Failed to remove from wishlist');
            }
        })
        .catch(error => {
            console.error('Error removing from wishlist:', error);
        });
}

// Compare Functions
function addToCompare(productId) {
    if (!productId) {
        showErrorMessage('Product ID is required');
        return;
    }

    fetch('/api/compare/add', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': getAntiForgeryToken()
        },
        body: JSON.stringify({ productId: productId })
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                showSuccessMessage('Product added to compare!');
                updateCompareCount(data.compareCount);
            } else {
                showErrorMessage(data.message || 'Failed to add to compare');
            }
        })
        .catch(error => {
            console.error('Error adding to compare:', error);
            showErrorMessage('An error occurred while adding to compare');
        });
}

// Social Share Functions
function shareOnFacebook() {
    const url = encodeURIComponent(window.location.href);
    const title = encodeURIComponent(document.title);
    window.open(`https://www.facebook.com/sharer/sharer.php?u=${url}&quote=${title}`, '_blank', 'width=600,height=400');
}

function shareOnTwitter() {
    const url = encodeURIComponent(window.location.href);
    const text = encodeURIComponent(document.title);
    window.open(`https://twitter.com/intent/tweet?url=${url}&text=${text}`, '_blank', 'width=600,height=400');
}

function shareOnPinterest() {
    const url = encodeURIComponent(window.location.href);
    const media = encodeURIComponent(document.getElementById('mainProductImage')?.src || '');
    const description = encodeURIComponent(document.title);
    window.open(`https://pinterest.com/pin/create/button/?url=${url}&media=${media}&description=${description}`, '_blank', 'width=600,height=400');
}

function shareOnWhatsApp() {
    const url = encodeURIComponent(window.location.href);
    const text = encodeURIComponent(document.title);
    window.open(`https://wa.me/?text=${text} ${url}`, '_blank');
}

// Review Functions
function submitReview() {
    const name = document.getElementById('reviewerName').value.trim();
    const rating = document.getElementById('reviewRating').value;
    const comment = document.getElementById('reviewComment').value.trim();

    if (!name || !rating || !comment) {
        showErrorMessage('Please fill in all fields');
        return;
    }

    const currentUrl = window.location.pathname;
    const matches = currentUrl.match(/\/product\/(\d+)/);
    const productId = matches ? matches[1] : null;

    if (!productId) {
        showErrorMessage('Product ID not found');
        return;
    }

    const reviewData = {
        productId: parseInt(productId),
        name: name,
        rating: parseInt(rating),
        comment: comment
    };

    fetch('/api/reviews/add', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': getAntiForgeryToken()
        },
        body: JSON.stringify(reviewData)
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                showSuccessMessage('Review submitted successfully!');
                document.getElementById('reviewForm').reset();

                // Close modal
                const modal = bootstrap.Modal.getInstance(document.getElementById('reviewModal'));
                if (modal) {
                    modal.hide();
                }

                // Refresh reviews
                loadReviews(productId);
            } else {
                showErrorMessage(data.message || 'Failed to submit review');
            }
        })
        .catch(error => {
            console.error('Error submitting review:', error);
            showErrorMessage('An error occurred while submitting review');
        });
}

function loadReviews(productId) {
    fetch(`/api/reviews/${productId}`)
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                displayReviews(data.reviews);
            }
        })
        .catch(error => {
            console.error('Error loading reviews:', error);
        });
}

function displayReviews(reviews) {
    const container = document.getElementById('reviewsContainer');
    if (!container) return;

    if (reviews.length === 0) {
        container.innerHTML = '<p class="text-muted">No reviews yet. Be the first to write a review!</p>';
        return;
    }

    let html = '';
    reviews.forEach(review => {
        html += `
            <div class="review-item border-bottom py-3">
                <div class="d-flex justify-content-between align-items-start">
                    <div>
                        <strong>${escapeHtml(review.name)}</strong>
                        <div class="stars my-1">
                            ${generateStars(review.rating)}
                        </div>
                    </div>
                    <small class="text-muted">${formatDate(review.date)}</small>
                </div>
                <p class="mt-2 mb-0">${escapeHtml(review.comment)}</p>
            </div>
        `;
    });

    container.innerHTML = html;
}

function generateStars(rating) {
    let stars = '';
    for (let i = 1; i <= 5; i++) {
        if (i <= rating) {
            stars += '<i class="fas fa-star text-warning"></i>';
        } else {
            stars += '<i class="far fa-star text-warning"></i>';
        }
    }
    return stars;
}

// Utility Functions
function getAntiForgeryToken() {
    const token = document.querySelector('input[name="__RequestVerificationToken"]');
    return token ? token.value : '';
}

function showSuccessMessage(message) {
    showToast(message, 'success');
}

function showErrorMessage(message) {
    showToast(message, 'error');
}

function showToast(message, type = 'info') {
    // Create toast if it doesn't exist
    let toastContainer = document.getElementById('toastContainer');
    if (!toastContainer) {
        toastContainer = document.createElement('div');
        toastContainer.id = 'toastContainer';
        toastContainer.className = 'toast-container position-fixed top-0 end-0 p-3';
        toastContainer.style.zIndex = '9999';
        document.body.appendChild(toastContainer);
    }

    const toastId = 'toast_' + Date.now();
    const bgClass = type === 'success' ? 'bg-success' : type === 'error' ? 'bg-danger' : 'bg-info';

    const toastHtml = `
        <div id="${toastId}" class="toast align-items-center text-white ${bgClass} border-0" role="alert">
            <div class="d-flex">
                <div class="toast-body">
                    ${escapeHtml(message)}
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        </div>
    `;

    toastContainer.insertAdjacentHTML('beforeend', toastHtml);

    const toastElement = document.getElementById(toastId);
    const toast = new bootstrap.Toast(toastElement, { delay: 3000 });
    toast.show();

    // Remove toast element after it's hidden
    toastElement.addEventListener('hidden.bs.toast', () => {
        toastElement.remove();
    });
}

function updateCartCount(count) {
    const cartCountElements = document.querySelectorAll('.cart-count');
    cartCountElements.forEach(element => {
        element.textContent = count;
    });
}

function updateWishlistIcon(productId, isInWishlist) {
    const wishlistButtons = document.querySelectorAll(`[onclick*="addToWishlist(${productId})"]`);
    wishlistButtons.forEach(button => {
        const icon = button.querySelector('i');
        if (icon) {
            if (isInWishlist) {
                icon.className = 'fas fa-heart text-danger';
                button.setAttribute('onclick', `removeFromWishlist(${productId})`);
            } else {
                icon.className = 'far fa-heart';
                button.setAttribute('onclick', `addToWishlist(${productId})`);
            }
        }
    });
}

function updateCompareCount(count) {
    const compareCountElements = document.querySelectorAll('.compare-count');
    compareCountElements.forEach(element => {
        element.textContent = count;
    });
}

function showMiniCart() {
    // Implementation for showing mini cart
    // This would typically load cart contents via AJAX
}

function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString();
}

function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

// Initialize page functions
document.addEventListener('DOMContentLoaded', function () {
    // Initialize quantity input handlers
    const quantityInput = document.getElementById('quantity');
    if (quantityInput) {
        quantityInput.addEventListener('change', function () {
            const value = parseInt(this.value);
            const min = parseInt(this.min) || 1;
            const max = parseInt(this.max) || 999;

            if (value < min) this.value = min;
            if (value > max) this.value = max;
        });
    }

    // Initialize thumbnail image hover effects
    const thumbnailImages = document.querySelectorAll('.thumbnail-img');
    thumbnailImages.forEach(img => {
        img.addEventListener('mouseenter', function () {
            this.style.transform = 'scale(1.05)';
            this.style.transition = 'transform 0.2s ease';
        });

        img.addEventListener('mouseleave', function () {
            this.style.transform = 'scale(1)';
        });
    });

    // Load reviews on page load
    const currentUrl = window.location.pathname;
    const matches = currentUrl.match(/\/product\/(\d+)/);
    if (matches) {
        const productId = matches[1];
        loadReviews(productId);
    }

    // Initialize Bootstrap tooltips
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
});
