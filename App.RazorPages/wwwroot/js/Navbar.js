/*
    Navbar kısmının bütün içeriği buradadır.
    - En üstteki sipariş takibi kısmı
    - Onun bir altındaki metin de buradan yönetilebilir!(500 TL Üzeri...)
*/


// =============================
// MINI CART MODULE (CLEAN)
// =============================

let miniPanel = null;
let miniOverlay = null;
let miniClose = null;
let miniCartContent = null;
let miniCartFooter = null;




// SKELETON
function generateSkeleton() {
    return `
        <div class="mini-cart-item skeleton">
            <div class="img-skeleton"></div>
            <div class="info">
                <div class="line-skeleton w50"></div>
                <div class="line-skeleton w30"></div>
                <div class="line-skeleton w20"></div>
                <div class="line-skeleton w40"></div>
            </div>
        </div>
        <hr />
    `.repeat(3);
}


// PANEL AÇ
window.openMiniCart = function (e) {

    if (window.location.pathname.toLowerCase().startsWith("/sepet"))
        return;

    if (!miniPanel || !miniOverlay || !miniCartContent) {
        setTimeout(() => window.openMiniCart(e), 50);
        return;
    }

    if (window.innerWidth < 992) {
        e.preventDefault();
        e.stopPropagation();

        miniPanel.classList.add("active");
        miniOverlay.classList.add("active");
        document.body.classList.add("mini-cart-open");

        miniCartContent.innerHTML = generateSkeleton();
        loadCartSummary();
    }
};


// ITEMS RENDER
function renderMiniCart(data) {

    if (!data.items || data.items.length === 0) {
        miniCartContent.innerHTML = `
                        <div class="mini-cart-empty">
                        <img class="empty-cart-img"
                             src="https://imgvisilabsnet.azureedge.net/banner/uploaded_images/308_1306_20250625090941200.jpg"
                             alt="Boş Sepet">

                        <div class="empty-cart-title">Sepetin Boş</div>

                        <div class="empty-cart-text">
                            Sana uygun fırsatları kaçırma<br>
                            Yeni ürünleri ve indirimleri keşfet!
                        </div>

                        <a href="/" class="empty-cart-btn">Alışverişe Başla</a>
                    </div>

                `;

        miniCartFooter.style.display = "none";

        return;
    }

    miniCartFooter.style.display = "block";

    miniCartContent.innerHTML = data.items.map(i => `
        <div class="cart-row"
             data-cart-id="${i.cartId}"
             data-item-id="${i.cartItemId}"
             data-slug="${i.slug}">

            <img class="cart-img" src="${i.firstPhotoUrl}" alt="${i.name}">

            <div class="cart-info">

                <div class="cart-name">${i.name}</div>

                ${i.attributeOptionValue
            ? `<div class="cart-variant">${i.attributeOptionValue}</div>`
            : ""}

                <div class="cart-price">${i.unitPrice.toFixed(2)} TL</div>

                <div class="cart-qty-wrapper">

                    <button class="qty-btn minus" data-action="minus">−</button>
                    <span class="qty-number">${i.quantity}</span>
                    <button class="qty-btn plus" data-action="plus">+</button>

                    <button class="remove-btn" data-action="remove">✕</button>
                </div>
            </div>

        </div>
        <hr/>
    `).join("");
}


// FOOTER
function renderMiniCartFooter(data) {

    let html = `
                    <div class="flex justify-between mb-2 text-sm text-gray-700">
                        <span>Ara Toplam :</span>
                        <span>${data.subtotal.toFixed(2)} TL</span>
                    </div>
                `;





    if (data.discount > 0) {
        html += `
                        <div class="flex justify-between mb-2 text-sm" style="color:#d10042; font-weight:600;">
                            <span>İndirim</span>
                            <span>-${data.discount.toFixed(2)} TL</span>
                        </div>`;
    }

    if (data.cargo === 0 && data.items.length > 0) {
        html += `
                        <div class="mt-2">
                            <span class="inline-block text-white px-3 py-1 rounded-full text-xs font-semibold"
                                  style="background: linear-gradient(135deg, #16a34a, #22c55e);">
                                ✓ Kargo Ücretsiz
                            </span>
                        </div>`;
    }

    if (data.cargo > 0) {
        const kalan = 500 - data.subtotal;
        const progress = Math.min((data.subtotal / 500) * 100, 100);

        html += `
                        <div class="flex justify-between mb-2 text-sm text-gray-700">
                            <span>Kargo Ücreti :</span>
                            <span>${data.cargo.toFixed(2)} TL</span>
                        </div>

                        <div class="mt-3 bg-white rounded-xl border border-gray-200 p-3 shadow-sm">
                            <div class="flex items-center gap-2 mb-2">
                                <div class="w-2 h-2 bg-green-600 rounded-full animate-pulse"></div>
                                <span class="text-xs font-semibold text-gray-800 tracking-wide">
                                    Kargo Bedava Fırsatı
                                </span>
                            </div>

                            <div class="text-xs text-gray-600 mb-2">
                                <b>${kalan.toFixed(2)} TL</b> daha alışveriş yap,
                                <span class="font-semibold text-green-600">kargon ücretsiz olsun!</span>
                            </div>

                            <div class="w-full bg-gray-100 rounded-full h-3 relative overflow-hidden">
                                <div class="h-3 rounded-full"
                                     style="width:${progress}%; background: linear-gradient(90deg, #16a34a, #22c55e, #4ade80)">
                                </div>
                            </div>
                        </div>`;
    }

    if (data.isFirstOrder) {
        html += `
                        <span class="discount-badge">
                            %10 ilk sipariş indirimi uygulandı
                        </span>

                    `;
    }


    html += `
                    <div class="flex justify-between mt-4 mb-4" style="font-size:17px; font-weight:700;">
                        <span>Toplam</span>
                        <span>${data.total.toFixed(2)} TL</span>
                    </div>

                    <a href="/sepet" class="go-cart-btn">
                        SEPETİ GÖRÜNTÜLE
                    </a>
                `;

    miniCartFooter.innerHTML = html;
}


// API
async function loadCartSummary() {
    try {
        const res = await fetch(`/api/cart/summary`);
        if (!res.ok) throw new Error("API Error");

        const json = await res.json();

        renderMiniCart(json);
        renderMiniCartFooter(json);

    } catch (err) {
        miniCartContent.innerHTML = `Sepet yüklenirken hata oluştu.`;
    }
}


// UPDATE
async function updateQuantity(cartId, itemId, quantity) {

    const dto = {
        cartId: Number(cartId),
        cartItemId: Number(itemId),
        quantity: Number(quantity)
    };

    await fetch("/api/cart/update", {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dto)
    });
}


// REMOVE
async function removeItem(cartId, itemId) {
    await fetch(`/api/cart/remove/${cartId}/${itemId}`, { method: "DELETE" });
}


// INIT
document.addEventListener("DOMContentLoaded", () => {

    miniPanel = document.getElementById("miniCartPanel");
    miniOverlay = document.getElementById("miniCartOverlay");
    miniClose = document.getElementById("miniCartCloseBtn");
    miniCartContent = document.getElementById("miniCartContent");
    miniCartFooter = document.getElementById("miniCartFooter");

    //OPEN
    const cartIcon = document.querySelector(".cart-icon");
    cartIcon?.addEventListener("click", function (e) {
        openMiniCart(e);
    });


    // CLOSE
    function closeMiniCart() {
        miniPanel.classList.remove("active");
        miniOverlay.classList.remove("active");
        document.body.classList.remove("mini-cart-open");
    }

    miniOverlay?.addEventListener("click", closeMiniCart);
    miniClose?.addEventListener("click", closeMiniCart);


    // ITEM CLICK
    document.addEventListener("click", function (e) {

        const row = e.target.closest(".cart-row");
        if (!row) return;

        if (e.target.closest(".qty-btn") || e.target.closest(".remove-btn")) return;

        const slug = row.getAttribute("data-slug");
        if (slug) window.location.href = "/" + slug;
    });


    // ACTION BUTTONS
    miniCartContent.addEventListener("click", async (e) => {

        const btn = e.target.closest("button");
        if (!btn) return;

        const row = btn.closest(".cart-row");
        const cartId = row.dataset.cartId;
        const itemId = row.dataset.itemId;

        const qtySpan = row.querySelector(".qty-number");
        let qty = parseInt(qtySpan.textContent);

        if (btn.dataset.action === "plus") await updateQuantity(cartId, itemId, qty + 1);
        if (btn.dataset.action === "minus" && qty > 1) await updateQuantity(cartId, itemId, qty - 1);
        if (btn.dataset.action === "remove") await removeItem(cartId, itemId);

        await loadCartSummary();
    });

});











const sliderWrapper = document.querySelector('.slider-wrapper');
const slides = document.querySelectorAll('.slide');
const prevBtn = document.querySelector('.prev-btn');
const nextBtn = document.querySelector('.next-btn');
const dotsContainer = document.querySelector('.dots-container');
// const progressBar = document.querySelector('.progress-bar'); // Removed

let currentSlide = 0;
const totalSlides = slides.length;
let autoPlayInterval;
// let progressInterval; // Removed
const slideDuration = 6000; // 6 saniye
// let progressStartTime; // Removed
// let remainingTime = slideDuration; // Removed




// Mobile Menu Logic
const mobileMenuBtn = document.querySelector('.mobile-menu-btn');
const headerBottom = document.querySelector('.header-bottom');
const overlay = document.querySelector('.mobile-menu-overlay');

if (mobileMenuBtn) {
    mobileMenuBtn.addEventListener('click', () => {
        headerBottom.classList.toggle('active');
        overlay.classList.toggle('active');
    });
}

const closeMenuBtn = document.querySelector('.close-menu-btn');
if (closeMenuBtn) {
    closeMenuBtn.addEventListener('click', () => {
        headerBottom.classList.remove('active');
        overlay.classList.remove('active');
    });
}

if (overlay) {
    overlay.addEventListener('click', () => {
        headerBottom.classList.remove('active');
        overlay.classList.remove('active');
    });
}


// Lazy Loading Implementation
function initLazyLoading() {
    const lazyImages = document.querySelectorAll('.lazy-image');

    if ('IntersectionObserver' in window) {
        const imageObserver = new IntersectionObserver((entries, observer) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    const img = entry.target;
                    const src = img.getAttribute('data-src');

                    if (src) {
                        img.src = src;
                        img.onload = () => {
                            img.classList.add('loaded');
                            // Remove skeleton on parent
                            if (img.parentElement.classList.contains('skeleton')) {
                                img.parentElement.classList.remove('skeleton');
                            }
                        };
                        img.removeAttribute('data-src');
                    }
                    observer.unobserve(img);
                }
            });
        }, {
            rootMargin: '200px',
            threshold: 0.1
        });

        lazyImages.forEach((image) => {
            imageObserver.observe(image);
        });
    }
}

// Page Visibility API
document.addEventListener('visibilitychange', () => {
    if (document.hidden) {
        stopAutoPlay();
    } else {
        startAutoPlay();
    }
});

// Başlat fonksiyonu
function init()
{
    initLazyLoading();
}

init();





(function () {
    const header = document.querySelector('.main-header');
    let lastScrollY = window.scrollY;

    const hideAfter = 80;

    window.addEventListener('scroll', () => {
        const currentScrollY = window.scrollY;

        if (currentScrollY <= hideAfter) {
            header.classList.remove('navbar-hidden');
        }
        else if (currentScrollY > lastScrollY) {
            header.classList.add('navbar-hidden');
        }
        else if (currentScrollY < lastScrollY) {
            header.classList.remove('navbar-hidden');
        }

        lastScrollY = currentScrollY;
    });
})();








// =============================
// SEARCH WRITER EFFECT (CURSOR)
// =============================
(function () {

    const input = document.getElementById("searchInput");
    if (!input) return;

    const texts = [
        "Masa Örtüsü...",
        "Oda Kokusu...",
        "Çerezlik..."
    ];

    let textIndex = 0;
    let charIndex = 0;
    let isDeleting = false;
    let isActive = true;
    let cursorVisible = true;

    const typeSpeed = 70;
    const deleteSpeed = 40;
    const pauseTime = 1200;

    // cursor blink
    setInterval(() => {
        cursorVisible = !cursorVisible;
    }, 500);

    function render(text) {
        if (!isActive) return;
        const cursor = cursorVisible ? "|" : " ";
        input.setAttribute("placeholder", text + cursor);
    }

    function loop() {

        if (!isActive) return;

        // Kullanıcı yazıyorsa pause
        if (input.value.length > 0) {
            setTimeout(loop, 800);
            return;
        }

        const current = texts[textIndex];

        if (!isDeleting) {
            charIndex++;
            render(current.substring(0, charIndex));

            if (charIndex === current.length) {
                isDeleting = true;
                setTimeout(loop, pauseTime);
                return;
            }
        } else {
            charIndex--;
            render(current.substring(0, charIndex));

            if (charIndex === 0) {
                isDeleting = false;
                textIndex = (textIndex + 1) % texts.length;
            }
        }

        setTimeout(loop, isDeleting ? deleteSpeed : typeSpeed);
    }

    // focus → tamamen kapat
    input.addEventListener("focus", () => {
        isActive = false;
        input.setAttribute("placeholder", "");
    });

    // blur → tekrar başlat
    input.addEventListener("blur", () => {
        if (input.value.length > 0) return;

        isActive = true;
        loop();
    });

    loop();

})();






document.getElementById("searchForm").addEventListener("submit", function (e) {
    const input = document.getElementById("searchInput");

    if (!input.value.trim()) {
        e.preventDefault();           // submit iptal
        input.focus();
    }
});




const input = document.getElementById("searchInput");
const clearBtn = document.getElementById("clearBtn");
const searchBtn = document.getElementById("searchBtn");

// yazdıkça
input.addEventListener("input", () => {
    const hasValue = input.value.trim().length > 0;

    clearBtn.style.display = hasValue ? "block" : "none";
    searchBtn.disabled = !hasValue;
});

// clear click
clearBtn.addEventListener("click", () => {
    input.value = "";
    clearBtn.style.display = "none";
    searchBtn.disabled = true;
    input.focus();
});