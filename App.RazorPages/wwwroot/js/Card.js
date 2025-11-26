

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

    // Forma bas
    document.getElementById("AddressRequestInput_Email").value = data.email ?? "";
    document.getElementById("AddressRequestInput_Fullname").value = data.fullname ?? "";
    document.getElementById("AddressRequestInput_Title").value = data.title ?? "";
    document.getElementById("AddressRequestInput_City").value = data.city ?? "";
    document.getElementById("AddressRequestInput_District").value = data.district ?? "";
    document.getElementById("AddressRequestInput_Neighborhood").value = data.neighborhood ?? "";
    document.getElementById("AddressRequestInput_Address").value = data.address ?? "";
    document.getElementById("AddressRequestInput_Zipcode").value = data.zipcode ?? "";
    document.getElementById("AddressRequestInput_Phone").value = data.phone ?? "";

    // UI feedback
    btnText.textContent = "Adres getirildi ✔️";
    setTimeout(() => btnText.textContent = "Kayıtlı Adresimi Getir", 2000);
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
        city: document.getElementById("AddressRequestInput_City").value.trim(),
        district: document.getElementById("AddressRequestInput_District").value.trim(),
        neighborhood: document.getElementById("AddressRequestInput_Neighborhood").value.trim(),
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
    if (data.city) document.getElementById("AddressRequestInput_City").value = data.city;
    if (data.district) document.getElementById("AddressRequestInput_District").value = data.district;
    if (data.neighborhood) document.getElementById("AddressRequestInput_Neighborhood").value = data.neighborhood;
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
        const city = document.getElementById("AddressRequestInput_City").value.trim();
        const district = document.getElementById("AddressRequestInput_District").value.trim();
        const neighborhood = document.getElementById("AddressRequestInput_Neighborhood").value.trim();
        const address = document.getElementById("AddressRequestInput_Address").value.trim();
        const zipcode = document.getElementById("AddressRequestInput_Zipcode").value.trim();
        const phone = normalizePhone(
            document.getElementById("AddressRequestInput_Phone").value.trim()
        );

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


async function redirectToPayment() {

    // =============================
    // 1) GUID üret
    // =============================
    const guid = self.crypto.randomUUID();
    const coupon = getQueryParam("coupon");

    console.log("Ödeme GUID:", guid);

    // =============================
    // 2) UI – Yükleniyor durumu
    // =============================
    const btn = document.getElementById("goToPaymentBtn");
    const text = document.getElementById("goToPaymentText");
    const loader = document.getElementById("goToPaymentLoader");

    btn.disabled = true;
    btn.classList.add("opacity-70", "cursor-not-allowed");
    text.textContent = "Güvenli Ödeme Başlatıldı...";
    loader.classList.remove("hidden");

    try {

        // =============================
        // 3) ADRESİ FORM INPUTLARINDAN GETİR
        // =============================
        const address = {
            email: document.getElementById("AddressRequestInput_Email").value.trim(),
            fullname: document.getElementById("AddressRequestInput_Fullname").value.trim(),
            title: document.getElementById("AddressRequestInput_Title").value.trim(),
            city: document.getElementById("AddressRequestInput_City").value.trim(),
            district: document.getElementById("AddressRequestInput_District").value.trim(),
            neighborhood: document.getElementById("AddressRequestInput_Neighborhood").value.trim(),
            address: document.getElementById("AddressRequestInput_Address").value.trim(),
            zipcode: document.getElementById("AddressRequestInput_Zipcode").value.trim(),
            phone: normalizePhone(
                document.getElementById("AddressRequestInput_Phone").value.trim()
            )
        };

        // Zorunlu alan kontrolü
        if (!address.email || !address.fullname || !address.city ||
            !address.district || !address.neighborhood || !address.address ||
            !address.zipcode || !address.phone) {
            throw new Error("Adres bilgileri eksik veya hatalı.");
        }

        // =============================
        // 4) CART SUMMARY GETİR
        // =============================
        const summaryUrl = coupon
            ? `/api/cart/summary?coupon=${coupon}`
            : `/api/cart/summary`;

        let cartSummary = await fetch(summaryUrl).then(r => r.json());

        if (typeof cartSummary === "string")
            cartSummary = JSON.parse(cartSummary);

        let finalTotal = cartSummary.total;

        // =============================
        // 5) KUPON KONTROLÜ
        // =============================
        if (cartSummary.hasCoupon && cartSummary.couponCode) {

            const couponRes = await fetch(`/api/coupon/check?code=${cartSummary.couponCode}`);
            const couponResult = await couponRes.json();

            if (!couponResult.isSuccess)
                throw new Error("Kupon geçersiz.");

            finalTotal -= couponResult.discountAmount ?? 0;
            if (finalTotal < 0) finalTotal = 0;
        }

        // =============================
        // 6) PAYTR SEPET OLUŞTUR
        // =============================
        const basket = cartSummary.items.map(p => [
            p.name.replace(/"/g, "'"),
            Number(p.unitPrice).toFixed(2),
            p.quantity
        ]);

        const basketString = JSON.stringify(basket);

        // =============================
        // 7) PAYTR TOKEN AL
        // =============================
        const payRes = await fetch("/api/payment/paytr/create-payment", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                email: address.email,
                userName: address.fullname,
                userAddress: `${address.address} ${address.district}/${address.city}`,
                userPhone: address.phone,
                amount: finalTotal,
                basket: basketString,
                noInstallment: 1,
                maxInstallment: 0,
                currency: "TL"
            })
        });

        let result = await payRes.json();
        if (typeof result === "string") result = JSON.parse(result);

        const token =
            result.token ||
            result.paytr?.token ||
            result.data?.paymentForm?.ptr_url?.split("/").pop();

        if (!token) throw new Error("PayTR token oluşturulamadı.");

        // =============================
        // 8) GEÇİCİ ÖDEME KAYDET (GUID ile)
        // =============================
        await fetch("/api/payment/save-temp-payment", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                merchantOid: guid,
                paymentData: {
                    finalTotal,
                    address,
                    couponCode: cartSummary.couponCode ?? null
                }
            })
        });

        // =============================
        // 9) SAYFA YENİLEMEDEN IFRAME AÇ
        // =============================
        document.getElementById("rightProductsArea").classList.add("hidden");
        document.getElementById("rightPaymentArea").classList.add("hidden");
        document.getElementById("paytrIframeWrapper").classList.remove("hidden");

        document.getElementById("paytrIframeArea").innerHTML = `
            <iframe
                src="https://www.paytr.com/odeme/guvenli/${token}"
                style="width:100%;height:720px;border-radius:20px;border:0;box-shadow:0 0 20px rgba(0,0,0,.20)">
            </iframe>
        `;

        // =============================
        // 10) URL'i GUID ile güncelle (yenilemeden!)
        // =============================
        let newUrl = `/sepet?step=payment&id=${guid}`;
        if (coupon) newUrl += `&coupon=${coupon}`;

        window.history.replaceState({}, "", newUrl);

    } catch (err) {

        console.error("redirectToPayment HATA:", err);
        alert(err.message || "Ödeme başlatılamadı.");

        btn.disabled = false;
        btn.classList.remove("opacity-70", "cursor-not-allowed");
        loader.classList.add("hidden");
        text.textContent = "Ödemeye Git";
    }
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
    const couponCode = document.getElementById("couponInput").value.trim();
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

    const response = await fetch("/sepet?handler=ApplyCoupon", {
        method: "POST",
        body: formData
    });

    const result = await response.json();

    if (!result.success) {
        errorBox.innerHTML = result.message;
        errorBox.classList.remove("hidden");
        return;
    }

    // 🟢 Kupon başarıyla uygulandı
    closeCouponModal();

    // 🟡 Mevcut URL'i al
    const url = new URL(window.location.href);

    // 🟣 Bu URL'e kupon kodu parametresini ekle
    url.searchParams.set("coupon", couponCode);

    // 🔥 STEP / ID varsa ASLA KAYBOLMAZ
    // ör: /sepet?step=payment → /sepet?step=payment&coupon=TEST10
    // ör: /sepet?step=payment&id=XYZ → /sepet?step=payment&id=XYZ&coupon=TEST10

    // 🟩 Yeni URL'e yönlendir (backend summary hesaplayacak)
    window.location.href = url.toString();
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

    // ✔ Yönlendirmeyi durdur (event yok → native şekilde engelliyoruz)
    if (anchor && anchor.tagName === "A") {
        // Browser’ın default action’ını engellemek için
        // anchor'ın href'ine gitmesini durduruyoruz
        // (event gerekmez)
        window.event?.preventDefault(); // Varsa çalışır, yoksa görmezden gelir
    }

    const targetUrl = anchor.dataset.targetUrl;

    try {
        const res = await fetch("/api/auth/is-authenticated", { cache: "no-cache" });
        const data = await res.json();

        // ✔ Login kullanıcı → direkt yönlendir
        if (data.isAuthenticated === true) {
            // Kupon parametresini koru
            const currentUrl = new URL(window.location.href);
            const coupon = currentUrl.searchParams.get("coupon");

            let goUrl = targetUrl; // /sepet?step=payment ama biz geliştireceğiz

            if (coupon) goUrl += `&coupon=${coupon}`;

            window.location.href = goUrl;

            return;
        }

        // ❗ Guest → modal aç
        const modal = new bootstrap.Modal(document.getElementById("loginRequiredModal"));

        modal.show();

    } catch (error) {
        console.error("Auth kontrolü hatası:", error);

        // Fail-safe
        const modal = new bootstrap.Modal(document.getElementById("loginRequiredModal"));
        modal.show();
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















function setCheckoutRedirect(baseHref) {

    // Şu anki URL'deki kuponu al
    const url = new URL(window.location.href);
    const coupon = url.searchParams.get("coupon");

    // Gideceğimiz yeni URL'i oluştur
    let goUrl = baseHref;

    // Eğer kupon varsa → ekle
    if (coupon) {
        // Eğer baseHref'de zaten query varsa & ekle, yoksa ?
        if (goUrl.includes("?")) {
            goUrl += `&coupon=${coupon}`;
        } else {
            goUrl += `?coupon=${coupon}`;
        }
    }

    // Redirect yap
    window.location.href = goUrl;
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

            // 🔥 OTOMATİK EN UCUZ FİYAT FALLBACK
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

    // 2) Formdaki tüm inputları temizle
    const form = document.getElementById("addressForm");
    if (form) {
        form.reset(); // tüm inputları otomatik sıfırlar
    }

    // 3) Summary kartını kapat
    document.getElementById("addressSummaryCard").classList.add("hidden");

    // 4) Adres seçme & form alanını geri aç
    document.getElementById("addressSelectCard").classList.remove("hidden");
    document.getElementById("addressFormCard").classList.remove("hidden");
}






/* Kullanıcı "Seçili Adrese Teslim Et ve Devam Et" butonuna basınca */
async function selectAddressAndContinue() {

    // 1) Radio kontrolü
    const selected = document.querySelector(".address-radio:checked");
    if (!selected) {
        alert("Lütfen bir adres seçiniz.");
        return;
    }

    const addressId = selected.value;
    const loader = document.getElementById("addressSelectLoader");
    loader.classList.remove("hidden");

    try {

        // 2) API’den seçili adresi çekiyoruz
        const res = await fetch(`/api/UserAddress/${addressId}`, {
            method: "GET",
            headers: { "Content-Type": "application/json" }
        });

        const result = await res.json();

        // API ServiceResult döndüğü için Data burada result.data olacak
        if (!result.isSuccess || !result.data) {
            alert("Adres bilgisi getirilemedi.");
            loader.classList.add("hidden");
            return;
        }

        const addr = result.data;

        // 3) Teslimat formunu API’den gelen bilgilerle dolduruyoruz
        document.getElementById("AddressRequestInput_Email").value = addr.Email ?? "";
        document.getElementById("AddressRequestInput_Fullname").value = addr.receiverName ?? "";
        document.getElementById("AddressRequestInput_Title").value = addr.title ?? "";
        document.getElementById("AddressRequestInput_City").value = addr.city ?? "";
        document.getElementById("AddressRequestInput_District").value = addr.district ?? "";
        document.getElementById("AddressRequestInput_Neighborhood").value = addr.Neighborhood ?? "";
        document.getElementById("AddressRequestInput_Address").value = addr.fullAddress ?? "";
        document.getElementById("AddressRequestInput_Zipcode").value = addr.zipCode ?? "";
        document.getElementById("AddressRequestInput_Phone").value =
            normalizePhone(addr.phoneNumber);



        // 4) Summary textini HTML formatında oluştur
        const htmlSummary = `
            <span class='font-medium'>${addr.receiverName}</span> <br />
            ${addr.city} <br />
            ${addr.district} / ${addr.Neighborhood} <br />
            ${addr.fullAddress ? `Adres: ${addr.fullAddress}<br />` : ""}
            Telefon: ${addr.phoneNumber}
        `;

        // 5) Summary kartını doldur
        document.getElementById("summaryTitle").textContent = addr.title;
        document.getElementById("summaryText").innerHTML = htmlSummary;

        // 6) UI geçişleri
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








async function finalizePayment() {

    const params = new URLSearchParams(window.location.search);
    const merchantOid = params.get("merchant_oid");

    if (!merchantOid) {
        alert("Ödeme bilgisi bulunamadı.");
        return;
    }

    await fetch("/api/payment/finalize", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ merchantOid })
    });

    window.location.href = "/siparis-basarili";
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

    // 1) Formdaki tüm inputları temizle
    const ids = [
        "AddressRequestInput_Email",
        "AddressRequestInput_Fullname",
        "AddressRequestInput_Title",
        "AddressRequestInput_City",
        "AddressRequestInput_District",
        "AddressRequestInput_Neighborhood",
        "AddressRequestInput_Address",
        "AddressRequestInput_Zipcode",
        "AddressRequestInput_Phone"
    ];

    ids.forEach(id => {
        const el = document.getElementById(id);
        if (el) el.value = "";
    });

    // 2) Eğer login değilse TC de temizlensin
    const tcEl = document.getElementById("AddressRequestInput_Tc");
    if (tcEl) tcEl.value = "";

    // 3) Summary ekranını kapat
    document.getElementById("addressSummaryCard").classList.add("hidden");

    // 4) Form ekranını geri aç
    document.getElementById("addressFormCard").classList.remove("hidden");

    // 5) Kayıtlı adresler listesi varsa onu da aç
    const listCard = document.getElementById("addressSelectCard");
    if (listCard) listCard.classList.remove("hidden");

    // 6) Seçili radio varsa kaldır
    const selected = document.querySelector(".address-radio:checked");
    if (selected) selected.checked = false;
}
