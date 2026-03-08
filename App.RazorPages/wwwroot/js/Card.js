let cities = [];
let districts = [];
let neighborhoods = [];

const citySelect = document.getElementById("citySelect");
const districtSelect = document.getElementById("districtSelect");
const neighborhoodSelect = document.getElementById("neighborhoodSelect");

document.addEventListener("DOMContentLoaded", async () => {

    // İlk state
    disableSelect(districtSelect, "Önce il seçiniz");
    disableSelect(neighborhoodSelect, "Önce ilçe seçiniz");

    cities = await fetch("/data/Cities.json").then(r => r.json());
    districts = await fetch("/data/Districts.json").then(r => r.json());
    neighborhoods = await fetch("/data/Neighborhoods.json").then(r => r.json());

    fillCities();
});

function fillCities() {

    citySelect.innerHTML = `<option value="">İl seçiniz*</option>`;

    cities.forEach(city => {
        citySelect.innerHTML += `
            <option value="${city.sehir_adi}" data-id="${city.sehir_id}">
                ${city.sehir_adi}
            </option>`;
    });
}

function disableSelect(select, message) {
    select.disabled = true;
    select.innerHTML = `<option>${message}</option>`;
    select.classList.add("bg-gray-100", "cursor-not-allowed");
}

function enableSelect(select) {
    select.disabled = false;
    select.classList.remove("bg-gray-100", "cursor-not-allowed");
}

citySelect.addEventListener("change", function () {

    const cityId = this.options[this.selectedIndex]?.dataset.id;

    // Her durumda mahalle reset
    disableSelect(neighborhoodSelect, "Önce ilçe seçiniz");

    if (!cityId) {
        disableSelect(districtSelect, "Önce il seçiniz");
        return;
    }

    enableSelect(districtSelect);

    districtSelect.innerHTML = `<option value="">İlçe seçiniz*</option>`;

    const filteredDistricts = districts.filter(x => x.sehir_id == cityId);

    filteredDistricts.forEach(d => {
        districtSelect.innerHTML += `
            <option value="${d.ilce_adi}" data-id="${d.ilce_id}">
                ${d.ilce_adi}
            </option>`;
    });
});

districtSelect.addEventListener("change", function () {

    const districtId = this.options[this.selectedIndex]?.dataset.id;

    if (!districtId) {
        disableSelect(neighborhoodSelect, "Önce ilçe seçiniz");
        return;
    }

    enableSelect(neighborhoodSelect);

    neighborhoodSelect.innerHTML = `<option value="">Mahalle seçiniz*</option>`;

    const filteredNeighborhoods = neighborhoods.filter(x => x.ilce_id == districtId);

    filteredNeighborhoods.forEach(n => {
        neighborhoodSelect.innerHTML += `
            <option value="${n.mahalle_adi}">
                ${n.mahalle_adi}
            </option>`;
    });
});







const LS_KEY = "morlido_address";


async function loadGuestAddressFromStorage() {

    const saved = localStorage.getItem("Morlido_Guest_Address");
    const btnText = document.getElementById("loadGuestAddressText");

    if (!saved) {
        btnText.textContent = "Kayıtlı adres bulunamadı ❌";
        setTimeout(() => btnText.textContent = "Kayıtlı Adresimi Getir", 2000);
        return;
    }

    const data = JSON.parse(saved);

    // Normal inputlar
    document.getElementById("AddressRequestInput_Email").value = data.email ?? "";
    document.getElementById("AddressRequestInput_Fullname").value = data.fullname ?? "";
    document.getElementById("AddressRequestInput_Title").value = data.title ?? "";
    document.getElementById("AddressRequestInput_Address").value = data.address ?? "";
    document.getElementById("AddressRequestInput_Zipcode").value = data.zipcode ?? "";
    document.getElementById("AddressRequestInput_Phone").value = data.phone ?? "";

    /* ============================
       CITY → DISTRICT → NEIGHBORHOOD
    ============================ */

    // 1️⃣ City
    citySelect.value = data.city;
    citySelect.dispatchEvent(new Event("change"));

    // küçük bekleme → district listesi dolsun
    await wait(50);

    // 2️⃣ District
    districtSelect.value = data.district;
    districtSelect.dispatchEvent(new Event("change"));

    await wait(50);

    // 3️⃣ Neighborhood
    neighborhoodSelect.value = data.neighborhood;

    // UI feedback
    btnText.textContent = "Adres getirildi ✔️";
    setTimeout(() => btnText.textContent = "Kayıtlı Adresimi Getir", 2000);
}


function wait(ms) {
    return new Promise(resolve => setTimeout(resolve, ms));
}





function showSuccessToast(message) {
    const toast = document.getElementById("toastSuccess");
    const msg = document.getElementById("toastSuccessMessage");

    msg.textContent = message;

    toast.classList.remove("hidden", "opacity-0");
    toast.classList.add("opacity-100");

    setTimeout(() => {
        toast.classList.add("opacity-0");
        setTimeout(() => toast.classList.add("hidden"), 300);
    }, 2500);
}





async function checkUserAuthenticated() {
    try {
        const res = await fetch("/api/auth/is-authenticated");
        const data = await res.json();
        return data.isAuthenticated === true;
    }
    catch (err) {
        console.error("Auth kontrolü başarısız:", err);
        return false;
    }
}




async function saveGuestAddress() {

    const isLoggedIn = await checkUserAuthenticated();

    if (isLoggedIn) {
        console.warn("Kullanıcı giriş yapmış; guest adres kaydı yapılmaz.");
        return;
    }

    const addressData = {
        email: document.getElementById("AddressRequestInput_Email").value.trim(),
        fullname: document.getElementById("AddressRequestInput_Fullname").value.trim(),
        title: document.getElementById("AddressRequestInput_Title").value.trim(),

        city: document.getElementById("citySelect").value.trim(),
        district: document.getElementById("districtSelect").value.trim(),
        neighborhood: document.getElementById("neighborhoodSelect").value.trim(),

        address: document.getElementById("AddressRequestInput_Address").value.trim(),
        zipcode: document.getElementById("AddressRequestInput_Zipcode").value.trim(),
        phone: normalizePhone(
            document.getElementById("AddressRequestInput_Phone").value.trim()
        )
    };

    localStorage.setItem("Morlido_Guest_Address", JSON.stringify(addressData));

    const btn = document.getElementById("guestSaveButton");
    if (btn) btn.textContent = "Adresiniz başarıyla kaydedildi ✔️";
}







/* ============================
    SAYFA YÜKLENİNCE
============================== */
document.addEventListener("DOMContentLoaded", async () => {

    const btnToggle = document.getElementById("cartToggleBtn");
    const wrapperCartContent = document.getElementById("cartContentWrapper");
    const contentCart = document.getElementById("cartContent");
    const arrowCart = document.getElementById("cartArrow");

    let open = true;

    btnToggle.addEventListener("click", () => {
        open = !open;

        if (open) {
            wrapperCartContent.style.maxHeight = contentCart.scrollHeight + "px";
            contentCart.classList.remove("opacity-0", "scale-95");
            contentCart.classList.add("opacity-100", "scale-100");
            arrowCart.classList.remove("rotate-180");
        } else {
            wrapperCartContent.style.maxHeight = "0px";
            contentCart.classList.remove("opacity-100", "scale-100");
            contentCart.classList.add("opacity-0", "scale-95");
            arrowCart.classList.add("rotate-180");
        }
    });

    // ilk yüklemede maxHeight doğru ayarlansın
    wrapperCartContent.style.maxHeight = contentCart.scrollHeight + "px";











    const loadBtn = document.getElementById("loadGuestAddressBtn");
    if (loadBtn) {
        loadBtn.addEventListener("click", loadGuestAddressFromStorage);
    }


    const guestBtn = document.getElementById("guestSaveButton");
    if (guestBtn) {
        guestBtn.addEventListener("click", saveGuestAddress);
    }

    const submitBtn = document.getElementById("submitButton");
    if (submitBtn) {
        submitBtn.addEventListener("click", validateAndProcessAddressForm);
    }

    const form = document.getElementById("addressForm");
    if (form) {
        form.addEventListener("submit", validateAndProcessAddressForm);
    }


    const slider = document.getElementById("kasaSlider");
    const prevBtn = document.getElementById("prevBtn");
    const nextBtn = document.getElementById("nextBtn");

    // Her tıklamada kayma mesafesi
    const scrollAmount = 230;

    nextBtn.addEventListener("click", () => {
        slider.scrollBy({ left: scrollAmount, behavior: "smooth" });
    });

    prevBtn.addEventListener("click", () => {
        slider.scrollBy({ left: -scrollAmount, behavior: "smooth" });
    });


    const isLoggedIn = await checkUserAuthenticated();

    // Kullanıcı login ise guest adres sistemini tamamen devre dışı bırak
    if (isLoggedIn) return;

    const saved = localStorage.getItem("Morlido_Guest_Address");

    if (!saved) return;

    const data = JSON.parse(saved);

    // Forma bas
    if (data.email) document.getElementById("AddressRequestInput_Email").value = data.email;
    if (data.fullname) document.getElementById("AddressRequestInput_Fullname").value = data.fullname;
    if (data.title) document.getElementById("AddressRequestInput_Title").value = data.title;

    if (data.city) document.getElementById("citySelect").value = data.city;
    if (data.district) document.getElementById("districtSelect").value = data.district;
    if (data.neighborhood) document.getElementById("neighborhoodSelect").value = data.neighborhood;

    if (data.address) document.getElementById("AddressRequestInput_Address").value = data.address;
    if (data.zipcode) document.getElementById("AddressRequestInput_Zipcode").value = data.zipcode;
    if (data.phone) document.getElementById("AddressRequestInput_Phone").value = data.phone;

    const btn = document.getElementById("guestSaveButton");
    if (btn) btn.textContent = "Adresiniz kayıt edildi. ✔️";



    // ---------------------------------------------------





    try {
        const res = await fetch("/api/auth/is-authenticated", {
            method: "GET",
            cache: "no-cache"
        });

        const data = await res.json();
        const isLoggedIn = data.isAuthenticated === true;

        if (isLoggedIn) {
            setupLoggedUserFlow();
        } else {
            setupGuestFlow();
        }

    } catch (err) {
        console.error("Auth kontrolü sırasında hata:", err);
        // Fail-safe → guest gibi davran
        setupGuestFlow();
    }



/* ============================================================
   GUEST AKIŞI — LocalStorage ile çalışır
============================================================ */
function setupGuestFlow() {

    const saved = localStorage.getItem(LS_KEY);

    if (saved) {
        const data = JSON.parse(saved);
        fillSummaryCard(data);
        showSummaryCard();
        hideAddressForm();
    } else {
        showAddressForm();
        hideSummaryCard();
    }
}

/* ============================================================
   LOGGED AKIŞI — LocalStorage kullanılmaz
============================================================ */
function setupLoggedUserFlow() {

    // Eğer kullanıcı kayıtlı adres listesinden bir şey seçtiyse
    const radios = document.querySelectorAll(".address-radio");

    radios.forEach(radio => {
        radio.addEventListener("change", () => highlightSelectedAddress(radio));
    });

    // İlk yüklemede seçili adres varsa highlight yap
    const firstChecked = document.querySelector(".address-radio:checked");
    if (firstChecked) highlightSelectedAddress(firstChecked);
}


/* Highlight + Border göster */
function highlightSelectedAddress(radio) {

    // Tüm outline’ları resetle
    document.querySelectorAll(".selected-outline")
        .forEach(el => el.classList.add("hidden"));

    const parent = radio.closest(".address-item");
    const outline = parent.querySelector(".selected-outline");
    outline.classList.remove("hidden");
}




/* ============================================================
   SUMMARY CARD DOLDURMA (Hem logged hem guest)
============================================================ */
function fillSummaryCard(data) {

    const titleEl = document.getElementById("summaryTitle");
    const textEl = document.getElementById("summaryText");

    titleEl.textContent = data.title ?? "Adresim";

    if (data.summaryHtml) {
        textEl.innerHTML = data.summaryHtml;
        return;
    }

    // Guest formatı
    textEl.innerHTML = `
        ${data.address}, ${data.district}/${data.city} <br>
        <span class='font-medium'>${data.fullname}</span> – ${data.phone}
    `;
    }



    function showErrorToast(message) {
        const wrapper = document.getElementById("toastError");
        const box = document.getElementById("toastErrorBox");
        const msg = document.getElementById("toastErrorMessage");

        msg.textContent = message;

        wrapper.classList.remove("hidden");

        // animasyon
        setTimeout(() => {
            box.classList.remove("opacity-0", "scale-95");
            box.classList.add("opacity-100", "scale-100");
        }, 10);

        // kaybolma
        setTimeout(() => {
            box.classList.add("opacity-0", "scale-95");
            box.classList.remove("opacity-100");

            setTimeout(() => {
                wrapper.classList.add("hidden");
            }, 300);

        }, 2500);
    }






    function resetSubmitButton() {
        const btn = document.getElementById("submitButton");
        btn.disabled = false;
        btn.textContent = "Devam Et";
        btn.classList.remove("opacity-70", "cursor-not-allowed");
    }


















    /* ===========================================
       FORM SUBMIT (TEK DOĞRU FONKSİYON)
    =========================================== */
    function validateAndProcessAddressForm(event) {
        if (event) event.preventDefault();

        const email = document.getElementById("AddressRequestInput_Email").value.trim();
        const fullname = document.getElementById("AddressRequestInput_Fullname").value.trim();
        const title = document.getElementById("AddressRequestInput_Title").value.trim();

        const city = document.getElementById("citySelect").value;
        const district = document.getElementById("districtSelect").value;
        const neighborhood = document.getElementById("neighborhoodSelect").value;

        const address = document.getElementById("AddressRequestInput_Address").value.trim();
        const zipcode = document.getElementById("AddressRequestInput_Zipcode").value.trim();
        const phone = normalizePhone(document.getElementById("AddressRequestInput_Phone").value.trim());

        // Validation
        if (!email || !fullname || !city || !district || !neighborhood || !address || !zipcode || !phone) {
            showErrorToast("Lütfen tüm zorunlu alanları doldurun.");
            return false;
        }

        // Summary HTML
        const htmlSummary = `
        <span class='font-medium'>${fullname}</span><br/>
        ${city} <br/>
        ${district} / ${neighborhood} <br/>
        ${address ? `Adres: ${address}<br/>` : ""}
        PK: ${zipcode}<br/>
        Telefon: ${phone}
    `;

        document.getElementById("summaryTitle").textContent = title || "Adresim";
        document.getElementById("summaryText").innerHTML = htmlSummary;


        /* ============================================
           BUTON ANİMASYONLARI (2 SANİYELİK SÜREÇ)
        ============================================ */
        const btn = document.getElementById("submitButton");

        const addressSelectedCard = document.getElementById("addressSelectCard");

        // 1) İlk animasyon → Yükleniyor
        btn.disabled = true;
        btn.textContent = "Yükleniyor...";
        btn.classList.add("opacity-70", "cursor-not-allowed");

        // 2) 1.2 saniye sonra → Adres alınıyor
        setTimeout(() => {
            btn.textContent = "Adres alınıyor...";
        }, 1200);

        // 3) 2 saniye sonra → Form kapat & Summary aç
        setTimeout(() => {

            hideAddressForm();
            showSummaryCard();
            hideAddressSelect();

            window.scrollTo({
                top: 0,
                behavior: "smooth"
            });

            resetSubmitButton();

        }, 1500);

        return false;
    }





















/* ============================================================
   UI TOGGLES
============================================================ */

function showAddressForm() {
    document.getElementById("addressFormCard").classList.remove("hidden");
}

function hideAddressForm() {
    const formCard = document.getElementById("addressFormCard");

    // gerçek yüksekliği hesapla
    const fullHeight = formCard.scrollHeight + "px";
    formCard.style.setProperty("--full-height", fullHeight);

    // kapanma animasyonu hazırlığı
    formCard.classList.add("collapse-out");

    // animasyonu tetikle
    requestAnimationFrame(() => {
        formCard.classList.add("collapse-out-active");
    });

    // animasyon bittikten sonra tamamen gizle
    setTimeout(() => {
        formCard.classList.add("hidden");
        formCard.classList.remove("collapse-out", "collapse-out-active");
    }, 1300);
}



function showSummaryCard() {
    const card = document.getElementById("addressSummaryCard");

    card.classList.remove("hidden");

    // yüksekliğini hesapla
    const fullHeight = card.scrollHeight + "px";
    card.style.setProperty("--full-height", fullHeight);

    // açılma animasyonu hazırlığı
    card.classList.add("collapse-in");

    // animasyonu tetikle
    requestAnimationFrame(() => {
        card.classList.add("collapse-in-active");
    });

    // animasyon bittikten sonra class’ı temizle
    setTimeout(() => {
        card.classList.remove("collapse-in", "collapse-in-active");
    }, 1300);
}



function hideSummaryCard() {
    document.getElementById("addressSummaryCard").classList.add("hidden");
}

function hideAddressSelect() {
    document.getElementById("addressSelectCard")?.classList.add("hidden");
}







// ---------------------------------------------------















    /* ============================
   ADRES LOCALSTORAGE KONTROLÜ
============================ */
    const savedAddress = localStorage.getItem("morlido_address");

    if (savedAddress) {
        // LocalStorage'da adres varsa → FORM gizle, ÖZET göster
        const data = JSON.parse(savedAddress);

        document.getElementById("addressFormCard").classList.add("hidden");
        document.getElementById("addressSummaryCard").classList.remove("hidden");

        // Özet alanını doldur
        document.getElementById("summaryTitle").textContent = data.title ?? "Adresim";

        document.getElementById("summaryText").innerHTML = `
        ${data.address}, ${data.district}/${data.city} <br>
        <span class='font-medium'>${data.fullname}</span> – ${data.phone}
    `;

    } else {
        // LocalStorage yok → FORM açık, özet kapalı
        document.getElementById("addressFormCard").classList.remove("hidden");
        document.getElementById("addressSummaryCard").classList.add("hidden");
    }






    /* ============================
      ÖDEME BUTONUNU DİNAMİK YAP
    ============================ */
    const checkoutBtn = document.querySelector("[data-target-url]");
    if (checkoutBtn) {
        const url = new URL(window.location.href);
        let newUrl = "/sepet?step=payment";

        // Eğer kupon varsa → ekle
        const coupon = url.searchParams.get("coupon");
        if (coupon) {
            newUrl += `&coupon=${coupon}`;
        }

        // Eğer id varsa → koru
        const id = url.searchParams.get("id");
        if (id) {
            newUrl += `&id=${id}`;
        }

        checkoutBtn.href = newUrl;
        checkoutBtn.dataset.targetUrl = newUrl;
    }








/* ============================
    PAYMENT YENİLEME DESTEĞİ
============================== */

const params = new URLSearchParams(window.location.search);
const step = params.get("step");
const id = params.get("id");

if (step === "payment" && id) {

    // ✔ SAYFA YENİLENİNCE BUTONU GİZLE
const payBtn = document.getElementById("goToPaymentBtn");
if (payBtn) payBtn.classList.add("hidden");

document.getElementById("rightProductsArea").classList.add("hidden");
document.getElementById("rightPaymentArea").classList.add("hidden");
document.getElementById("paytrIframeWrapper").classList.remove("hidden");

const savedAddress = localStorage.getItem("morlido_address");
if (!savedAddress) {
    window.location.href = "/sepet";
return;
    }

const data = JSON.parse(savedAddress);

const response = await fetch("/api/payment/paytr/create-payment", {
    method: "POST",
headers: {"Content-Type": "application/json" },
body: JSON.stringify({
email: data.email,
userName: data.fullname,
userAddress: `${data.address} ${data.district}/${data.city}`,
userPhone: data.phone,
amount: 10.00,
basket: [["Ürün", "10.00", 1]],
noInstallment: 1,
maxInstallment: 0,
currency: "TL"
        })
    });

const result = await response.json();

if (result.status === "success") {
    document.getElementById("paytrIframeArea").innerHTML = `
            <iframe
                src="https://www.paytr.com/odeme/guvenli/${result.token}"
                style="width:100%;height:720px;border-radius:20px;border:0;box-shadow:0 0 20px rgba(0,0,0,.20)">
            </iframe>
        `;
    } else {
    alert("Ödeme ekranı yeniden oluşturulamadı.");
window.location.href = "/sepet";
    }
}

});
    /* DOMContentLoaded BİTTİ */



    // =======================================
    //  Teslimat Adresi kısmı
    // =======================================

function submitAddressForm() {

    // TC inputu login kullanıcıda yok → güvenli yakalama
    const tcInput = document.getElementById("tc");

    const data = {
        email: email.value.trim(),
        phone: phone.value.trim(),
        fullname: fullname.value.trim(),
        title: title.value.trim(),
        city: city.value.trim(),
        district: district.value.trim(),
        neighborhood: neighborhood.value.trim(),
        address: address.value.trim(),
        zipcode: zipcode.value.trim(),
        tc: tcInput ? tcInput.value.trim() : null,   // ✔ HATA ÇÖZÜLDÜ
    };

    if (!data.fullname || !data.phone || !data.address || !data.city || !data.district) {
        alert("Lütfen tüm zorunlu (*) alanları doldurun.");
        return;
    }

    localStorage.setItem(LS_KEY, JSON.stringify(data));

    addressFormCard.classList.add("hidden");
    addressSummaryCard.classList.remove("hidden");

    summaryTitle.textContent = data.title;
    summaryText.innerHTML =
        `${data.address}, ${data.district}/${data.city} <br>
        <span class='font-medium'>${data.fullname}</span> – ${data.phone}`;
}





function getQueryParam(name) {
    return new URL(window.location.href).searchParams.get(name);
}




function paymentIframeLoaded() {
    const btn = document.getElementById("goToPaymentBtn");
    const text = document.getElementById("goToPaymentText");
    const loader = document.getElementById("goToPaymentLoader");

    loader.classList.add("hidden");
    text.textContent = "Yönlendiriliyor";

    setTimeout(() => {
        btn.classList.add("hidden");
    }, 1500);
}










        /* GİFT / MODALS KODLARIN AYNI KALDI */
        function toggleGiftOptions() {
    const content = document.getElementById("giftContent");
        const arrow = document.getElementById("giftArrow");

        content.classList.toggle("hidden");
        arrow.textContent = content.classList.contains("hidden") ? "›" : "⌄";
}

        document.getElementById("giftSwitch").addEventListener("change", function () {
    const noteWrapper = document.getElementById("giftNoteWrapper");
        this.checked ? noteWrapper.classList.remove("hidden") : noteWrapper.classList.add("hidden");
});


        function openCouponModal() {
    const modal = document.getElementById("couponModal");
        const content = document.getElementById("couponModalContent");

        modal.classList.remove("hidden");
    setTimeout(() => {
            content.classList.remove("opacity-0", "scale-95");
    }, 10);
}

        function closeCouponModal() {
    const modal = document.getElementById("couponModal");
        const content = document.getElementById("couponModalContent");

        content.classList.add("opacity-0", "scale-95");

    setTimeout(() => {
            modal.classList.add("hidden");
    }, 200);
}


function openCouponModal() {
    const modal = document.getElementById("couponModal");
    const content = document.getElementById("couponModalContent");

    modal.classList.remove("hidden");

    setTimeout(() => {
        content.classList.remove("opacity-0", "scale-95");
    }, 10);
}


function closeCouponModal() {
    const modal = document.getElementById("couponModal");
    const content = document.getElementById("couponModalContent");

    content.classList.add("opacity-0", "scale-95");

    setTimeout(() => {
        modal.classList.add("hidden");
    }, 200);
}


async function applyCoupon() {
    const couponInput = document.getElementById("couponInput");
    const couponCode = couponInput.value.trim();
    const errorBox = document.getElementById("couponError");

    errorBox.classList.add("hidden");
    errorBox.innerHTML = "";

    if (!couponCode) {
        errorBox.innerHTML = "Lütfen bir kupon kodu girin.";
        errorBox.classList.remove("hidden");
        return;
    }

    const formData = new FormData();
    formData.append("couponCode", couponCode);

    try {
        const response = await fetch("/sepet?handler=ApplyCoupon", {
            method: "POST",
            body: formData,
            // Razor Pages için RequestVerificationToken gerekiyorsa buraya eklenebilir
        });

        const result = await response.json();

        if (!result.success) {
            errorBox.innerHTML = result.message;
            errorBox.classList.remove("hidden");
            return;
        }

        // 🟢 KUPON BAŞARIYLA UYGULANDI - POPUP GÖSTER
        Swal.fire({
            title: 'Kupon Uygulandı!',
            text: result.message || 'İndirim tutarı sepetine yansıtıldı.',
            icon: 'success',
            confirmButtonText: 'Harika!',
            confirmButtonColor: '#8B733B', // Altın/Vizon marka rengin
            timer: 2000, // 2 saniye sonra otomatik kapanır
            timerProgressBar: true
        }).then(() => {
            // 🟡 Popup kapandıktan sonra yönlendirme yap
            closeCouponModal();

            const url = new URL(window.location.href);
            url.searchParams.set("coupon", couponCode);

            // 🟩 Yeni URL'e yönlendir
            window.location.href = url.toString();
        });

    } catch (error) {
        console.error("Hata:", error);
        errorBox.innerHTML = "Bir sorun oluştu, lütfen tekrar deneyin.";
        errorBox.classList.remove("hidden");
    }
}



// ======================================================
//  BAŞARI KUTUSU
// ======================================================

function showCouponSuccess(discount) {
    const area = document.getElementById("couponSuccessArea");
    area.classList.remove("hidden");

    area.innerHTML = `
        <div class="mt-3 bg-emerald-50 border border-emerald-200 text-emerald-700 text-sm px-4 py-2 rounded-xl">
            🎉 Kupon uygulandı! <strong>${discount.toLocaleString("tr-TR")} TL</strong> indirim kazandınız.
        </div>
    `;
}

























async function openCheckoutModal(anchor) {

    // ⭐ double click guard
    if (anchor.classList.contains("loading")) return;

    // ⭐ loading ver
    anchor.classList.add("loading");

    const targetUrl = anchor.dataset.targetUrl;

    try {
        const res = await fetch("/api/auth/is-authenticated", { cache: "no-cache" });
        const data = await res.json();

        // ✔ Login kullanıcı → redirect
        if (data.isAuthenticated === true) {

            const currentUrl = new URL(window.location.href);
            const coupon = currentUrl.searchParams.get("coupon");

            let goUrl = targetUrl;

            if (coupon) {
                goUrl += (goUrl.includes("?") ? "&" : "?") + "coupon=" + coupon;
            }

            // ⭐ redirect delay
            setTimeout(() => {
                window.location.href = goUrl;
            }, 1000);

            return;
        }

        // ❗ Guest → loading göster → sonra modal aç
        setTimeout(() => {

            anchor.classList.remove("loading");

            const modal = new bootstrap.Modal(document.getElementById("loginRequiredModal"));
            modal.show();

        }, 1200);

    } catch (error) {

        console.error("Auth kontrolü hatası:", error);

        // hata durumunda da aynı UX
        setTimeout(() => {

            anchor.classList.remove("loading");

            const modal = new bootstrap.Modal(document.getElementById("loginRequiredModal"));
            modal.show();

        }, 1200);
    }
}




async function loginAndContinueCart() {

    const email = document.getElementById("loginEmail").value.trim();
    const password = document.getElementById("loginPassword").value.trim();
    const errorBox = document.getElementById("loginError");

    errorBox.style.display = "none";
    errorBox.innerHTML = "";

    if (!email || !password) {
        errorBox.style.display = "block";
        errorBox.innerHTML = "Lütfen e-posta ve şifrenizi giriniz.";
        return;
    }

    const loginResponse = await fetch("/api/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password, rememberMe: true })
    });

    const loginData = await loginResponse.json();

    if (!loginData.isSuccess) {
        errorBox.style.display = "block";
        errorBox.innerHTML = loginData.message || "Giriş işlemi başarısız.";
        return;
    }

    const modalInstance = bootstrap.Modal.getInstance(document.getElementById("loginRequiredModal"));
    if (modalInstance) modalInstance.hide();

    // 🔥 URL’de kupon var mı?
    const currentUrl = new URL(window.location.href);
    const coupon = currentUrl.searchParams.get("coupon");

    // 🔥 Gideceğimiz URL’i oluştur
    let goUrl = "/sepet?step=payment";
    if (coupon) goUrl += `&coupon=${coupon}`;


    if (window.tempGuestCartItem) {

        const body = {
            productId: window.tempGuestCartItem.productId,
            optionId: window.tempGuestCartItem.optionId,
            quantity: window.tempGuestCartItem.quantity
        };

        const addCartRes = await fetch("/api/basketmanager/product/add-basket", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(body)
        });

        if (addCartRes.ok) {
            const toastEl = document.getElementById("addToCartToast");
            const toast = new bootstrap.Toast(toastEl);
            toast.show();

            setTimeout(() => window.location.href = goUrl, 1300);

            window.tempGuestCartItem = null;
            return;
        }

        window.tempGuestCartItem = null;
    }

    // 🔥 Kuponu koruyarak ödeme adımına git
    window.location.href = goUrl;
}


// Enter ile login tetikleme (Hata almaman için null check ile)
const loginEmailInput = document.getElementById("loginEmail");
if (loginEmailInput) {
    loginEmailInput.addEventListener("keyup", function (event) {
        if (event.key === "Enter") loginAndContinueCart();
    });
}

const loginPasswordInput = document.getElementById("loginPassword");
if (loginPasswordInput) {
    loginPasswordInput.addEventListener("keyup", function (event) {
        if (event.key === "Enter") loginAndContinueCart();
    });
}





























/* =====================
   NAVBAR SEPET ADETİ
===================== */
async function loadCartCount() {
    try {
        const response = await fetch("/api/navbarcount/count");
        const data = await response.json();

        document.getElementById("cart-count").textContent = data.cartItemCount ?? 0;
    }
    catch (err) {
        console.error("Sepet adeti alınamadı:", err);
    }
}

// Sayfa açılınca çalıştır
loadCartCount();


/* =====================
   MODAL AÇ
===================== */
function openClearCartModal() {
    const modal = document.getElementById("clearCartModal");
    const content = document.getElementById("clearCartModalContent");

    modal.classList.remove("hidden");

    // animasyon
    setTimeout(() => {
        content.classList.remove("scale-95", "opacity-0");
        content.classList.add("scale-100", "opacity-100");
    }, 10);
}

/* =====================
   MODAL KAPAT
===================== */
function closeClearCartModal() {
    const modal = document.getElementById("clearCartModal");
    const content = document.getElementById("clearCartModalContent");

    content.classList.add("scale-95", "opacity-0");

    setTimeout(() => {
        modal.classList.add("hidden");
    }, 150);
}


/* =====================
   TEMİZLEME ONAYLANDI
===================== */
async function confirmClearCart() {
    try {
        const res = await fetch("/api/cart/clear", {
            method: "DELETE"
        });

        const data = await res.json();

        if (res.ok) {

            // modal kapat
            closeClearCartModal();

            // sayfayı yenile
            location.reload();
        }
        else {
            alert(data.errorMessage || "Bir hata oluştu.");
        }
    }
    catch (err) {
        console.error("Hata:", err);
    }
}




















async function removeItem(id) {
    const row = document.getElementById(`cart-item-${id}`);
    if (!row) return;

    // İlk etap: biraz opaklık azalt
    row.style.opacity = "0.6";

    try {
        const response = await fetch(`/api/CartItem/remove/${id}`, {
            method: "DELETE"
        });

        const result = await response.json();

        if (result.isSuccess) {

            // 🎬 Efekt: yavaşça kaybol & küçül
            row.style.transition = "opacity 0.25s ease, height 0.25s ease, margin 0.25s ease, padding 0.25s ease";
            row.style.opacity = "0";
            row.style.height = "0";
            row.style.margin = "0";
            row.style.padding = "0";

            // DOM'dan tamamen sil
            setTimeout(() => row.remove(), 250);



            // 400ms sonra sayfayı yenile (efekt görünsün diye)
            setTimeout(() => location.reload(), 400);

        } else {
            row.style.opacity = "1";
            alert("Ürün silinemedi!");
        }
    } catch (err) {
        console.error(err);
        row.style.opacity = "1";
        alert("Bir hata oluştu!");
    }
}













async function increase(id, qty) {
    const newQty = qty + 1;
    await updateQuantity(id, newQty);
}

async function decrease(id, qty) {
    // 1'e düşerse direkt silme yap
    if (qty <= 1) {
        removeItem(id);
        return;
    }

    const newQty = qty - 1;
    await updateQuantity(id, newQty);
}

async function updateQuantity(id, quantity) {
    try {
        const response = await fetch("/api/CartItem/update", {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                cartItemId: id,
                quantity: quantity
            })
        });

        const result = await response.json();

        if (result.isSuccess) {
            const qtyEl = document.getElementById(`qty-${id}`);

            // Animasyon
            qtyEl.style.transition = "transform .15s ease";
            qtyEl.style.transform = "scale(1.25)";
            setTimeout(() => qtyEl.style.transform = "scale(1)", 150);

            // Yeni qty yaz
            qtyEl.textContent = quantity;

            // Butonları güncellemek için sayfayı ufak bir gecikme ile yenile
            setTimeout(() => location.reload(), 250);
        }
    }
    catch (err) {
        console.error(err);
        alert("Bir hata oluştu!");
    }
}





const offerSlider = document.getElementById("offerSlider");

document.getElementById("offerNext")?.addEventListener("click", () => {
    offerSlider.scrollBy({ left: 260, behavior: "smooth" });
});

document.getElementById("offerPrev")?.addEventListener("click", () => {
    offerSlider.scrollBy({ left: -260, behavior: "smooth" });
});







function setCheckoutRedirect(el) {

    // ⭐ loading state ver
    el.classList.add("loading");

    // ⭐ href yerine data-url al
    const baseHref = el.dataset.url;

    // Şu anki URL'deki kuponu al
    const url = new URL(window.location.href);
    const coupon = url.searchParams.get("coupon");

    let goUrl = baseHref;

    if (coupon) {
        if (goUrl.includes("?")) {
            goUrl += `&coupon=${coupon}`;
        } else {
            goUrl += `?coupon=${coupon}`;
        }
    }

    // ⭐ 1.2 sn bekle → redirect
    setTimeout(() => {
        window.location.href = goUrl;
    }, 1200);
}




async function addToCart(button = null, productId, categoryId) {

    let originalHTML = null;
    if (button) {
        originalHTML = button.innerHTML;
        button.disabled = true;
        button.innerHTML = `<span class="spinner-border spinner-border-sm me-2"></span> Ekleniyor...`;
    }

    const catId = parseInt(categoryId);
    const isTekstil = (catId === 1);

    let optionId = null;

    // Eğer tekstil ise beden zorunlu
    if (isTekstil) {
        const sizeSelect = document.getElementById("sizeSelect");

        if (!sizeSelect || !sizeSelect.value) {

            console.warn("Ölçü seçilmemiş → otomatik en ucuz opsiyon bulunuyor…");

            // OTOMATİK EN UCUZ FİYAT FALLBACK
            optionId = await getCheapestOption(productId);

            if (!optionId) {
                alert("Bu ürün için uygun bir ölçü bulunamadı!");
                resetButton(button, originalHTML);
                return;
            }

            console.log("Otomatik seçilen option:", optionId);

        } else {
            optionId = parseInt(sizeSelect.value);
        }
    }

    const quantity = document.getElementById("quantity")
        ? parseInt(document.getElementById("quantity").value)
        : 1;

    const body = {
        productId,
        optionId,
        quantity
    };

    fetch("/api/basketmanager/product/add-basket", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body)
    })
        .then(async res => {
            const ct = res.headers.get("content-type") || "";
            const data = ct.includes("application/json") ? await res.json() : {};

            if (!res.ok) throw new Error(data.message || "Sepete eklenirken hata oluştu.");

            const toastEl = document.getElementById("addToCartToast");
            if (toastEl) new bootstrap.Toast(toastEl).show();

            if (button) {
                button.innerHTML = `<i class="fas fa-check me-2"></i> Sepete Eklendi!`;
                button.style.backgroundColor = "#28a745";
            }

            if (typeof updateNavbarCounts === "function") updateNavbarCounts();

            if ('scrollRestoration' in history) {
                history.scrollRestoration = 'manual';
            }

            resetButton(button, originalHTML);

            setTimeout(() => {
                location.reload();
            }, 1300);


        }).catch(err => {
            alert(err.message || "Beklenmeyen bir hata oluştu.");
            resetButton(button, originalHTML);
        });
}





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



function resetButton(button, originalHTML) {
    if (!button) return;
    button.disabled = false;
    button.innerHTML = originalHTML;
}






function selectAddressAndContinue() {
    const loader = document.getElementById("addressSelectLoader");
    loader.classList.remove("hidden");

    setTimeout(() => {
        document.getElementById("addressSelectCard").classList.add("hidden");
        document.getElementById("addressSummaryCard").classList.remove("hidden");
    }, 600);
}

function showNewAddressForm() {
    document.getElementById("addressSelectCard").classList.add("hidden");
    document.getElementById("addressFormCard").classList.remove("hidden");
}















function normalizePhone(phone) {
    if (!phone) return "";

    // Sadece rakamları al
    let digits = phone.replace(/\D/g, "");

    // Eğer +90 ile başlıyorsa → kaldır
    if (digits.startsWith("90") && digits.length > 10) {
        digits = digits.substring(2);
    }

    // Eğer 0 ile başlıyorsa → kaldır
    if (digits.startsWith("0") && digits.length > 10) {
        digits = digits.substring(1);
    }

    // Son durumda 10 haneliyse sorun yok
    return digits;
}




function goBackToAddressList() {
    document.getElementById("addressSelectCard").classList.remove("hidden");
    document.getElementById("addressFormCard").classList.remove("hidden");
    document.getElementById("addressSummaryCard").classList.add("hidden");
}


function cancelSelectedAddress() {

    // 1) Seçili radio'yu temizle
    const selectedRadio = document.querySelector(".address-radio:checked");
    if (selectedRadio) {
        selectedRadio.checked = false;
    }

    // 2) Form inputlarını temizle
    const form = document.getElementById("addressForm");
    if (form) {
        form.reset();
    }

    // 3) Dropdownları manuel sıfırla
    const citySelect = document.getElementById("citySelect");
    const districtSelect = document.getElementById("districtSelect");
    const neighborhoodSelect = document.getElementById("neighborhoodSelect");

    if (citySelect) citySelect.selectedIndex = 0;

    if (districtSelect) {
        districtSelect.innerHTML = `<option value="">İlçe Seçiniz</option>`;
        districtSelect.disabled = true;
    }

    if (neighborhoodSelect) {
        neighborhoodSelect.innerHTML = `<option value="">Mahalle Seçiniz</option>`;
        neighborhoodSelect.disabled = true;
    }

    // 4) Summary kartını kapat
    document.getElementById("addressSummaryCard").classList.add("hidden");

    // 5) Adres seçme & form alanını geri aç
    document.getElementById("addressSelectCard").classList.remove("hidden");
    document.getElementById("addressFormCard").classList.remove("hidden");
}







async function selectAddressAndContinue() {

    const selected = document.querySelector(".address-radio:checked");

    if (!selected) {
        const toastEl = document.getElementById('addressWarningToast');
        const toast = new bootstrap.Toast(toastEl);
        toast.show();
        return;
    }


    const addressId = selected.value;
    const loader = document.getElementById("addressSelectLoader");
    loader.classList.remove("hidden");

    try {

        const res = await fetch(`/api/UserAddress/${addressId}`);
        const result = await res.json();

        if (!result.isSuccess || !result.data) {
            alert("Adres bilgisi getirilemedi.");
            loader.classList.add("hidden");
            return;
        }

        const addr = result.data;

        // INPUTLAR
        document.getElementById("AddressRequestInput_Email").value = addr.email ?? "";
        document.getElementById("AddressRequestInput_Fullname").value = addr.receiverName ?? "";
        document.getElementById("AddressRequestInput_Title").value = addr.title ?? "";

        document.getElementById("AddressRequestInput_Address").value = addr.fullAddress ?? "";
        document.getElementById("AddressRequestInput_Zipcode").value = addr.zipCode ?? "";
        document.getElementById("AddressRequestInput_Phone").value = normalizePhone(addr.phoneNumber);

        /* =========================================
           ADRES SELECT FLOW (KRİTİK KISIM)
        ========================================= */

        // 1) City seç
        citySelect.value = addr.city ?? "";
        citySelect.dispatchEvent(new Event("change"));

        // 2) District seç (liste dolması için küçük delay)
        setTimeout(() => {

            districtSelect.value = addr.district ?? "";
            districtSelect.dispatchEvent(new Event("change"));

            // 3) Neighborhood seç
            setTimeout(() => {
                neighborhoodSelect.value = addr.neighborhood ?? addr.Neighborhood ?? "";
            }, 100);

        }, 100);

        /* ========================================= */

        const htmlSummary = `
            <span class='font-medium'>${addr.receiverName}</span> <br />
            ${addr.city} <br />
            ${addr.district} / ${addr.neighborhood ?? addr.Neighborhood ?? ""} <br />
            ${addr.fullAddress ? `Adres: ${addr.fullAddress}<br />` : ""}
            Telefon: ${addr.phoneNumber}
        `;

        document.getElementById("summaryTitle").textContent = addr.title;
        document.getElementById("summaryText").innerHTML = htmlSummary;

        setTimeout(() => {
            document.getElementById("addressSelectCard").classList.add("hidden");
            document.getElementById("addressFormCard").classList.add("hidden");
            document.getElementById("addressSummaryCard").classList.remove("hidden");
            loader.classList.add("hidden");
        }, 400);

    } catch (err) {
        console.error("Adres getirilemedi:", err);
        alert("Adres yüklenirken bir hata oluştu.");
        loader.classList.add("hidden");
    }
}



function goBackToAddressList() {
    document.getElementById("addressSelectCard").classList.remove("hidden");
    document.getElementById("addressFormCard").classList.remove("hidden");
    document.getElementById("addressSummaryCard").classList.add("hidden");
}


function getCookie(name) {
    const value = `; ${document.cookie}`;
    const parts = value.split(`; ${name}=`);
    if (parts.length === 2) return parts.pop().split(';').shift();
    return null;
}






function validateTc() {
    const tcInput = document.getElementById("tc");
    const tcError = document.getElementById("tcError");
    const value = tcInput.value.trim();

    // Sadece rakam izin ver
    tcInput.value = value.replace(/[^0-9]/g, '');

    // 11 hane zorunlu
    if (tcInput.value.length !== 11) {
        tcInput.classList.remove("border-green-500");
        tcInput.classList.add("border-red-500");
        tcError.classList.remove("hidden");
        return;
    }

    // Doğruysa
    tcInput.classList.remove("border-red-500");
    tcInput.classList.add("border-green-500");
    tcError.classList.add("hidden");
}




function resetAddressFormAndGoBack() {

    /* =========================
       1) SADECE TEXT INPUTLARI TEMİZLE
    ========================= */

    const inputIds = [
        "AddressRequestInput_Email",
        "AddressRequestInput_Fullname",
        "AddressRequestInput_Title",
        "AddressRequestInput_Address",
        "AddressRequestInput_Zipcode",
        "AddressRequestInput_Phone"
    ];

    inputIds.forEach(id => {
        const el = document.getElementById(id);
        if (el) el.value = "";
    });

    // TC (login değilse)
    const tcEl = document.getElementById("AddressRequestInput_Tc");
    if (tcEl) tcEl.value = "";

    /* =========================
       2) ADDRESS SELECT FLOW'U RESTORE ET
       (SIFIRLAMA YOK!)
    ========================= */

    restoreAddressSelectFlow();

    /* =========================
       3) UI EKRAN GEÇİŞLERİ
    ========================= */

    document.getElementById("addressSummaryCard")?.classList.add("hidden");
    document.getElementById("addressFormCard")?.classList.remove("hidden");

    const listCard = document.getElementById("addressSelectCard");
    if (listCard) listCard.classList.remove("hidden");

    /* =========================
       4) SEÇİLİ ADRES RADIO TEMİZLE
    ========================= */

    const selected = document.querySelector(".address-radio:checked");
    if (selected) selected.checked = false;
}




function restoreAddressSelectFlow() {

    if (!window.addressState) return;

    const citySelect = document.getElementById("citySelect");
    const districtSelect = document.getElementById("districtSelect");
    const neighborhoodSelect = document.getElementById("neighborhoodSelect");

    // City restore
    if (addressState.city) {
        citySelect.value = addressState.city;
        enableDistrictByCity(addressState.city);
    }

    // District restore
    if (addressState.district) {
        districtSelect.value = addressState.district;
        enableNeighborhoodByDistrict(addressState.district);
    }

    // Neighborhood restore
    if (addressState.neighborhood) {
        neighborhoodSelect.value = addressState.neighborhood;
    }
}









async function redirectToPayment() {

    // =============================
    // 1) URL PARAMETRELERİ (QUICK BUY KONTROLÜ) VE GUID
    // =============================
    const urlParams = new URLSearchParams(window.location.search);
    const guid = self.crypto.randomUUID();
    const coupon = urlParams.get("coupon");

    const isQuickBuy = urlParams.get("isQuickBuy") === "true" || urlParams.get("IsQuickBuy") === "true";
    const quickBuyProductId = parseInt(urlParams.get("quickBuyProductId") || urlParams.get("QuickBuyProductId")) || null;
    const quickBuyQuantity = parseInt(urlParams.get("quickBuyQuantity") || urlParams.get("QuickBuyQuantity")) || 1;
    const quickBuyAttributeId = parseInt(urlParams.get("quickBuyAttributeId") || urlParams.get("QuickBuyAttributeId")) || null;


    // =============================
    // 2) UI – Yükleniyor durumu
    // =============================
    const btn = document.getElementById("goToPaymentBtn");
    const text = document.getElementById("goToPaymentText");
    const loader = document.getElementById("goToPaymentLoader");

    if (btn) {
        btn.disabled = true;
        btn.classList.add("opacity-70", "cursor-not-allowed");
    }
    if (text) text.textContent = "Güvenli Ödeme Başlatıldı...";
    if (loader) loader.classList.remove("hidden");

    try {
        // =============================
        // 3) ADRESİ FORM INPUTLARINDAN GETİR
        // =============================
        const address = {
            email: document.getElementById("AddressRequestInput_Email")?.value.trim() || "",
            fullname: document.getElementById("AddressRequestInput_Fullname")?.value.trim() || "",
            title: document.getElementById("AddressRequestInput_Title")?.value.trim() || "",

            city: document.getElementById("citySelect")?.value.trim() || "",
            district: document.getElementById("districtSelect")?.value.trim() || "",
            neighborhood: document.getElementById("neighborhoodSelect")?.value.trim() || "",

            address: document.getElementById("AddressRequestInput_Address")?.value.trim() || "",
            zipcode: document.getElementById("AddressRequestInput_Zipcode")?.value.trim() || "",
            phone: document.getElementById("AddressRequestInput_Phone")?.value.trim() || ""
        };

        if (!address.email || !address.fullname || !address.city ||
            !address.district || !address.neighborhood || !address.address ||
            !address.phone) {
            throw new Error("Lütfen teslimat adresi bilgilerinizi eksiksiz doldurun.");
        }

        // =============================
        // 4) CART SUMMARY VE FİYAT HESAPLAMA
        // =============================
        let finalTotal = 0;
        let basket = [];
        let couponCode = null;

        if (isQuickBuy) {
            // YENİ VE KESİN ÇÖZÜM: Fiyatı HTML elementlerinden değil, doğrudan C#'ın bastığı değişkenden alıyoruz!
            if (typeof window.ServerSideTotal !== 'undefined') {
                finalTotal = parseFloat(window.ServerSideTotal);
            }

            // Güvenlik kontrolü
            if (isNaN(finalTotal) || finalTotal <= 0) {
                console.error("C#'tan gelen tutar okunamadı! window.ServerSideTotal:", window.ServerSideTotal);
                throw new Error("Sepet tutarı hesaplanamadı. Lütfen sayfayı yenileyin.");
            }

            let unitPriceStr = (finalTotal / quickBuyQuantity).toFixed(2).toString();
            basket = [
                ["Hemen Satin Al Urunu", unitPriceStr, quickBuyQuantity]
            ];

        } else {
            const summaryUrl = coupon ? `/api/cart/summary?coupon=${coupon}` : `/api/cart/summary`;
            const summaryRes = await fetch(summaryUrl);

            if (!summaryRes.ok) throw new Error("Sepet bilgileri alınamadı.");

            let cartSummary = await summaryRes.json();
            if (typeof cartSummary === "string") cartSummary = JSON.parse(cartSummary);

            finalTotal = cartSummary.total;
            couponCode = cartSummary.couponCode;

            if (cartSummary.hasCoupon && cartSummary.couponCode) {
                const couponRes = await fetch(`/api/coupon/check?code=${cartSummary.couponCode}`);
                const couponResult = await couponRes.json();

                if (!couponResult.isSuccess) throw new Error("Sepetinize uygulanan kupon geçersiz.");

                finalTotal -= couponResult.discountAmount ?? 0;
                if (finalTotal < 0) finalTotal = 0;
            }

            // DÜZELTME: PayTR sepet isimlerinde özel karakter olmamasına özen göster
            basket = cartSummary.items.map(p => {
                let safeName = p.name ? p.name.replace(/"/g, '').replace(/'/g, '').replace(/\\/g, '') : "Urun";
                let safePrice = Number(p.unitPrice).toFixed(2).toString();
                return [safeName, safePrice, p.quantity];
            });
        }


        // =============================
        // 5) SHIPPING INFO HAZIRLA
        // =============================
        const shippingInfo = {
            firstName: address.fullname.split(" ")[0],
            lastName: address.fullname.split(" ").slice(1).join(" ") || " ", // Soyadı boş olamaz
            country: "Türkiye",
            addressHeaderName: address.title || "Ev",
            addressFullName: `${address.address} ${address.district}/${address.city}`,
            city: address.city,
            state: address.district,
            neighborhood: address.neighborhood,
            zipCode: address.zipcode || "00000",
            phone: address.phone,
            email: address.email,
            paymentMethod: "PayTR",
            identityNumber: null
        };

        function getCookie(name) {
            const value = `; ${document.cookie}`;
            const parts = value.split(`; ${name}=`);
            if (parts.length === 2) {
                return parts.pop().split(';').shift();
            }
            return null;
        }

        const requestPaymentData = {
            shippingInfo: shippingInfo,
            totalAmount: finalTotal,
            sessionId: getCookie("Morlido_Cart_SessionID") || null,
            couponCode: couponCode,
            isQuickBuy: isQuickBuy
        };

        if (isQuickBuy) {
            requestPaymentData.productId = quickBuyProductId;
            requestPaymentData.quantity = quickBuyQuantity;
            requestPaymentData.productAttributeOptionId = quickBuyAttributeId;
        }

        // =============================
        // 6) PAYTR İSTEĞİNİ AT
        // =============================
        const payRes = await fetch("/api/payment/paytr/create-payment", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                email: address.email,
                userName: address.fullname,
                userAddress: `${address.address} ${address.district}/${address.city}`,
                userPhone: address.phone,
                amount: finalTotal, // Backend bunu 100 ile çarpacak
                basket: JSON.stringify(basket), // Array'i string olarak gönderiyoruz (Backend Base64'e çevirecek)
                noInstallment: 1,
                maxInstallment: 0,
                currency: "TL",
                paymentData: requestPaymentData
            })
        });

        // EĞER SUNUCU 500 VEYA 400 DÖNDÜYSE BURADA YAKALA
        if (!payRes.ok) {
            const errorText = await payRes.text();
            console.error("Backend Hatası:", errorText);
            throw new Error("Ödeme altyapısına bağlanırken sunucu hatası oluştu.");
        }

        let result = await payRes.json();
        if (typeof result === "string") result = JSON.parse(result);

        const token = result.token || result.paytr?.token || result.data?.paymentForm?.ptr_url?.split("/").pop();

        // Eğer PayTR'den gelen status "failed" ise
        if (result.paytr && result.paytr.status === "failed") {
            console.error("PayTR Hatası:", result);
            throw new Error("PayTR Hatası: " + (result.paytr.reason || "Bilinmeyen hata"));
        }

        if (!token) throw new Error("Ödeme altyapısından token alınamadı.");


        // =============================
        // 7) UI GÜNCELLEMESİ & MODAL
        // =============================
        document.getElementById("rightProductsArea")?.classList.add("hidden");
        document.getElementById("rightPaymentArea")?.classList.add("hidden");
        document.getElementById("mainCheckoutWrapper")?.classList.add("hidden");

        const paytrModal = document.getElementById("paytrModal");
        const paytrContainer = document.getElementById("paytrContainer");
        const paytrIframeArea = document.getElementById("paytrIframeArea");

        if (paytrModal && paytrContainer && paytrIframeArea) {
            paytrModal.classList.remove("hidden");
            document.body.style.overflow = 'hidden';

            document.getElementById('paytrSkeleton')?.classList.remove('hidden');

            paytrIframeArea.innerHTML = `
                <iframe
                    src="https://www.paytr.com/odeme/guvenli/${token}"
                    id="paytriframe"
                    onload="document.getElementById('paytrSkeleton')?.classList.add('hidden')"
                    style="width:100%; height:100%; min-height:550px; border:0;"
                    scrolling="yes">
                </iframe>
            `;

            setTimeout(() => {
                paytrContainer.classList.remove("translate-y-full");
            }, 50);

        } else {
            document.getElementById("paytrIframeWrapper")?.classList.remove("hidden");
            const oldIframeArea = document.getElementById("paytrIframeArea");
            if (oldIframeArea) {
                oldIframeArea.innerHTML = `
                    <iframe
                        src="https://www.paytr.com/odeme/guvenli/${token}"
                        style="width:100%; height:720px; border-radius:20px; border:0; box-shadow:0 0 20px rgba(0,0,0,.20)">
                    </iframe>
                `;
            }
            window.scrollTo({ top: 0, behavior: "smooth" });
        }

        // =============================
        // 8) URL GÜNCELLE
        // =============================
        let newUrl = `/sepet?step=payment&id=${guid}`;
        if (coupon) newUrl += `&coupon=${coupon}`;
        window.history.replaceState({}, "", newUrl);

    } catch (err) {
        console.error("Ödeme Başlatma Hatası:", err);

        const errorBox = document.getElementById("toastErrorMessage");
        const errorToast = document.getElementById("toastErrorBox");

        if (errorBox && errorToast) {
            errorBox.textContent = err.message || "Ödeme başlatılırken beklenmeyen bir hata oluştu.";
            document.getElementById("toastError")?.classList.remove("hidden");
            errorToast.classList.remove("opacity-0", "scale-95");

            setTimeout(() => {
                errorToast.classList.add("opacity-0", "scale-95");
                setTimeout(() => document.getElementById("toastError")?.classList.add("hidden"), 300);
            }, 4000);
        } else {
            alert(err.message || "Ödeme başlatılamadı.");
        }

        if (btn) {
            btn.disabled = false;
            btn.classList.remove("opacity-70", "cursor-not-allowed");
        }
        if (loader) loader.classList.add("hidden");
        if (text) text.textContent = "Ödemeye Git";
    }
}

// PayTR iframe yüksekliğini dinleyen EventListener (Sayfada sadece bir kez tanımlanmalı)
window.addEventListener("message", function (event) {
    if (event.origin !== "https://www.paytr.com") return;

    if (event.data && event.data.type === 'paytr_iframe_height') {
        const iframeArea = document.getElementById('paytrIframeArea');
        if (iframeArea) {
            iframeArea.style.height = (event.data.height + 20) + 'px';
        }
    }
});



// Modalı Kapatma Fonksiyonu (Eski kodunuzda yoksa bunu ekleyin)
function closePaytrModal() {
    const modal = document.getElementById('paytrModal');
    const container = document.getElementById('paytrContainer');

    if (modal && container) {
        // 1. Modalı aşağı kaydır (Kapanma animasyonu tetiklenir)
        container.classList.add('translate-y-full');

        // 2. Animasyonun bitmesi için kısa bir süre bekle (400ms)
        setTimeout(() => {
            // Modalı gizle ve arka plan kilidini aç
            modal.classList.add('hidden');
            document.body.style.overflow = '';

            // 3. Sayfayı tertemiz bir şekilde ödeme adımına yönlendir
            window.location.href = '/sepet?step=payment';

        }, 400);
    } else {
        // Eğer modal bulunamazsa doğrudan yönlendir (Güvenlik önlemi)
        window.location.href = '/sepet?step=payment';
    }
}