/* ===================================
   PRODUCT DETAIL — JS
   Skeleton · Hover Zoom · Mobile Slider
   Fixed Accordion · Purchase-Driven
   =================================== */

function initProductPage() {
    const isMobile = () => window.innerWidth <= 768;

    // ═══════════════════════════════
    // DYNAMIC CARGO TIME
    // ═══════════════════════════════
    var cargoEl = document.getElementById('cargoTimeText');
    if (cargoEl) {
        var hour = new Date().getHours();
        if (hour < 19) {
            cargoEl.innerHTML = '19:00\'a kadar sipariş verirsen <strong style="color:#2d6a4f">Bugün kargoda!</strong>';
        } else {
            cargoEl.innerHTML = '19:00\'dan sonra sipariş verirsen <strong style="color:#2d6a4f">Yarın kargoda!</strong>';
        }
    }

    // ═══════════════════════════════
    // SKELETON LOADING
    // ═══════════════════════════════
    const skeletonPage = document.getElementById('skeletonPage');
    const realContent = document.getElementById('realContent');

    function hideSkeleton() {
        if (!skeletonPage || !realContent) return;
        skeletonPage.style.opacity = '0';
        skeletonPage.style.transition = 'opacity .35s ease';
        realContent.style.display = 'block';
        realContent.style.opacity = '0';
        realContent.style.transition = 'opacity .35s ease';
        requestAnimationFrame(() => {
            realContent.style.opacity = '1';
        });
        setTimeout(() => {
            skeletonPage.remove();
        }, 400);
    }

    const firstImg = document.querySelector('.gallery-img');
    let loaded = false;

    function tryReveal() {
        if (loaded) return;
        loaded = true;
        hideSkeleton();
    }

    if (firstImg && !firstImg.complete) {
        firstImg.addEventListener('load', tryReveal);
        firstImg.addEventListener('error', tryReveal);
    }
    setTimeout(tryReveal, 1500);

    // ═══════════════════════════════
    // GALLERY
    // ═══════════════════════════════
    const images = document.querySelectorAll('.gallery-img');
    const thumbs = document.querySelectorAll('.thumb');
    const dots = document.querySelectorAll('#galleryDots .dot');
    const prevBtn = document.getElementById('galleryPrev');
    const nextBtn = document.getElementById('galleryNext');
    let currentIndex = 0;
    let autoSlideTimer;
    const viewport = document.getElementById('galleryViewport');
    let touchStartX = 0;

    function resetAutoSlide() {
        clearInterval(autoSlideTimer);
        autoSlideTimer = setInterval(() => showImage(currentIndex + 1), 5000);
    }

    function showImage(index) {
        if (images.length === 0) return;
        images.forEach(img => img.classList.remove('active'));
        thumbs.forEach(th => th.classList.remove('active'));
        dots.forEach(d => { d.classList.remove('active'); d.setAttribute('aria-selected', 'false'); });

        currentIndex = (index + images.length) % images.length;
        if (images[currentIndex]) images[currentIndex].classList.add('active');
        if (thumbs[currentIndex]) thumbs[currentIndex].classList.add('active');
        if (dots[currentIndex]) { dots[currentIndex].classList.add('active'); dots[currentIndex].setAttribute('aria-selected', 'true'); }
        if (images.length > 1) resetAutoSlide();
    }

    const imgCount = images.length;
    if (imgCount <= 1) {
        if (prevBtn) prevBtn.style.display = 'none';
        if (nextBtn) nextBtn.style.display = 'none';
        const dotsContainer = document.getElementById('galleryDots');
        if (dotsContainer) dotsContainer.style.display = 'none';
        const thumbsContainer = document.getElementById('galleryThumbs');
        if (thumbsContainer) thumbsContainer.style.display = 'none';
    } else {
        if (prevBtn) prevBtn.addEventListener('click', (e) => { e.stopPropagation(); showImage(currentIndex - 1); });
        if (nextBtn) nextBtn.addEventListener('click', (e) => { e.stopPropagation(); showImage(currentIndex + 1); });
        thumbs.forEach(th => th.addEventListener('click', () => showImage(+th.dataset.index)));
        dots.forEach(d => d.addEventListener('click', () => showImage(+d.dataset.index)));

        if (viewport) {
            viewport.addEventListener('touchstart', e => { touchStartX = e.changedTouches[0].screenX; }, { passive: true });
            viewport.addEventListener('touchend', e => {
                const diff = touchStartX - e.changedTouches[0].screenX;
                if (Math.abs(diff) > 50) {
                    diff > 0 ? showImage(currentIndex + 1) : showImage(currentIndex - 1);
                }
            }, { passive: true });
        }
        resetAutoSlide();
    }

    // ═══════════════════════════════
    // DESKTOP HOVER ZOOM
    // ═══════════════════════════════
    const zoomLens = document.getElementById('zoomLens');
    const zoomResult = document.getElementById('zoomResult');
    const galleryMain = document.getElementById('galleryMain');
    const zoomFactor = 2.5;
    var isZooming = false;

    if (zoomResult && galleryMain && viewport) {
        document.body.appendChild(zoomResult);
        function positionZoomResult() {
            var galleryRect = galleryMain.getBoundingClientRect();
            var scale = 1.1;
            var gap = 12;
            zoomResult.style.width = (galleryRect.width / scale) + 'px';
            zoomResult.style.height = (galleryRect.height / scale) + 'px';
            zoomResult.style.top = (galleryRect.top / scale) + 'px';
            zoomResult.style.left = ((galleryRect.right + gap) / scale) + 'px';
        }
        window.addEventListener('scroll', function () { if (isZooming) positionZoomResult(); }, { passive: true });
        function initHoverZoom(e) {
            if (isMobile()) return;
            const activeImg = viewport.querySelector('.gallery-img.active');
            if (!activeImg) return;
            const rect = viewport.getBoundingClientRect();
            const scale = 1.1;
            const x = (e.clientX - rect.left) / scale;
            const y = (e.clientY - rect.top) / scale;
            const lensW = zoomLens.offsetWidth;
            const lensH = zoomLens.offsetHeight;
            let lensX = x - lensW / 2;
            let lensY = y - lensH / 2;
            const maxW = (rect.width / scale) - lensW;
            const maxH = (rect.height / scale) - lensH;
            lensX = Math.max(0, Math.min(lensX, maxW));
            lensY = Math.max(0, Math.min(lensY, maxH));
            zoomLens.style.left = lensX + 'px';
            zoomLens.style.top = lensY + 'px';
            positionZoomResult();
            zoomResult.style.backgroundImage = "url('" + activeImg.src + "')";
            zoomResult.style.backgroundSize = ((rect.width / scale) * zoomFactor) + 'px ' + ((rect.height / scale) * zoomFactor) + 'px';
            const bgX = lensX * zoomFactor;
            const bgY = lensY * zoomFactor;
            zoomResult.style.backgroundPosition = '-' + bgX + 'px -' + bgY + 'px';
        }
        viewport.addEventListener('mouseenter', function () {
            if (isMobile()) return;
            isZooming = true;
            viewport.classList.add('zooming');
            zoomResult.classList.add('active');
        });
        viewport.addEventListener('mousemove', initHoverZoom);
        viewport.addEventListener('mouseleave', function () {
            isZooming = false;
            viewport.classList.remove('zooming');
            zoomResult.classList.remove('active');
        });
    }

    // ═══════════════════════════════
    // LIGHTBOX VE MOBIL SLIDER
    // ═══════════════════════════════
    const lightbox = document.getElementById('lightbox');
    const lbImg = document.getElementById('lbImg');
    const zoomBtn = document.getElementById('zoomBtn');
    function openLightbox() {
        if (!lightbox || !lbImg) return;
        lbImg.src = images[currentIndex].src;
        lightbox.classList.add('active');
        document.body.style.overflow = 'hidden';
        clearInterval(autoSlideTimer);
    }
    function closeLightbox() {
        if (!lightbox) return;
        lightbox.classList.remove('active');
        document.body.style.overflow = '';
        resetAutoSlide();
    }
    if (zoomBtn) zoomBtn.addEventListener('click', function (e) { e.stopPropagation(); openLightbox(); });
    const lbClose = document.getElementById('lbClose');
    if (lbClose) lbClose.addEventListener('click', closeLightbox);
    if (lightbox) { lightbox.addEventListener('click', function (e) { if (e.target === lightbox) closeLightbox(); }); }
    const lbPrev = document.getElementById('lbPrev');
    if (lbPrev) lbPrev.addEventListener('click', function () { showImage(currentIndex - 1); lbImg.src = images[currentIndex].src; });
    const lbNext = document.getElementById('lbNext');
    if (lbNext) lbNext.addEventListener('click', function () { showImage(currentIndex + 1); lbImg.src = images[currentIndex].src; });

    const mobileSlider = document.getElementById('mobileSlider');
    const msTrack = document.getElementById('msTrack');
    const msDots = document.getElementById('msDots');
    const msCounter = document.getElementById('msCounter');
    let msIndex = 0;
    let msTouchStartX = 0;
    let msTouchDelta = 0;
    let msIsDragging = false;
    function buildMobileSlider() {
        if (!msTrack || !msDots) return;
        msTrack.innerHTML = '';
        msDots.innerHTML = '';
        images.forEach(function (img, i) {
            var clone = document.createElement('img');
            clone.src = img.src;
            clone.alt = img.alt;
            clone.draggable = false;
            msTrack.appendChild(clone);
            var dot = document.createElement('span');
            dot.className = 'dot' + (i === 0 ? ' active' : '');
            msDots.appendChild(dot);
        });
    }
    if (mobileSlider) buildMobileSlider();
    function msGoTo(index) {
        if (!msTrack) return;
        msIndex = Math.max(0, Math.min(index, images.length - 1));
        msTrack.style.transform = 'translateX(-' + (msIndex * 100) + 'vw)';
        if (msCounter) msCounter.textContent = (msIndex + 1) + ' / ' + images.length;
        if (msDots) msDots.querySelectorAll('.dot').forEach(function (d, i) { d.classList.toggle('active', i === msIndex); });
    }
    function openMobileSlider() {
        if (!isMobile() || !mobileSlider) return;
        mobileSlider.classList.add('active');
        document.body.style.overflow = 'hidden';
        clearInterval(autoSlideTimer);
        msGoTo(currentIndex);
    }
    function closeMobileSlider() {
        if (!mobileSlider) return;
        mobileSlider.classList.remove('active');
        document.body.style.overflow = '';
        showImage(msIndex);
        resetAutoSlide();
    }
    if (viewport) { viewport.addEventListener('click', function () { if (!isMobile()) return; openMobileSlider(); }); }
    const msCloseBtn = document.getElementById('msClose');
    if (msCloseBtn) msCloseBtn.addEventListener('click', closeMobileSlider);
    var msViewport = document.getElementById('msViewport');
    if (msViewport) {
        msViewport.addEventListener('touchstart', function (e) {
            msTouchStartX = e.touches[0].clientX;
            msTouchDelta = 0;
            msIsDragging = true;
            msTrack.style.transition = 'none';
        }, { passive: true });
        msViewport.addEventListener('touchmove', function (e) {
            if (!msIsDragging) return;
            msTouchDelta = e.touches[0].clientX - msTouchStartX;
            var offset = -msIndex * window.innerWidth + msTouchDelta;
            msTrack.style.transform = 'translateX(' + offset + 'px)';
        }, { passive: true });
        msViewport.addEventListener('touchend', function () {
            if (!msIsDragging) return;
            msIsDragging = false;
            msTrack.style.transition = 'transform .3s cubic-bezier(.25,.46,.45,.94)';
            if (Math.abs(msTouchDelta) > 60) {
                if (msTouchDelta < 0) msGoTo(msIndex + 1);
                else msGoTo(msIndex - 1);
            } else { msGoTo(msIndex); }
        }, { passive: true });
    }

    // ═══════════════════════════════
    // ACCORDION
    // ═══════════════════════════════
    var allSections = document.querySelectorAll('.detail-section');
    allSections.forEach(function (section) {
        var toggle = section.querySelector('.section-toggle');
        var panel = section.querySelector('.section-panel');
        if (toggle && panel) {
            toggle.addEventListener('click', function () {
                var isOpen = section.classList.contains('open');
                allSections.forEach(function (s) {
                    var p = s.querySelector('.section-panel');
                    if (s.classList.contains('open')) {
                        p.style.height = p.scrollHeight + 'px';
                        requestAnimationFrame(function () { p.style.height = '0px'; });
                        s.classList.remove('open');
                        s.querySelector('.section-toggle').setAttribute('aria-expanded', 'false');
                    }
                });
                if (!isOpen) {
                    section.classList.add('open');
                    toggle.setAttribute('aria-expanded', 'true');
                    panel.style.height = '0px';
                    requestAnimationFrame(function () { panel.style.height = panel.scrollHeight + 'px'; });
                    var onEnd = function () {
                        if (section.classList.contains('open')) { panel.style.height = 'auto'; }
                        panel.removeEventListener('transitionend', onEnd);
                    };
                    panel.addEventListener('transitionend', onEnd);
                }
            });
        }
    });

    // ═══════════════════════════════
    // COLOR & SIZE MODAL
    // ═══════════════════════════════
    var colorDots = document.querySelectorAll('.color-dot');
    var selectedColorEl = document.getElementById('selectedColor');
    colorDots.forEach(function (d) {
        d.addEventListener('click', function () {
            colorDots.forEach(function (c) { c.classList.remove('active'); });
            d.classList.add('active');
            if (selectedColorEl) selectedColorEl.textContent = d.dataset.color;
        });
    });

    var sgModal = document.getElementById('sizeGuideModal');
    var sizeGuideBtn = document.getElementById('sizeGuideBtn');
    if (sizeGuideBtn && sgModal) {
        sizeGuideBtn.addEventListener('click', function () {
            sgModal.classList.add('active');
            document.body.style.overflow = 'hidden';
        });
    }
    function closeSizeGuide() {
        if (!sgModal) return;
        sgModal.classList.remove('active');
        document.body.style.overflow = '';
    }
    var sgClose = document.getElementById('sgClose');
    if (sgClose) sgClose.addEventListener('click', closeSizeGuide);
    if (sgModal) { sgModal.addEventListener('click', function (e) { if (e.target === sgModal) closeSizeGuide(); }); }

    // ═══════════════════════════════
    // QUANTITY & TOAST
    // ═══════════════════════════════
    var qtyValue = document.getElementById('qtyValue');
    var quantity = 1;
    var qtyMinus = document.getElementById('qtyMinus');
    var qtyPlus = document.getElementById('qtyPlus');
    if (qtyMinus) { qtyMinus.addEventListener('click', function () { if (quantity > 1) { quantity--; qtyValue.textContent = quantity; } }); }
    if (qtyPlus) { qtyPlus.addEventListener('click', function () { if (quantity < 10) { quantity++; qtyValue.textContent = quantity; } }); }

    var toast = document.getElementById('toast');
    var toastText = document.getElementById('toastText');
    var toastTimeout;
    function showToast(msg) {
        if (!toast || !toastText) return;
        clearTimeout(toastTimeout);
        toastText.textContent = msg;
        toast.classList.add('show');
        toastTimeout = setTimeout(function () { toast.classList.remove('show'); }, 2500);
    }

    // ═══════════════════════════════
    // ANA ÜRÜN FAVORİYE EKLE
    // ═══════════════════════════════
    var originalFavBtn = document.getElementById('favBtn');
    var wishlistForm = document.getElementById('wishlistForm');

    if (originalFavBtn && wishlistForm) {
        var favBtn = originalFavBtn.cloneNode(true);
        originalFavBtn.parentNode.replaceChild(favBtn, originalFavBtn);

        favBtn.addEventListener('click', async function (e) {
            e.preventDefault();
            if (favBtn.disabled) return;
            favBtn.disabled = true;

            const productIdInput = wishlistForm.querySelector('input[name="productId"]');
            const tokenInput = wishlistForm.querySelector('input[name="__RequestVerificationToken"]');

            if (!productIdInput || !tokenInput) {
                favBtn.disabled = false;
                return;
            }

            const productId = productIdInput.value;
            const token = tokenInput.value;
            var sizeSelect = document.getElementById('sizeSelect');
            let optionId = sizeSelect ? sizeSelect.value : null;

            if (sizeSelect && !optionId) {
                showToast("Lütfen favoriye eklemek için bir ölçü seçiniz!");
                sizeSelect.focus();
                sizeSelect.style.borderColor = '#e53e3e';
                setTimeout(() => { sizeSelect.style.borderColor = ''; }, 1500);
                favBtn.disabled = false;
                return;
            }

            const formData = new FormData();
            formData.append("productId", productId);
            if (optionId) formData.append("optionId", optionId);
            formData.append("__RequestVerificationToken", token);

            const icon = favBtn.querySelector('i');

            try {
                const response = await fetch("/api/FavoriteManager/product/add-favorite", {
                    method: "POST",
                    body: formData
                });

                // 🌟 DÜZELTİLDİ: Üye Girişi Yönlendirme Kontrolleri
                if (response.redirected && response.url.toLowerCase().includes("login") || response.status === 401 || response.status === 403) {
                    showToast("İşlem için giriş yapmalısınız. Yönlendiriliyorsunuz...");
                    setTimeout(() => { window.location.href = "/User/Login"; }, 1500);
                    return;
                }

                const message = await response.text();
                const contentType = response.headers.get("content-type") || "";

                // HTML dönerse veya servis "authenticated" hatası fırlatırsa 500 dönerse
                if (contentType.includes("text/html") || message.trim().startsWith("<!DOCTYPE") || message.trim().startsWith("<html") || (response.status === 500 && message.toLowerCase().includes("authenticated"))) {
                    showToast("İşlem için giriş yapmalısınız. Yönlendiriliyorsunuz...");
                    setTimeout(() => { window.location.href = "/User/Login"; }, 1500);
                    return;
                }

                if (response.status === 500) {
                    showToast("Sunucu hatası! Lütfen tekrar deneyin.");
                    return;
                }

                if (response.ok) {
                    showToast(message);
                    const msgLower = message.toLocaleLowerCase("tr-TR");
                    if (msgLower.includes("çıkarıldı")) {
                        icon.className = "fa-regular fa-heart";
                        icon.style.color = "";
                    } else if (msgLower.includes("eklendi")) {
                        icon.className = "fa-solid fa-heart";
                        icon.style.color = "#e53e3e";
                    }
                    if (typeof updateNavbarCounts === 'function') updateNavbarCounts();
                } else {
                    showToast("Favori işleminde hata oluştu.");
                }
            } catch (err) {
                console.error("Favori işlemi hatası:", err);
                showToast("Beklenmeyen hata!");
            } finally {
                favBtn.disabled = false;
            }
        });
    }

    // ═══════════════════════════════
    // ANA ÜRÜN SEPETE EKLE
    // ═══════════════════════════════
    var sizeSelect = document.getElementById('sizeSelect');

    function executeAddToCart() {
        const desktopBtn = document.getElementById("addToCartBtn");
        const mobileBtn = document.getElementById("stickyCartBtn");
        const buttons = [desktopBtn, mobileBtn].filter(btn => btn !== null);

        if (buttons.length === 0) return;

        const originalHTMLs = buttons.map(btn => btn.innerHTML);
        const productId = (desktopBtn && desktopBtn.dataset.productId) || (mobileBtn && mobileBtn.dataset.productId);
        let optionId = null;

        if (sizeSelect) {
            optionId = parseInt(sizeSelect.value) || null;
            if (!optionId) {
                showToast('Lütfen önce bir ölçü seçiniz!');
                sizeSelect.focus();
                sizeSelect.style.borderColor = '#e53e3e';
                sizeSelect.style.boxShadow = '0 0 0 3px rgba(229,62,62,.15)';
                setTimeout(function () { sizeSelect.style.borderColor = ''; sizeSelect.style.boxShadow = ''; }, 1500);
                return;
            }
        }

        buttons.forEach(btn => {
            btn.disabled = true;
            btn.innerHTML = `<span class="spinner-border spinner-border-sm me-2" style="width:1rem;height:1rem;border-width:0.15em;"></span> Ekleniyor...`;
        });

        fetch("/api/basketmanager/product/add-basket", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ productId: parseInt(productId), optionId: optionId, quantity: quantity })
        })
            .then(async res => {
                const data = await res.json().catch(() => ({}));
                if (!res.ok) throw new Error(data.message || "İstek başarısız.");

                showToast(`Sepete eklendi! (${quantity} adet)`);

                buttons.forEach(btn => {
                    btn.innerHTML = `<i class="fa-solid fa-check me-2"></i> Eklendi!`;
                    btn.style.backgroundColor = "#28a745";
                    btn.style.color = "#ffffff";
                    btn.style.borderColor = "#28a745";
                });

                if (typeof updateNavbarCounts === 'function') updateNavbarCounts();

                setTimeout(() => {
                    buttons.forEach((btn, i) => {
                        btn.disabled = false;
                        btn.style.backgroundColor = "";
                        btn.style.color = "";
                        btn.style.borderColor = "";
                        btn.innerHTML = originalHTMLs[i];
                    });
                }, 1500);
            })
            .catch(err => {
                console.error("Sepete ekleme hatası:", err);
                showToast(err.message || "Hata oluştu");
                buttons.forEach((btn, i) => {
                    btn.disabled = false;
                    btn.innerHTML = originalHTMLs[i];
                });
            });
    }

    const addToCartBtn = document.getElementById('addToCartBtn');
    const stickyCartBtn = document.getElementById('stickyCartBtn');
    if (addToCartBtn) addToCartBtn.addEventListener('click', executeAddToCart);
    if (stickyCartBtn) stickyCartBtn.addEventListener('click', executeAddToCart);

    // Buy now, Copy Link, vs.
    // Ürün Detay sayfasındaki "Hemen Satın Al" butonu JS Kodu
    // ProductDetail.js içindeki "Hemen Satın Al" butonu kodu
    var buyNowBtn = document.getElementById('buyNowBtn');

    if (buyNowBtn) {
        buyNowBtn.addEventListener('click', function (e) {
            e.preventDefault();

            // 1. ÜRÜN ID'SİNİ BUL (HTML'deki Sepete Ekle butonundan veya Formdan alıyoruz)
            var addToCartBtn = document.getElementById('addToCartBtn');
            var productIdInput = document.querySelector('input[name="productId"]');

            var productId = null;
            if (addToCartBtn) {
                productId = addToCartBtn.getAttribute('data-product-id');
            } else if (productIdInput) {
                productId = productIdInput.value;
            }

            if (!productId) {
                console.error("HATA: Sayfada Product ID bulunamadı!");
                showToast('Sistemsel bir hata oluştu, ürün bilgisi alınamadı.');
                return;
            }

            // 2. VARYANT (ÖLÇÜ) KONTROLÜ
            var sizeSelectEl = document.getElementById('sizeSelect');
            var attrId = '';

            // Eğer sayfada select elementi varsa (örneğin tekstil kategorisindeyse)
            if (sizeSelectEl) {
                if (!sizeSelectEl.value || sizeSelectEl.value === "") {
                    showToast('Lütfen önce ölçü seçiniz!');
                    return;
                }
                attrId = sizeSelectEl.value;
            }

            // 3. MİKTAR (QUANTITY) KONTROLÜ
            // HTML'deki <span id="qtyValue"> değerinden okuyoruz
            var qtySpan = document.getElementById('qtyValue');
            var qty = 1;
            if (qtySpan && qtySpan.innerText) {
                var parsedQty = parseInt(qtySpan.innerText.trim(), 10);
                if (!isNaN(parsedQty) && parsedQty > 0) {
                    qty = parsedQty;
                }
            }

            // 4. YÖNLENDİRME
            showToast('Ödeme sayfasına yönlendiriliyorsunuz...');

            // URL'yi oluştur
            var redirectUrl = `/sepet?step=payment&isQuickBuy=true&quickBuyProductId=${productId}&quickBuyQuantity=${qty}`;

            // Eğer varyant (ölçü) seçildiyse URL'ye ekle
            if (attrId) {
                redirectUrl += `&quickBuyAttributeId=${attrId}`;
            }

            // Kısa bir süre bekleyip yönlendir (Toast mesajının görünmesi için)
            setTimeout(function () {
                window.location.href = redirectUrl;
            }, 1300);
        });
    }

    var shareCopyBtn = document.getElementById('shareCopyBtn');
    if (shareCopyBtn) {
        shareCopyBtn.addEventListener('click', function () {
            var url = window.location.href;
            if (navigator.clipboard) {
                navigator.clipboard.writeText(url).then(function () { showToast('Link kopyalandı! 🔗'); });
            } else {
                var input = document.createElement('input');
                input.value = url;
                document.body.appendChild(input);
                input.select();
                document.execCommand('copy');
                document.body.removeChild(input);
                showToast('Link kopyalandı! 🔗');
            }
        });
    }

    document.addEventListener('keydown', function (e) {
        if (lightbox && lightbox.classList.contains('active')) {
            if (e.key === 'Escape') closeLightbox();
            if (e.key === 'ArrowLeft') { showImage(currentIndex - 1); lbImg.src = images[currentIndex].src; }
            if (e.key === 'ArrowRight') { showImage(currentIndex + 1); lbImg.src = images[currentIndex].src; }
            return;
        }
        if (mobileSlider && mobileSlider.classList.contains('active')) {
            if (e.key === 'Escape') closeMobileSlider();
            if (e.key === 'ArrowLeft') msGoTo(msIndex - 1);
            if (e.key === 'ArrowRight') msGoTo(msIndex + 1);
            return;
        }
        if (sgModal && sgModal.classList.contains('active') && e.key === 'Escape') {
            closeSizeGuide();
        }
    });

    // Fiyat Güncelleme
    var priceCurrentEl = document.querySelector('.price-current');
    var stickyPriceEl = document.getElementById('stickyPrice');
    if (sizeSelect && priceCurrentEl) {
        sizeSelect.addEventListener('change', async function () {
            var optionId = this.value;
            var productId = this.dataset.productId;
            if (!optionId || !productId) return;
            try {
                const response = await fetch(`/api/attributes/get-price?productId=${productId}&optionId=${optionId}`);
                if (!response.ok) throw new Error("Fiyat alınamadı");
                const data = await response.json();
                var formatted = Number(data.price).toLocaleString("tr-TR", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                priceCurrentEl.textContent = formatted + " TL";
                priceCurrentEl.setAttribute("content", data.price);
                if (stickyPriceEl) { stickyPriceEl.textContent = formatted + " TL"; }
            } catch (err) {
                console.error("Fiyat çekilemedi:", err);
            }
        });
    }

    // ═══════════════════════════════
    // ÖNERİLEN ÜRÜNLER (TAMAMEN ANİMASYONLU)
    // ═══════════════════════════════
    const recommendedGrid = document.getElementById('recommendedProductsGrid');
    const recommendedSection = document.getElementById('recommendedSection');
    const currentProductIdInput = document.querySelector('input[name="productId"]');
    const currentProductId = currentProductIdInput ? parseInt(currentProductIdInput.value) : 0;

    async function loadRecommendedProducts() {
        if (!recommendedGrid) return;
        try {
            const response = await fetch('/api/Product');
            if (!response.ok) throw new Error("Ürünler çekilemedi");

            const data = await response.json();
            let products = data.products || [];

            products = products.filter(p => p.id !== currentProductId).slice(0, 4);

            if (products.length === 0) {
                recommendedSection.style.display = 'none';
                return;
            }

            recommendedSection.style.display = 'block';
            recommendedGrid.innerHTML = '';

            products.forEach(p => {
                let discountBadge = '';
                let priceHTML = `<span class="ab-price">${p.discountPrice || p.regularPrice} TL</span>`;

                if (p.regularPrice > p.discountPrice) {
                    const percent = Math.round(((p.regularPrice - p.discountPrice) / p.regularPrice) * 100);
                    discountBadge = `<span class="ab-badge ab-badge--red">%${percent} İndirim</span>`;
                    priceHTML = `
                        <span class="ab-price">${p.discountPrice} TL</span>
                        <span class="ab-old">${p.regularPrice} TL</span>
                    `;
                }

                const imageUrl = p.firstPhotoUrl || p.imageUrl || '/images/no-image.jpg';

                const cardHTML = `
                    <article class="ab-card">
                        <div class="ab-img-wrap">
                            ${discountBadge}
                            <button type="button" class="ab-btn-fav" data-product-id="${p.id}" aria-label="Favorilere Ekle" style="position: absolute; top: 10px; right: 10px; z-index: 10; background: white; border: none; border-radius: 50%; width: 35px; height: 35px; display: flex; align-items: center; justify-content: center; box-shadow: 0 2px 5px rgba(0,0,0,0.1); cursor: pointer;">
                                <i class="fa-regular fa-heart" style="font-size: 1.1rem; color: #555; transition: color 0.3s;"></i>
                            </button>
                            <a href="/${p.slug}">
                                <img src="${imageUrl}" alt="${p.name}" loading="lazy" />
                            </a>
                        </div>
                        <div class="ab-info">
                            <a href="/${p.slug}" style="text-decoration: none; color: inherit;">
                                <p class="ab-name">${p.name}</p>
                            </a>
                            <div class="ab-rating" aria-label="5 üzeri 5">
                                <i class="fa-solid fa-star"></i><i class="fa-solid fa-star"></i><i class="fa-solid fa-star"></i><i class="fa-solid fa-star"></i><i class="fa-solid fa-star"></i>
                            </div>
                            <div class="ab-price-row">
                                ${priceHTML}
                            </div>
                            <button class="ab-btn ab-btn-cart" data-product-id="${p.id}" aria-label="${p.name} sepete ekle">
                                <i class="fa-solid fa-bag-shopping" aria-hidden="true"></i> Sepete Ekle
                            </button>
                        </div>
                    </article>
                `;
                recommendedGrid.insertAdjacentHTML('beforeend', cardHTML);
            });

        } catch (err) {
            console.error("Önerilen ürünler hatası:", err);
            recommendedGrid.innerHTML = '<p class="text-muted text-center w-100">Önerilen ürünler yüklenemedi.</p>';
        }
    }

    if (recommendedGrid) {
        recommendedGrid.addEventListener('click', async function (e) {

            // Önerilen Ürün: SEPETE EKLE (ANİMASYONLU)
            const cartBtn = e.target.closest('.ab-btn-cart');
            if (cartBtn) {
                e.preventDefault();
                if (cartBtn.disabled) return;

                const recProductId = cartBtn.getAttribute('data-product-id');
                const originalHTML = cartBtn.innerHTML;

                cartBtn.disabled = true;
                cartBtn.innerHTML = `<span class="spinner-border spinner-border-sm me-2" style="width:1rem;height:1rem;border-width:0.15em;"></span>`;

                try {
                    const response = await fetch("/api/basketmanager/product/add-basket", {
                        method: "POST",
                        headers: { "Content-Type": "application/json" },
                        body: JSON.stringify({ productId: parseInt(recProductId), optionId: null, quantity: 1 })
                    });

                    const data = await response.json().catch(() => ({}));
                    if (!response.ok) throw new Error(data.message || "İstek başarısız.");

                    showToast(`Ürün sepete eklendi!`);

                    cartBtn.innerHTML = `<i class="fa-solid fa-check"></i> Eklendi`;
                    cartBtn.style.backgroundColor = "#28a745";
                    cartBtn.style.color = "#ffffff";

                    if (typeof updateNavbarCounts === 'function') updateNavbarCounts();

                    setTimeout(() => {
                        cartBtn.disabled = false;
                        cartBtn.style.backgroundColor = "";
                        cartBtn.style.color = "";
                        cartBtn.innerHTML = originalHTML;
                    }, 1500);

                } catch (err) {
                    console.error(err);
                    showToast(err.message || "Hata oluştu");
                    cartBtn.disabled = false;
                    cartBtn.innerHTML = originalHTML;
                }
            }

            // Önerilen Ürün: FAVORİYE EKLE (ANİMASYONLU & KONTROLLÜ)
            const favBtn = e.target.closest('.ab-btn-fav');
            if (favBtn) {
                e.preventDefault();
                if (favBtn.disabled) return;

                const recProductId = favBtn.getAttribute('data-product-id');
                const icon = favBtn.querySelector('i');

                const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
                if (!tokenInput) {
                    showToast("Güvenlik tokeni bulunamadı.");
                    return;
                }

                favBtn.disabled = true;

                const formData = new FormData();
                formData.append("productId", recProductId);
                formData.append("__RequestVerificationToken", tokenInput.value);

                try {
                    const response = await fetch("/api/FavoriteManager/product/add-favorite", {
                        method: "POST",
                        body: formData
                    });

                    // 🌟 DÜZELTİLDİ: Üye Girişi Yönlendirme Kontrolleri
                    if (response.redirected && response.url.toLowerCase().includes("login") || response.status === 401 || response.status === 403) {
                        showToast("İşlem için giriş yapmalısınız. Yönlendiriliyorsunuz...");
                        setTimeout(() => { window.location.href = "/User/Login"; }, 1500);
                        return;
                    }

                    const message = await response.text();
                    const contentType = response.headers.get("content-type") || "";

                    // HTML dönerse veya servis "authenticated" hatası fırlatırsa 500 dönerse
                    if (contentType.includes("text/html") || message.trim().startsWith("<!DOCTYPE") || message.trim().startsWith("<html") || (response.status === 500 && message.toLowerCase().includes("authenticated"))) {
                        showToast("İşlem için giriş yapmalısınız. Yönlendiriliyorsunuz...");
                        setTimeout(() => { window.location.href = "/User/Login"; }, 1500);
                        return;
                    }

                    if (response.status === 500) {
                        showToast("Sunucu hatası! Lütfen tekrar deneyin.");
                        return;
                    }

                    if (response.ok) {
                        showToast(message);
                        const msgLower = message.toLocaleLowerCase("tr-TR");

                        if (msgLower.includes("çıkarıldı")) {
                            icon.className = "fa-regular fa-heart";
                            icon.style.color = "#555";
                        } else if (msgLower.includes("eklendi")) {
                            icon.className = "fa-solid fa-heart";
                            icon.style.color = "#e53e3e";
                        }

                        if (typeof updateNavbarCounts === 'function') updateNavbarCounts();
                    } else {
                        showToast("Favori işleminde hata oluştu.");
                    }
                } catch (err) {
                    console.error(err);
                    showToast("Beklenmeyen hata!");
                } finally {
                    favBtn.disabled = false;
                }
            }
        });
    }

    loadRecommendedProducts();
} // <-- initProductPage SONU

// ═══════════════════════════════
// SAYFA YÜKLENME
// ═══════════════════════════════
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initProductPage);
} else {
    initProductPage();
}

// ═══════════════════════════════
// NAVBAR COUNT GÜNCELLEME
// ═══════════════════════════════
async function updateNavbarCounts() {
    try {
        const response = await fetch('/api/NavbarCount/count', { cache: 'no-cache' });
        if (!response.ok) throw new Error('API isteği başarısız');

        const data = await response.json();

        document.querySelectorAll('.js-favorite-count').forEach(el => el.textContent = data.favoriteCount);
        document.querySelectorAll('.js-cart-count').forEach(el => el.textContent = data.cartItemCount);

    } catch (error) {
        console.error("Navbar sayıları güncellenirken hata:", error);
    }
}

if (document.readyState === 'loading') {
    document.addEventListener("DOMContentLoaded", updateNavbarCounts);
} else {
    updateNavbarCounts();
}




// ═══════════════════════════════
// USER DROPDOWN LOGIC
// ═══════════════════════════════
const userWrapper = document.querySelector('.js-user-wrapper');
const userTrigger = document.querySelector('.js-user-trigger');

if (userTrigger && userWrapper) {
    userTrigger.addEventListener('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        userWrapper.classList.toggle('is-open');
    });

    // Dışarı tıklandığında kapat
    document.addEventListener('click', function (e) {
        if (!userWrapper.contains(e.target)) {
            userWrapper.classList.remove('is-open');
        }
    });
}