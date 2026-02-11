const toastEl = document.getElementById("favoriteToast");
const toastBody = document.getElementById("favoriteToastBody");






// Ürünlere genel istek yapısını ele alalım!
async function fetchProducts({ mode, count, pageSize, category }) {

    switch (mode) {
        //Statik ürün çekme; Örnek olarak 4 ürün çekmek gibi!
        case "static":
            return await fetchStaticProducts(count);
        //Normal ürün çekme - eski versiyon -> pagination var ama infinite scroll yok
        case "paged":
            return await fetchPagedProducts(pageSize);

        //Normal ürün çekme - yeni eklenen fonksiyon -> pagination ve infinite scroll var
        case "paged_withLoad":
            return await fetchProductsPagedWithLoadEffect(1, pageSize);

        //kategoriye göre ürün çekme - eski versiyon -> pagination var ama infinite scroll yok
        case "category":
            return await fetchCategoryProducts(category, pageSize);

        //kategoriye göre ürün çekme - yeni eklenen fonksiyon -> pagination ve infinite scroll var
        case "category_paged":
            return await fetchCategoryProductsPaged(category, 1, pageSize);

        default:
            console.warn("Unknown mode:", mode);
            return [];
    }

}


async function fetchStaticProducts(count) {
    const res = await fetch(`/api/product`);
    const json = await res.json();

    return json.products.slice(0, count).map(p => convertToCardModel(p));
}


//Normal ürün çekme - eski versiyon
async function fetchPagedProducts(pageSize) {
    const res = await fetch(`/api/product/paged?page=1&pageSize=${pageSize}`);
    const json = await res.json();

    return json.data.map(p => convertToCardModel(p));
}

//Normal ürün çekme load efektli! - yeni eklenen fonksiyon
async function fetchProductsPagedWithLoadEffect(page, pageSize) {
    const res = await fetch(`/api/product/load?page=${page}&pageSize=${pageSize}`);
    const json = await res.json();

    if (!json.products) return { total: 0, products: [] };

    return {
        total: json.total,
        products: json.products.map(p => convertToCardModel(p))
    }
}

//kategoriye göre ürün çekme - eski versiyon - load efekt yok!
async function fetchCategoryProducts(category, pageSize) {
    const res = await fetch(`/api/product/category?categorySlug=${category}&page=1&pageSize=${pageSize}`);
    const json = await res.json();

    return json.products.map(p => convertToCardModel(p));
}

//kategoriye göre ürün çekme - yeni eklenen fonksiyon - load efektli!
async function fetchCategoryProductsPaged(category, page, pageSize) {
    const res = await fetch(`/api/product/category?categorySlug=${category}&page=${page}&pageSize=${pageSize}`);
    const json = await res.json();

    if (!json.products) return { total: 0, products: [] };

    return {
        total: json.total,
        products: json.products.map(p => convertToCardModel(p))
    }
}


const ProductState = {
    pages: {},
    loading: {},
    finished: {}, //artık ürün yok mu?
    totalPages: {}
};







function convertToCardModel(p) {
    return {
        id: p.id,
        ad: p.name,
        slug: p.slug,
        link: p.slug,
        etiket: p.tag || "Avantajlı Ürün",
        resim: p.firstPhotoUrl,
        kategori: p.category || "premium",
        categoryId: p.categoryId || null,
        teslimat: "🚚 Aynı Gün Kargoda",
        yildiz: p.rating || 4,
        yorum: p.reviewCount || 150,
        fiyat: p.discountPrice ?? p.regularPrice,
        orijinal_fiyat: p.discountPrice ? p.regularPrice : null,
        indirim: p.discountPrice
            ? Math.round(100 - (p.discountPrice * 100 / p.regularPrice))
            : null
    };
}






// INSTANCE INIT – HER VIEWCOMPONENT BURAYI ÇAĞIRACAK
async function initNewProductCard(
    uid,
    mode = "static",
    count = 4,
    pageSize = 8,
    category = null
) {
    const iskeletId = `iskeletGrid-${uid}`;
    const icerikId = `icerikGrid-${uid}`;

    let urunler = [];
    let total = 0;

    try {

        // ----------------------------------------
        // 🔥 MODE: paged_withLoad (infinite scroll var)
        // ----------------------------------------
        if (mode === "paged_withLoad") {
            const result = await fetchProductsPagedWithLoadEffect(1, pageSize);
            urunler = result.products;
            total = result.total;
        }

        // ----------------------------------------
        // 🔥 MODE: category_paged (infinite scroll var)
        // ----------------------------------------
        else if (mode === "category_paged") {
            const result = await fetchCategoryProductsPaged(category, 1, pageSize);
            urunler = result.products;
            total = result.total;
        }

        // ----------------------------------------
        // 🔥 MODE: category (infinite scroll YOK)
        // ----------------------------------------
        else if (mode === "category" && category) {
            const result = await fetchCategoryProducts(category, pageSize);
            urunler = result;
            total = result.length; // ilk yüklemede total yok → liste sayısı
        }

        // ----------------------------------------
        // 🔥 static, paged (klasik modlar)
        // ----------------------------------------
        else {
            urunler = await fetchProducts({
                mode,
                count,
                pageSize,
                category
            });
        }

    } catch (err) {
        console.error("Ürünler çekilemedi:", err);
        urunler = [];
    }

    // --------------------------------------------------
    // ❌ Ürün gelmediyse “yüklenemedi” mesajı
    // --------------------------------------------------
    if (!urunler || urunler.length === 0) {
        const iskeletGrid = document.getElementById(iskeletId);
        if (iskeletGrid) {
            iskeletGrid.innerHTML = `
    <div class="w-full flex flex-col items-center justify-center py-10 text-center text-slate-700">

        <!-- Başlık -->
        <h2 class="text-lg font-semibold mb-1">
            Ürünler yüklenemedi
        </h2>

        <!-- Açıklama -->
        <p class="text-sm text-slate-500 mb-4">
            İnternet bağlantınız yavaş olabilir veya bu sayfada henüz ürün yüklenmemiş olabilir.
        </p>

        <!-- Yenileme -->
        <button onclick="location.reload()"
            class="px-4 py-2 text-sm font-medium bg-black text-white rounded-lg shadow hover:bg-slate-800 transition">
            Yeniden Dene
        </button>

    </div>
`;

        }
        return;
    }


    // --------------------------------------------------
    // ÜRÜNLERİ RENDER ET
    // --------------------------------------------------
    urunleriRenderEt(urunler, icerikId);

    setTimeout(() => {
        iskeletiniGizle(iskeletId, icerikId);
        lazyLoadResimleri(icerikId);
        baslat(icerikId);
        kartTiklamaAktifEt(icerikId);
    }, 800);



    // --------------------------------------------------
    // 🔥 INFINITE SCROLL: category_paged
    // --------------------------------------------------
    if (mode === "category_paged") {

        if (!total || total <= pageSize) return;

        ProductState.pages[uid] = 1;
        ProductState.loading[uid] = false;
        ProductState.finished[uid] = false;
        ProductState.totalPages[uid] = Math.ceil(total / pageSize);

        setupInfiniteScroll(uid, category, pageSize, icerikId, mode);
    }

    // --------------------------------------------------
    // 🔥 INFINITE SCROLL: paged_withLoad
    // --------------------------------------------------
    if (mode === "paged_withLoad") {

        if (!total || total <= pageSize) return;

        ProductState.pages[uid] = 1;
        ProductState.loading[uid] = false;
        ProductState.finished[uid] = false;
        ProductState.totalPages[uid] = Math.ceil(total / pageSize);

        setupInfiniteScroll(uid, null, pageSize, icerikId, mode);
    }


}


async function setupInfiniteScroll(uid, category, pageSize, icerikGridId, mode) {

    let debounceTimer = null;

    window.addEventListener("scroll", () => {

        if (ProductState.finished[uid]) return;

        clearTimeout(debounceTimer);

        debounceTimer = setTimeout(async () => {

            if (ProductState.loading[uid]) return;

            // === YENİ: ÜRÜN GRID’İN ALTINA GELİNCE TETİKLE ===
            const grid = document.getElementById(icerikGridId);
            if (!grid) return;

            const gridBottom = grid.getBoundingClientRect().bottom + window.scrollY;

            const nearBottom =
                window.innerHeight + window.scrollY >= gridBottom - 350;

            if (!nearBottom) return;
            // ===================================================

            const currentPage = ProductState.pages[uid] || 1;
            const totalPages = ProductState.totalPages[uid] || 1;

            if (currentPage >= totalPages) {
                ProductState.finished[uid] = true;
                hideScrollSkeleton(icerikGridId);
                return;
            }

            ProductState.loading[uid] = true;
            showScrollSkeleton(icerikGridId);

            const nextPage = currentPage + 1;
            ProductState.pages[uid] = nextPage;

            let newProducts = [];

            // 🔥 paged_withLoad
            if (mode === "paged_withLoad") {
                const result = await fetchProductsPagedWithLoadEffect(nextPage, pageSize);
                newProducts = result.products || [];
            }

            // 🔥 category_paged
            if (mode === "category_paged") {
                const result = await fetchCategoryProductsPaged(category, nextPage, pageSize);
                newProducts = result.products || [];
            }

            if (!newProducts.length) {
                ProductState.finished[uid] = true;
                hideScrollSkeleton(icerikGridId);
                ProductState.loading[uid] = false;
                return;
            }


            appendProducts(icerikGridId, newProducts);

            hideScrollSkeleton(icerikGridId);
            ProductState.loading[uid] = false;

        }, 400);
    });
}



function renderSkeletonCard() {
    return `
        <div class="urun-karti iskelet scroll-skeleton" data-scroll-skeleton="true">
            <div class="urun-resim iskelet-resim"></div>
            <div class="urun-bilgi">
                <div class="iskelet-teslimat iskelet-satir"></div>
                <div class="iskelet-baslik iskelet-satir"></div>
                <div class="iskelet-baslik iskelet-satir" style="width: 80%;"></div>
                <div class="iskelet-degerlendirme iskelet-satir"></div>
                <div class="iskelet-fiyat iskelet-satir"></div>
                <div class="iskelet-buton iskelet-satir"></div>
            </div>
        </div>
    `;
}



function showScrollSkeleton(icerikGridId) {
    const grid = document.getElementById(icerikGridId);
    if (!grid) return;

    // Zaten skeleton varsa göster
    const existing = grid.querySelectorAll('[data-scroll-skeleton="true"]');
    if (existing.length > 0) {
        existing.forEach(x => x.style.display = "block");
        return;
    }

    // 4 tane skeleton kart üret
    const skeletonCount = 4;

    for (let i = 0; i < skeletonCount; i++) {
        const wrapper = document.createElement("div");
        wrapper.innerHTML = renderSkeletonCard();
        grid.appendChild(wrapper.firstElementChild);
    }
}






function hideScrollSkeleton(icerikGridId) {
    const grid = document.getElementById(icerikGridId);
    if (!grid) return;

    grid.querySelectorAll('[data-scroll-skeleton="true"]').forEach(s => s.remove());
}





function appendProducts(icerikGridId, products) {

    const container = document.getElementById(icerikGridId);
    if (!container) return;

    let html = "";

    products.forEach(u => {
        html += buildProductCardHtml(u);
    });

    container.insertAdjacentHTML("beforeend", html);

    // Yeni gelen ürünlere eventleri yeniden bağla
    lazyLoadResimleri(icerikGridId);
    kartTiklamaAktifEt(icerikGridId);
    baslat(icerikGridId);
}










function buildProductCardHtml(urun) {

    const yildizlar =
        '★'.repeat(urun.yildiz) + '☆'.repeat(5 - urun.yildiz);

    const etiketTip = urun.kategori === 'premium' ? 'premium' : 'mini';
    const etiketText = urun.kategori === 'premium' ? 'Avantajlı Ürün' : 'Fırsat Ürünü';

    let fiyatHTML = `<span class="guncel-fiyat">${urun.fiyat.toFixed(2).replace('.', ',')} TL</span>`;

    if (urun.orijinal_fiyat) {
        fiyatHTML = `
            <span class="orijinal-fiyat">${urun.orijinal_fiyat.toFixed(2).replace('.', ',')} TL</span>
            <span class="guncel-fiyat">${urun.fiyat.toFixed(2).replace('.', ',')} TL</span>
            <span class="indirim-etiket">%${urun.indirim}</span>
        `;
    }

    return `
        <div class="urun-karti" data-link="${urun.link}">
            <div class="urun-resim">
                <img 
                    class="urun-img"
                    data-src="${urun.resim}"
                    alt="${urun.ad}"
                    onerror="this.classList.add('resim-hatasi'); this.alt='🖼️ Görsel Yüklenemedi'"
                >
                <span class="etiket ${etiketTip}">${etiketText}</span>
                <button class="favori-btn">♡</button>
            </div>

            <div class="urun-bilgi">
                <div class="ucretsiz-teslimat">${urun.teslimat}</div>

                <h3 class="urun-baslik">${urun.ad}</h3>

                <div class="degerlendirme">
                    <div class="yildiz">${yildizlar}</div>
                </div>

                <div class="fiyat">${fiyatHTML}</div>

                <button class="sepete-ekle-btn"
                    data-product-id="${urun.id}"
                    data-category-id="${urun.categoryId}">
                    Sepete Ekle
                </button>

            </div>
        </div>
    `;
}







// Ürünleri HTML'de Render Et
function urunleriRenderEt(urunler, icerikGridId) {
    const icerikGrid = document.getElementById(icerikGridId);
    if (!icerikGrid) return;

    if (!urunler || urunler.length === 0) {
        icerikGrid.innerHTML = '<div style="grid-column: 1 / -1; text-align: center; padding: 40px;"><h2>Ürün bulunamadı!</h2></div>';
        return;
    }

    let html = '';

    urunler.forEach(urun => {
        const yildizlar = '★'.repeat(urun.yildiz) + '☆'.repeat(5 - urun.yildiz);
        const etiketTip = urun.kategori === 'premium' ? 'premium' : 'mini';
        const etiketText = urun.kategori === 'premium' ? 'Avantajlı Ürün' : 'MİNİ ÇİÇEK';

        let fiyatHTML = `<span class="guncel-fiyat">${urun.fiyat.toFixed(2).replace('.', ',')} TL</span>`;

        if (urun.orijinal_fiyat) {
            fiyatHTML = `
                <span class="orijinal-fiyat">${urun.orijinal_fiyat.toFixed(2).replace('.', ',')} TL</span>
                <span class="guncel-fiyat">${urun.fiyat.toFixed(2).replace('.', ',')} TL</span>
                <span class="indirim-etiket">%${urun.indirim}</span>
            `;
        }

        html += `
            <div class="urun-karti" data-link="${urun.link}">
                <div class="urun-resim">
                    <img 
                        class="urun-img"
                        data-src="${urun.resim}"
                        alt="${urun.ad}"
                        onerror="this.classList.add('resim-hatasi'); this.alt='🖼️ Görsel Yüklenemedi'"
                    >
                    <span class="etiket ${etiketTip}">${urun.etiket}</span>
                    <button class="favori-btn">♡</button>
                </div>

                <div class="urun-bilgi">
                    <div class="ucretsiz-teslimat">${urun.teslimat}</div>
                    <h3 class="urun-baslik">${urun.ad}</h3>

                    <div class="degerlendirme">
                        <div class="yildiz">${yildizlar}</div>
                    </div>

                    <div class="fiyat">${fiyatHTML}</div>

                    <button class="sepete-ekle-btn"
                            data-product-id="${urun.id}"
                            data-category-id="${urun.categoryId}">
                        Sepete Ekle
                    </button>

                </div>
            </div>
        `;


    });

    icerikGrid.innerHTML = html;
}

















// Skeleton Loading'i Gizle ve İçeriği Göster
function iskeletiniGizle(iskeletGridId, icerikGridId) {
    const iskeletGrid = document.getElementById(iskeletGridId);
    const icerikGrid = document.getElementById(icerikGridId);
    if (!iskeletGrid || !icerikGrid) return;

    // Skeleton'u fade out
    iskeletGrid.style.opacity = '0';
    iskeletGrid.style.transition = 'opacity 0.5s ease';

    setTimeout(() => {
        iskeletGrid.style.display = 'none';
        icerikGrid.style.display = 'grid';
        icerikGrid.style.opacity = '0';

        // İçeriği fade in
        setTimeout(() => {
            icerikGrid.style.transition = 'opacity 0.5s ease';
            icerikGrid.style.opacity = '1';
        }, 10);
    }, 500);
}

// ❌ DOMContentLoaded BLOĞU KALKTI
// Artık her component kendini initNewProductCard(uid) ile başlatıyor.

// Lazy Load - Resimleri Yükleme
function lazyLoadResimleri(icerikGridId) {
    const container = document.getElementById(icerikGridId);
    if (!container) return;

    const images = container.querySelectorAll('.urun-img');

    if ('IntersectionObserver' in window) {
        const imageObserver = new IntersectionObserver((entries, observer) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const img = entry.target;
                    img.src = img.dataset.src;
                    img.classList.add('resim-yuklendi');
                    observer.unobserve(img);
                }
            });
        });

        images.forEach(img => imageObserver.observe(img));
    } else {
        images.forEach(img => {
            img.src = img.dataset.src;
            img.classList.add('resim-yuklendi');
        });
    }
}

// Sadece ilgili container içindeki butonlara event bağla
function baslat(icerikGridId) {
    const container = document.getElementById(icerikGridId);
    if (!container) return;

    const sepeteEkleBtns = container.querySelectorAll('.sepete-ekle-btn');

    sepeteEkleBtns.forEach(btn => {
        btn.replaceWith(btn.cloneNode(true));
    });

    const cleanButtons = container.querySelectorAll('.sepete-ekle-btn');

    cleanButtons.forEach(btn => {

        btn.addEventListener('click', function (e) {
            e.stopPropagation();

            const productId = this.dataset.productId;
            const categoryId = this.dataset.categoryId;

            //  API + yazı değiştirme addToCart'ta yapılacak
            addToCart(this, productId, categoryId);

            //  Kart küçülme animasyonu
            const card = this.closest('.urun-karti');
            if (card) {
                card.style.transform = 'scale(0.96)';
                setTimeout(() => card.style.transform = '', 200);
            }
        });
    });


    // FAVORİ SİSTEMİ
    const favoriBtns = container.querySelectorAll(".favori-btn");
    favoriBtns.forEach(fav => fav.replaceWith(fav.cloneNode(true)));

    const cleanFavs = container.querySelectorAll(".favori-btn");

    cleanFavs.forEach(favBtn => {
        favBtn.addEventListener('click', async function (e) {
            e.stopPropagation();

            const card = this.closest(".urun-karti");
            const productId = card?.querySelector('.sepete-ekle-btn')?.dataset.productId;

            if (!productId) return;

            const toastEl = document.getElementById("favoriteToast");
            const toastBody = document.getElementById("favoriteToastBody");

            // İkon: ♡ veya ♥ kullandığın için basit olacak
            let iconBtn = this; // butonun kendisi

            // Backend'e göndereceğimiz formData
            const formData = new FormData();
            formData.append("productId", productId);

            try {
                const response = await fetch("/api/favoritemanager/product/add-favorite", {
                    method: "POST",
                    body: formData
                });


                // Navbar güncellemesi
                if (typeof updateNavbarCounts === 'function') {
                    updateNavbarCounts();
                }

                // Login yönlendirme
                if ([401, 403, 500].includes(response.status)) {
                    window.location.href = "/User/Login";
                    return;
                }

                const message = await response.text();

                toastBody.textContent = message;

                if (response.ok) {

                    if (message.includes("eklendi")) {
                        // Favoriye eklendi
                        iconBtn.textContent = "♥";
                        iconBtn.classList.add("aktif");
                        iconBtn.style.color = "red";

                        toastEl.classList.remove("bg-danger");
                        toastEl.classList.add("bg-success");
                    }
                    else if (message.includes("çıkarıldı")) {
                        // Favoriden çıkarıldı
                        iconBtn.textContent = "♡";
                        iconBtn.classList.remove("aktif");
                        iconBtn.style.color = "#333";

                        toastEl.classList.remove("bg-success");
                        toastEl.classList.add("bg-danger");
                    }

                    new bootstrap.Toast(toastEl).show();
                }
                else {
                    toastBody.textContent = "Favori işleminde hata oluştu!";
                    toastEl.classList.remove("bg-success");
                    toastEl.classList.add("bg-danger");
                    new bootstrap.Toast(toastEl).show();
                }

            } catch (err) {
                console.error(err);
                toastBody.textContent = "Beklenmeyen bir hata oluştu!";
                toastEl.classList.remove("bg-success");
                toastEl.classList.add("bg-danger");
                new bootstrap.Toast(toastEl).show();
            }
        });
    });










}











// Kalp Animasyon
const style = document.createElement('style');
style.textContent = `
    @keyframes kalp-atisi {
        0%, 100% {
            transform: scale(1);
        }
        25% {
            transform: scale(1.2);
        }
        50% {
            transform: scale(1);
        }
        75% {
            transform: scale(1.1);
        }
    }
`;
document.head.appendChild(style);







// KARTA TIKLAYINCA ÜRÜN SAYFASINA GİT
function kartTiklamaAktifEt(icerikGridId) {
    const container = document.getElementById(icerikGridId);
    if (!container) return;

    container.querySelectorAll('.urun-karti').forEach(card => {
        const link = card.getAttribute('data-link'); // slug bilgisi

        card.addEventListener('click', function () {
            window.location.href = "/" + link;
        });

        // Sepete ekle ve favori tıklanınca yönlendirme iptal
        card.querySelectorAll('.sepete-ekle-btn, .favori-btn').forEach(btn => {
            btn.addEventListener('click', function (e) {
                e.stopPropagation();
            });
        });
    });
}




















///////////////////////////////////









//Sepete ekleme sistemi!
async function addToCart(button = null, productId, categoryId) {

    const originalText = button.textContent;

    // 1️⃣ EKLENİYOR…
    button.disabled = true;
    button.innerHTML = `<span class="spinner-border spinner-border-sm me-2"></span> Ekleniyor...`;

    const catId = parseInt(categoryId);
    const isTekstil = (catId === 1);

    let optionId = null;

    // Option kontrolü
    if (isTekstil) {
        const sizeSelect = document.getElementById("sizeSelect");
        if (!sizeSelect || !sizeSelect.value) {
            optionId = await getCheapestOption(productId);
            if (!optionId) {
                alert("Bu ürün için uygun bir ölçü bulunamadı!");
                resetButton(button, originalText);
                return;
            }
        } else {
            optionId = parseInt(sizeSelect.value);
        }
    }

    const quantity = document.getElementById("quantity")
        ? parseInt(document.getElementById("quantity").value)
        : 1;

    const body = { productId, optionId, quantity };

    fetch("/api/basketmanager/product/add-basket", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body)
    })
        .then(async res => {
            const ct = res.headers.get("content-type") || "";
            const data = ct.includes("application/json") ? await res.json() : {};

            if (!res.ok) throw new Error(data.message || "Sepete eklenirken hata oluştu.");

            // Toast
            const toastEl = document.getElementById("addToCartToast");
            if (toastEl) new bootstrap.Toast(toastEl).show();

            if (typeof updateNavbarCounts === "function") updateNavbarCounts();


            // 2SEPETE EKLENDİ
            button.innerHTML = `<i class="fas fa-check me-2"></i> Sepete Eklendi!`;
            button.style.backgroundColor = "#28a745";
            button.style.color = "#fff";
            button.style.borderColor = "#28a745";


            // 3️ 2 saniye sonra eski haline dön
            setTimeout(() => {
                resetButton(button, originalText);
            }, 2000);

            window.openMiniCart({
                preventDefault() { },
                stopPropagation() { }
            });



        }).catch(err => {
            alert(err.message || "Beklenmeyen bir hata oluştu.");
            resetButton(button, originalText);
        });
}



//Sepet ekleme için en ucuz opsiyonu bulma işlemi
async function getCheapestOption(productId) {
    try {
        const res = await fetch(`/api/products/${productId}/attributes`);
        const data = await res.json();

        const prices = data.prices;
        const optionIds = Object.keys(prices);

        if (!optionIds.length) return null;

        // 🔥 En düşük fiyatı bul
        let cheapestOption = optionIds[0];
        let cheapestPrice = prices[cheapestOption];

        for (const id of optionIds) {
            if (prices[id] < cheapestPrice) {
                cheapestPrice = prices[id];
                cheapestOption = id;
            }
        }

        return parseInt(cheapestOption);

    } catch (err) {
        console.error("Option fiyatları alınamadı:", err);
        return null;
    }
}

//Sepete ekledikten sonra butonu güncelleme işlemi
function resetButton(button, originalHTML) {
    if (!button) return;

    button.disabled = false;
    button.innerHTML = originalHTML;

    // ✔ Stil sıfırla
    button.style.backgroundColor = "";
    button.style.color = "";
    button.style.borderColor = "";
    button.style.transition = ""; // varsa geçiş efekti de temizlenir
}








