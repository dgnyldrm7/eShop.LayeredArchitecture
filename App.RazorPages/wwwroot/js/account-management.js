// Account Management JavaScript
let citySelect = null;
let districtSelect = null;
let neighborhoodSelect = null;
let districtsData = [];
let neighborhoodsData = [];


document.addEventListener("DOMContentLoaded", function () {

    citySelect = document.getElementById("address-city");
    districtSelect = document.getElementById("address-district");
    neighborhoodSelect = document.getElementById("address-neighborhood");

    clearInvalidOnChange(citySelect);
    clearInvalidOnChange(districtSelect);
    clearInvalidOnChange(neighborhoodSelect);

    // Verileri yükle
    Promise.all([
        fetch('/data/Cities.json').then(res => res.json()),
        fetch('/data/Districts.json').then(res => res.json()),
        fetch('/data/Neighborhoods.json').then(res => res.json())
    ]).then(([cities, districts, neighborhoods]) => {
        districtsData = districts;
        neighborhoodsData = neighborhoods;

        // Şehirleri doldur
        if (citySelect) {
            cities.forEach(city => {
                const option = document.createElement('option');
                option.value = city.sehir_id;
                option.textContent = city.sehir_adi;
                citySelect.appendChild(option);
            });
        }
    }).catch(err => console.error("Veri yükleme hatası:", err));

    // Event Listener'lar
    if (citySelect) {
        citySelect.addEventListener("change", function () {
            loadDistricts(this.value);
        });
    }

    if (districtSelect) {
        districtSelect.addEventListener("change", function () {
            loadNeighborhoods(this.value);
        });
    }

    initializeAccountManagement();

});

function initializeAccountManagement() {
    console.log('Account management initialized');
    initTabNavigation();
    initFormHandlers();
    initPasswordStrength();
    initPhoneFormatter();
}

// Tab Navigation
function initTabNavigation() {
    console.log('Initializing tab navigation...');
    const navLinks = document.querySelectorAll('.nav-link[data-tab]');
    const tabContents = document.querySelectorAll('.tab-content');
    
    console.log('Found nav links:', navLinks.length);
    console.log('Found tab contents:', tabContents.length);

    navLinks.forEach(link => {
        link.addEventListener('click', function(e) {
            console.log('Tab clicked:', this.getAttribute('data-tab'));
            e.preventDefault();
            
            const targetTab = this.getAttribute('data-tab');
            
            // Remove active class from all nav links and tab contents
            navLinks.forEach(nl => nl.classList.remove('active'));
            tabContents.forEach(tc => tc.classList.remove('active'));
            
            // Add active class to clicked nav link
            this.classList.add('active');
              // Show target tab content
            const targetContent = document.getElementById(targetTab + '-tab');
            console.log('Target content:', targetContent);
            if (targetContent) {
                targetContent.classList.add('active');
            }
            
            // Initialize specific tab functionality
            if (targetTab === 'addresses') {
                initializeAddressManagement();
            } else if (targetTab === 'coupons') {
                initializeCouponsManagement();
            }
            
            // Update URL hash
            window.history.replaceState(null, null, '#' + targetTab);
        });
    });    // Handle initial tab from URL hash
    const hash = window.location.hash.slice(1);
    if (hash) {
        const targetLink = document.querySelector(`[data-tab="${hash}"]`);
        if (targetLink) {
            targetLink.click();
        }
    } else {
        // If no hash, check if we're on the first load and initialize specific tabs if they are active
        const activeTab = document.querySelector('.nav-link.active[data-tab]');
        if (activeTab) {
            const tabName = activeTab.getAttribute('data-tab');
            if (tabName === 'addresses') {
                initializeAddressManagement();
            } else if (tabName === 'coupons') {
                initializeCouponsManagement();
            }
        }
    }
}

// Form Handlers
function initFormHandlers() {
    // Profile Form
    const profileForm = document.getElementById('profile-form');
    if (profileForm) {
        profileForm.addEventListener('submit', handleProfileSubmit);
    }

    // Password Form
    const passwordForm = document.getElementById('password-form');
    if (passwordForm) {
        passwordForm.addEventListener('submit', handlePasswordSubmit);
    }
}

// Profile Form Submit
async function handleProfileSubmit(e) {
    e.preventDefault();
    
    const formData = new FormData(e.target);
    const profileData = {
        firstName: formData.get('firstName'),
        lastName: formData.get('lastName'),
        email: formData.get('email'),
        phoneNumber: formData.get('phoneNumber'),
        birthDate: formData.get('birthDate') || null,
        gender: formData.get('gender') || null,
        address: formData.get('address') || null,
        city: formData.get('city') || null,
        district: formData.get('district') || null,
        postalCode: formData.get('postalCode') || null
    };

    console.log('Profile data being sent:', profileData);

    try {
        showLoadingState(e.target.querySelector('button[type="submit"]'));
          const response = await fetch('/User/Account?handler=UpdateProfile', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: JSON.stringify(profileData)
        });

        console.log('Response status:', response.status);
        console.log('Response headers:', response.headers);

        const text = await response.text();
        console.log('Response text:', text);
        
        let result = {};
        try {
            result = text ? JSON.parse(text) : {};
        } catch (err) {
            console.error('JSON parse error:', err);
            result = { success: false, message: 'Sunucudan geçersiz JSON döndü: ' + text };
        }
        
        console.log('Parsed result:', result);
        
        if (result.success) {
            showAlert('success', result.message || 'Profil bilgileri başarıyla güncellendi!');
            updateUserInfo(profileData);
        } else {
            showAlert('error', result.message || 'Profil güncellenirken bir hata oluştu.');
        }
    } catch (error) {
        console.error('Profile update error:', error);
        showAlert('error', 'Bir hata oluştu. Lütfen tekrar deneyin.');
    } finally {
        hideLoadingState(e.target.querySelector('button[type="submit"]'));
    }
}

// Password Form Submit
async function handlePasswordSubmit(e) {
    e.preventDefault();
    
    const formData = new FormData(e.target);
    const passwordData = {
        currentPassword: formData.get('currentPassword'),
        newPassword: formData.get('newPassword'),
        confirmPassword: formData.get('confirmPassword')
    };

    console.log('Password change initiated (without showing actual passwords)');

    // Client-side validation
    if (passwordData.newPassword !== passwordData.confirmPassword) {
        showAlert('error', 'Yeni şifreler eşleşmiyor.');
        return;
    }

    if (passwordData.newPassword.length < 6) {
        showAlert('error', 'Yeni şifre en az 6 karakter olmalıdır.');
        return;
    }

    try {
        showLoadingState(e.target.querySelector('button[type="submit"]'));
          const response = await fetch('/User/Account?handler=ChangePassword', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: JSON.stringify(passwordData)
        });

        console.log('Password change response status:', response.status);

        const text = await response.text();
        console.log('Password change response text:', text);
        
        let result = {};
        try {
            result = text ? JSON.parse(text) : {};
        } catch (err) {
            console.error('JSON parse error:', err);
            result = { success: false, message: 'Sunucudan geçersiz JSON döndü: ' + text };
        }
        
        console.log('Password change result:', result);
        
        if (result.success) {
            showAlert('success', result.message || 'Şifre başarıyla değiştirildi!');
            e.target.reset();
            resetPasswordStrength();
        } else {
            showAlert('error', result.message || 'Şifre değiştirilirken bir hata oluştu.');
        }
    } catch (error) {
        console.error('Password change error:', error);
        showAlert('error', 'Bir hata oluştu. Lütfen tekrar deneyin.');
    } finally {
        hideLoadingState(e.target.querySelector('button[type="submit"]'));
    }
}

// Password Strength Indicator
function initPasswordStrength() {
    const newPasswordInput = document.getElementById('newPassword');
    if (newPasswordInput) {
        newPasswordInput.addEventListener('input', updatePasswordStrength);
    }
}

function updatePasswordStrength() {
    const password = document.getElementById('newPassword').value;
    const strengthBar = document.querySelector('.strength-bar');
    const strengthText = document.querySelector('.strength-text');
    
    const strength = calculatePasswordStrength(password);
    
    // Remove existing strength classes
    strengthBar.className = 'strength-bar';
    
    if (password.length === 0) {
        strengthText.textContent = 'Şifre gücü';
        return;
    }
    
    switch (strength.level) {
        case 1:
            strengthBar.classList.add('weak');
            strengthText.textContent = 'Zayıf';
            break;
        case 2:
            strengthBar.classList.add('fair');
            strengthText.textContent = 'Orta';
            break;
        case 3:
            strengthBar.classList.add('good');
            strengthText.textContent = 'İyi';
            break;
        case 4:
            strengthBar.classList.add('strong');
            strengthText.textContent = 'Güçlü';
            break;
        default:
            strengthText.textContent = 'Çok Zayıf';
    }
}

function calculatePasswordStrength(password) {
    let score = 0;
    
    // Length check
    if (password.length >= 8) score++;
    if (password.length >= 12) score++;
    
    // Character variety checks
    if (/[a-z]/.test(password)) score++;
    if (/[A-Z]/.test(password)) score++;
    if (/[0-9]/.test(password)) score++;
    if (/[^A-Za-z0-9]/.test(password)) score++;
    
    return {
        score: score,
        level: Math.min(Math.floor(score / 2) + 1, 4)
    };
}

function resetPasswordStrength() {
    const strengthBar = document.querySelector('.strength-bar');
    const strengthText = document.querySelector('.strength-text');
    
    if (strengthBar) {
        strengthBar.className = 'strength-bar';
    }
    
    if (strengthText) {
        strengthText.textContent = 'Şifre gücü';
    }
}

// Phone Number Formatter
function initPhoneFormatter() {
    const phoneInput = document.getElementById('phoneNumber');
    if (phoneInput) {
        phoneInput.addEventListener('input', formatPhoneNumber);
        phoneInput.addEventListener('keydown', handlePhoneKeydown);
    }
}

function formatPhoneNumber(e) {
    let value = e.target.value.replace(/\D/g, '');
    
    // Ensure it starts with 90
    if (value.length > 0 && !value.startsWith('90')) {
        if (value.startsWith('0')) {
            value = '90' + value.slice(1);
        } else if (value.startsWith('5')) {
            value = '90' + value;
        } else {
            value = '90' + value;
        }
    }
    
    // Limit to 12 digits (90 + 10 digit Turkish mobile)
    if (value.length > 12) {
        value = value.slice(0, 12);
    }
    
    // Format as +90 (5XX) XXX XX XX
    if (value.length >= 2) {
        let formatted = '+90';
        if (value.length > 2) {
            formatted += ' (' + value.slice(2, 5);
            if (value.length > 5) {
                formatted += ') ' + value.slice(5, 8);
                if (value.length > 8) {
                    formatted += ' ' + value.slice(8, 10);
                    if (value.length > 10) {
                        formatted += ' ' + value.slice(10, 12);
                    }
                }
            } else if (value.length === 5) {
                formatted += ')';
            }
        }
        e.target.value = formatted;
    } else if (value.length === 0) {
        e.target.value = '';
    }
}

function handlePhoneKeydown(e) {
    // Allow backspace, delete, tab, escape, enter
    if ([8, 9, 27, 13, 46].indexOf(e.keyCode) !== -1 ||
        // Allow Ctrl+A, Ctrl+C, Ctrl+V, Ctrl+X
        (e.keyCode === 65 && e.ctrlKey === true) ||
        (e.keyCode === 67 && e.ctrlKey === true) ||
        (e.keyCode === 86 && e.ctrlKey === true) ||
        (e.keyCode === 88 && e.ctrlKey === true) ||
        // Allow home, end, left, right
        (e.keyCode >= 35 && e.keyCode <= 39)) {
        return;
    }
    
    // Ensure that it is a number and stop the keypress
    if ((e.shiftKey || (e.keyCode < 48 || e.keyCode > 57)) && (e.keyCode < 96 || e.keyCode > 105)) {
        e.preventDefault();
    }
}

// Password Visibility Toggle
function togglePasswordVisibility(inputId) {
    const input = document.getElementById(inputId);
    const toggleBtn = input.nextElementSibling;
    const icon = toggleBtn.querySelector('i');
    
    if (input.type === 'password') {
        input.type = 'text';
        icon.classList.remove('fa-eye');
        icon.classList.add('fa-eye-slash');
    } else {
        input.type = 'password';
        icon.classList.remove('fa-eye-slash');
        icon.classList.add('fa-eye');
    }
}

// Utility Functions
function getAntiForgeryToken() {
    const token = document.querySelector('input[name="__RequestVerificationToken"]');
    return token ? token.value : '';
}

function showLoadingState(button) {
    if (button) {
        button.disabled = true;
        const originalText = button.innerHTML;
        button.setAttribute('data-original-text', originalText);
        button.innerHTML = '<i class="fas fa-spinner fa-spin"></i> İşlem yapılıyor...';
    }
}

function hideLoadingState(button) {
    if (button) {
        button.disabled = false;
        const originalText = button.getAttribute('data-original-text');
        if (originalText) {
            button.innerHTML = originalText;
            button.removeAttribute('data-original-text');
        }
    }
}

function showAlert(type, message) {
    const alertContainer = document.getElementById('alert-container');
    
    const alertElement = document.createElement('div');
    alertElement.className = `alert alert-${type}`;
    
    const icon = type === 'success' ? 'fa-check-circle' : 
                 type === 'error' ? 'fa-exclamation-circle' : 'fa-info-circle';
    
    alertElement.innerHTML = `
        <i class="fas ${icon}"></i>
        <span>${message}</span>
    `;
    
    alertContainer.appendChild(alertElement);
    
    // Auto remove after 5 seconds
    setTimeout(() => {
        alertElement.style.animation = 'slideOutRight 0.3s ease forwards';
        setTimeout(() => {
            if (alertElement.parentNode) {
                alertElement.parentNode.removeChild(alertElement);
            }
        }, 300);
    }, 5000);
}

function updateUserInfo(profileData) {
    // Update sidebar user info
    const userNameElement = document.querySelector('.user-details h4');
    const userEmailElement = document.querySelector('.user-details p');
    
    if (userNameElement) {
        userNameElement.textContent = `${profileData.firstName} ${profileData.lastName}`;
    }
    
    if (userEmailElement) {
        userEmailElement.textContent = profileData.email;
    }
}

function resetForm() {
    const profileForm = document.getElementById('profile-form');
    if (profileForm) {
        // Reset to original values (you might want to store original values)
        location.reload(); // Simple approach - reload page
    }
}

// =================================
// ADDRESS MANAGEMENT FUNCTIONS
// =================================

let currentAddresses = [];
let editingAddressId = null;

// Initialize address management when addresses tab is shown
function initializeAddressManagement() {
    console.log('Initializing address management');
    loadAddresses();
}

// Load addresses from server
async function loadAddresses() {
    console.log('Loading addresses...');
    showAddressesLoading(true);
    
    try {
        const response = await fetch('/User/Account?handler=Addresses', {
            method: 'GET',
            headers: {
                'RequestVerificationToken': getAntiForgeryToken()
            }
        });

        console.log('Load addresses response status:', response.status);
        
        const text = await response.text();
        console.log('Load addresses response text:', text);
        
        let result = {};
        try {
            result = text ? JSON.parse(text) : {};
        } catch (err) {
            console.error('JSON parse error:', err);
            result = { success: false, message: 'Sunucudan geçersiz JSON döndü: ' + text };
        }
        
        console.log('Load addresses result:', result);
        
        if (result.success && result.data) {
            currentAddresses = result.data;
            displayAddresses(currentAddresses);
        } else {
            console.error('Failed to load addresses:', result.message);
            showAlert('error', result.message || 'Adresler yüklenirken bir hata oluştu.');
            showNoAddresses();
        }
    } catch (error) {
        console.error('Load addresses error:', error);
        showAlert('error', 'Adresler yüklenirken bir hata oluştu.');
        showNoAddresses();
    } finally {
        showAddressesLoading(false);
    }
}

// Display addresses in the UI
function displayAddresses(addresses) {
    const addressesList = document.getElementById('addresses-list');
    const noAddresses = document.getElementById('no-addresses');
    
    if (addresses.length === 0) {
        showNoAddresses();
        return;
    }
    
    noAddresses.style.display = 'none';
    addressesList.style.display = 'block';
    
    addressesList.innerHTML = addresses.map(address => `
        <div class="address-card ${address.isDefault ? 'default-address' : ''}" data-address-id="${address.id}">
            <div class="address-header">
                <div class="address-title">
                    <h5>${escapeHtml(address.title)}</h5>
                    ${address.isDefault ? '<span class="default-badge">Varsayılan</span>' : ''}
                </div>
                <div class="address-actions">
                    <button class="btn btn-sm btn-outline-primary" onclick="editAddress(${address.id})" title="Düzenle">
                        <i class="fas fa-edit"></i>
                    </button>
                    ${!address.isDefault ? `
                        <button class="btn btn-sm btn-outline-success" onclick="setDefaultAddress(${address.id})" title="Varsayılan Yap">
                            <i class="fas fa-star"></i>
                        </button>
                    ` : ''}
                    <button class="btn btn-sm btn-outline-danger" onclick="deleteAddress(${address.id})" title="Sil">
                        <i class="fas fa-trash"></i>
                    </button>
                </div>
            </div>
            <div class="address-details">
                <p class="recipient">
                    <i class="fas fa-user"></i>
                    ${escapeHtml(address.recipientName)}
                </p>
                <p class="phone">
                    <i class="fas fa-phone"></i>
                    ${escapeHtml(address.phoneNumber)}
                </p>
                <p class="address">
                    <i class="fas fa-map-marker-alt"></i>
                    ${escapeHtml(address.fullAddress)}
                </p>
                <p class="location">
                    <i class="fas fa-location-dot"></i>
                    ${escapeHtml(address.district)}, ${escapeHtml(address.city)}
                    ${address.postalCode ? ` - ${escapeHtml(address.postalCode)}` : ''}
                </p>
            </div>
        </div>
    `).join('');
}

// Show no addresses message
function showNoAddresses() {
    const addressesList = document.getElementById('addresses-list');
    const noAddresses = document.getElementById('no-addresses');
    
    addressesList.style.display = 'none';
    noAddresses.style.display = 'block';
}

// Show/hide addresses loading indicator
function showAddressesLoading(show) {
    const loadingIndicator = document.getElementById('addresses-loading');
    const addressesList = document.getElementById('addresses-list');
    const noAddresses = document.getElementById('no-addresses');
    
    if (show) {
        loadingIndicator.style.display = 'block';
        addressesList.style.display = 'none';
        noAddresses.style.display = 'none';
    } else {
        loadingIndicator.style.display = 'none';
    }
}

// Show add address modal
function showAddAddressModal() {
    console.log('Showing add address modal');
    editingAddressId = null;
    
    const modal = document.getElementById('addressModal');
    const modalTitle = document.getElementById('addressModalLabel');
    const form = document.getElementById('address-form');
    const saveText = document.getElementById('save-address-text');
    
    modalTitle.textContent = 'Yeni Adres Ekle';
    saveText.textContent = 'Ekle';
    
    // Reset form
    form.reset();
    document.getElementById('address-id').value = '0';
    clearFormValidation();
    
    // Show modal
    const bsModal = new bootstrap.Modal(modal);
    bsModal.show();
}


function selectByText(selectElement, text) {
    if (!selectElement || !text) return;

    const options = Array.from(selectElement.options);
    const match = options.find(o => o.text.trim() === text.trim());

    if (match) {
        selectElement.value = match.value;
    }
}



function loadDistricts(cityId, selectedDistrictId = null) {
    if (!districtSelect) return;

    districtSelect.innerHTML = '<option value="">İlçe Seçiniz*</option>';

    // EĞER selectedDistrictId GELMİŞSE (yani Düzenleme modundaysak) 
    // mahalleyi hemen temizleme, çünkü birazdan loadNeighborhoods dolacak.
    if (!selectedDistrictId && neighborhoodSelect) {
        neighborhoodSelect.innerHTML = '<option value="">Mahalle Seçiniz*</option>';
        neighborhoodSelect.disabled = true;
    }

    if (!cityId) {
        districtSelect.disabled = true;
        return;
    }

    districtSelect.disabled = false;

    const filteredDistricts = districtsData.filter(d => String(d.sehir_id) === String(cityId));

    filteredDistricts.forEach(district => {
        const option = document.createElement('option');
        option.value = district.ilce_id;
        option.textContent = district.ilce_adi;
        districtSelect.appendChild(option);
    });

    if (selectedDistrictId) {
        districtSelect.value = selectedDistrictId;
    }
}

function loadNeighborhoods(districtId, selectedNeighborhoodId = null) {
    if (!neighborhoodSelect) return;

    neighborhoodSelect.innerHTML = '<option value="">Mahalle Seçiniz*</option>';

    if (!districtId) {
        neighborhoodSelect.disabled = true;
        return;
    }

    const filteredNeighborhoods = neighborhoodsData.filter(n => String(n.ilce_id) === String(districtId));

    console.log(filteredNeighborhoods)

    filteredNeighborhoods.forEach(neighborhood => {
        const option = document.createElement('option');
        option.value = neighborhood.mahalle_id;
        option.textContent = neighborhood.mahalle_adi;
        neighborhoodSelect.appendChild(option);
    });

    neighborhoodSelect.disabled = false;

    // Test için console'a yazdırma
    console.log('Filtered neighborhoods:', filteredNeighborhoods);
    console.log('Selected neighborhood ID:', selectedNeighborhoodId);

    if (selectedNeighborhoodId) {
        neighborhoodSelect.value = selectedNeighborhoodId;
        console.log('Neighborhood select value after setting:', neighborhoodSelect.value);
    }
}


// Edit address
function editAddress(addressId) {
    const address = currentAddresses.find(a => a.id === addressId);
    if (!address) {
        showAlert('error', 'Adres bulunamadı.');
        return;
    }

    // Modal elementlerini hazırla
    const modal = document.getElementById('addressModal');
    document.getElementById('addressModalLabel').textContent = 'Adres Düzenle';
    document.getElementById('save-address-text').textContent = 'Güncelle';

    // Temel bilgileri doldur
    document.getElementById('address-id').value = address.id;
    document.getElementById('address-title').value = address.title;
    document.getElementById('address-recipient').value = address.recipientName;
    document.getElementById('address-phone').value = address.phoneNumber;
    document.getElementById('address-email').value = address.email;
    document.getElementById('address-full').value = address.fullAddress;
    document.getElementById('address-postal').value = address.postalCode || '';
    document.getElementById('address-default').checked = address.isDefault;

    // --- KRİTİK BÖLÜM: Şehir, İlçe, Mahalle Zinciri ---

    console.log(address)

    // 1️ Şehir (TEXT → VALUE eşleştir)
    selectByText(citySelect, address.city);

    // 2️ İlçeleri yükle → sonra TEXT ile seç
    loadDistricts(citySelect.value);

    setTimeout(() => {
        selectByText(districtSelect, address.district);

        // 3️⃣ Mahalleleri yükle → sonra TEXT ile seç
        loadNeighborhoods(districtSelect.value);

        setTimeout(() => {
            selectByText(neighborhoodSelect, address.Neighborhood);
        }, 0);

    }, 0);


    clearFormValidation();

    const bsModal = new bootstrap.Modal(modal);
    bsModal.show();
}

function clearInvalidOnChange(element) {
    if (!element) return;

    element.addEventListener('change', () => {
        element.classList.remove('is-invalid');
        element.classList.add('is-valid');

        const feedback = element.closest('.form-group')
            ?.querySelector('.invalid-feedback');

        if (feedback) {
            feedback.textContent = '';
        }
    });
}


// Save address (add or update)
async function saveAddress() {
    console.log('Saving address...');

    const form = document.getElementById('address-form');
    const formData = new FormData(form);


    const addressData = {
        id: parseInt(formData.get('id')) || 0,
        title: formData.get('title')?.trim(),
        receiverName: formData.get('recipientName')?.trim(),  // recipientName -> ReceiverName
        phoneNumber: formData.get('phoneNumber')?.trim(),
        email: formData.get('email')?.trim(),

        // ⚡ Metin olarak select değerleri al
        city: citySelect.selectedIndex > 0
            ? citySelect.options[citySelect.selectedIndex].text
            : '',

        district: districtSelect.selectedIndex > 0
            ? districtSelect.options[districtSelect.selectedIndex].text
            : '',

        neighborhood: neighborhoodSelect.selectedIndex > 0
            ? neighborhoodSelect.options[neighborhoodSelect.selectedIndex].text
            : '',

        street: formData.get('street')?.trim() || '',   // street alanı ayrıysa
        fullAddress: formData.get('fullAddress')?.trim() || '',
        zipCode: formData.get('postalCode')?.trim() || null, // postalCode -> ZipCode
        isDefault: formData.get('isDefault') === 'on'
    };



    console.log('Address data being sent:', addressData);

    console.log('Sisteme giriliyor');
    // Client-side validation
    if (!validateAddressData(addressData)) {
        return;
    }

    console.log('Sisteme girmiyor!');
    
    const isUpdate = addressData.id > 0;
    const handler = isUpdate ? 'UpdateAddress' : 'AddAddress';
    
    try {
        console.log(form);

        const saveButton = document.querySelector('#addressModal .btn-primary');
        showLoadingState(saveButton);
        
        const response = await fetch(`/User/Account?handler=${handler}`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: JSON.stringify(addressData)
        });
        
        console.log(`${handler} response status:`, response.status);
        
        const text = await response.text();
        console.log(`${handler} response text:`, text);
        
        let result = {};
        try {
            result = text ? JSON.parse(text) : {};
        } catch (err) {
            console.error('JSON parse error:', err);
            result = { success: false, message: 'Sunucudan geçersiz JSON döndü: ' + text };
        }
        
        console.log(`${handler} result:`, result);
        
        if (result.success) {
            showAlert('success', result.message || (isUpdate ? 'Adres başarıyla güncellendi!' : 'Adres başarıyla eklendi!'));
            
            // Close modal
            const modal = bootstrap.Modal.getInstance(document.getElementById('addressModal'));
            modal.hide();
            
            // Reload addresses
            await loadAddresses();
        } else {
            showAlert('error', result.message || 'Adres kaydedilirken bir hata oluştu.');
            
            // Show validation errors if any
            if (result.errors) {
                showValidationErrors(result.errors);
            }
        }
    } catch (error) {
        console.error(`${handler} error:`, error);
        showAlert('error', 'Bir hata oluştu. Lütfen tekrar deneyin.');
    } finally {
        const saveButton = document.querySelector('#addressModal .btn-primary');
        hideLoadingState(saveButton);
    }
}






// Validate address data
function validateAddressData(addressData) {
    clearFormValidation();
    let isValid = true;
      // Field mapping to match HTML form IDs with new DTO field names
        const fieldIdMap = {
            title: 'address-title',
            receiverName: 'address-recipient',
            phoneNumber: 'address-phone',
            city: 'address-city',
            email: 'address-email',
            district: 'address-district',
            neighborhood: 'address-neighborhood',
            fullAddress: 'address-full',   // 🔥 street değil
            zipCode: 'address-postal'
        };

    
    // Required field validations with updated field names
    const requiredFields = [
        { field: 'title', name: 'Adres başlığı', maxLength: 50 },
        { field: 'receiverName', name: 'Alıcı adı', maxLength: 100 },
        { field: 'phoneNumber', name: 'Telefon', maxLength: 20 },
        { field: 'city', name: 'İl', maxLength: 100 },
        { field: 'district', name: 'İlçe', maxLength: 100 },
        { field: 'neighborhood', name: 'Mahalle', maxLength: 250 }, // 🔥 EKLE
        { field: 'fullAddress', name: 'Tam adres', maxLength: 250 } //  street yerine
    ];

    
    requiredFields.forEach(field => {
        const value = addressData[field.field];
        const input = document.getElementById(fieldIdMap[field.field]);
        
        if (!input) {
            console.error(`Input element not found for field: ${field.field} with ID: ${fieldIdMap[field.field]}`);
            return;
        }
        
        if (!value || value.length === 0) {
            showFieldError(input, `${field.name} gereklidir.`);
            isValid = false;
        } else if (value.length > field.maxLength) {
            showFieldError(input, `${field.name} en fazla ${field.maxLength} karakter olabilir.`);
            isValid = false;
        }
    });
      // Phone number format validation
    if (addressData.phoneNumber && !/^[\d\s\(\)\+\-\.]+$/.test(addressData.phoneNumber)) {
        const phoneInput = document.getElementById('address-phone');
        showFieldError(phoneInput, 'Geçersiz telefon numarası formatı.');
        isValid = false;
    }
    
    // Postal code validation - updated to use zipCode field
    if (addressData.zipCode && addressData.zipCode.length > 10) {
        const postalInput = document.getElementById('address-postal');
        showFieldError(postalInput, 'Posta kodu en fazla 10 karakter olabilir.');
        isValid = false;
    }
    
    return isValid;
}

// Show field validation error
function showFieldError(input, message) {
    if (!input) {
        console.error('showFieldError called with null input element');
        return;
    }
    
    input.classList.add('is-invalid');
    const feedback = input.parentNode.querySelector('.invalid-feedback');
    if (feedback) {
        feedback.textContent = message;
    }
}

// Clear form validation
function clearFormValidation() {
    const form = document.getElementById('address-form');
    const invalidInputs = form.querySelectorAll('.is-invalid');
    invalidInputs.forEach(input => {
        input.classList.remove('is-invalid');
    });
    
    const feedbacks = form.querySelectorAll('.invalid-feedback');
    feedbacks.forEach(feedback => {
        feedback.textContent = '';
    });
}

// Show validation errors from server
function showValidationErrors(errors) {
    // Field mapping to match HTML form IDs
    const fieldIdMap = {
        title: 'address-title',
        receiverName: 'address-recipient',
        phoneNumber: 'address-phone',
        city: 'address-city',
        district: 'address-district',
        neighborhood: 'address-neighborhood', // 🔥
        fullAddress: 'address-full',           // 🔥
        zipCode: 'address-postal'
    };

    
    Object.keys(errors).forEach(fieldName => {
        const inputId = fieldIdMap[fieldName] || `address-${fieldName.toLowerCase()}`;
        const input = document.getElementById(inputId);
        if (input) {
            showFieldError(input, errors[fieldName].join(', '));
        } else {
            console.error(`Input element not found for field: ${fieldName} with ID: ${inputId}`);
        }
    });
}

// Set default address
async function setDefaultAddress(addressId) {
    console.log('Setting default address:', addressId);
    
    try {
        const response = await fetch('/User/Account?handler=SetDefaultAddress', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: JSON.stringify({ addressId: addressId })
        });
        
        console.log('Set default address response status:', response.status);
        
        const text = await response.text();
        console.log('Set default address response text:', text);
        
        let result = {};
        try {
            result = text ? JSON.parse(text) : {};
        } catch (err) {
            console.error('JSON parse error:', err);
            result = { success: false, message: 'Sunucudan geçersiz JSON döndü: ' + text };
        }
        
        console.log('Set default address result:', result);
        
        if (result.success) {
            showAlert('success', result.message || 'Varsayılan adres başarıyla ayarlandı!');
            await loadAddresses();
        } else {
            showAlert('error', result.message || 'Varsayılan adres ayarlanırken bir hata oluştu.');
        }
    } catch (error) {
        console.error('Set default address error:', error);
        showAlert('error', 'Bir hata oluştu. Lütfen tekrar deneyin.');
    }
}

// Delete address
function deleteAddress(addressId) {
    console.log('Initiating delete for address:', addressId);
    
    const address = currentAddresses.find(a => a.id === addressId);
    if (!address) {
        showAlert('error', 'Adres bulunamadı.');
        return;
    }
    
    // Populate delete confirmation modal
    const deleteInfo = document.getElementById('delete-address-info');
    deleteInfo.innerHTML = `
        <strong>${escapeHtml(address.title)}</strong><br>
        ${escapeHtml(address.recipientName)}<br>
        ${escapeHtml(address.fullAddress)}<br>
        ${escapeHtml(address.district)}, ${escapeHtml(address.city)}
    `;
    
    // Store address ID for confirmation
    window.deleteAddressId = addressId;
    
    // Show delete confirmation modal
    const modal = new bootstrap.Modal(document.getElementById('deleteAddressModal'));
    modal.show();
}

// Confirm delete address
async function confirmDeleteAddress() {
    if (!window.deleteAddressId) {
        showAlert('error', 'Silinecek adres bulunamadı.');
        return;
    }
    
    const addressId = window.deleteAddressId;
    console.log('Confirming delete for address:', addressId);
    
    try {
        const deleteButton = document.querySelector('#deleteAddressModal .btn-danger');
        showLoadingState(deleteButton);
        
        const response = await fetch('/User/Account?handler=DeleteAddress', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: JSON.stringify({ addressId: addressId })
        });
        
        console.log('Delete address response status:', response.status);
        
        const text = await response.text();
        console.log('Delete address response text:', text);
        
        let result = {};
        try {
            result = text ? JSON.parse(text) : {};
        } catch (err) {
            console.error('JSON parse error:', err);
            result = { success: false, message: 'Sunucudan geçersiz JSON döndü: ' + text };
        }
        
        console.log('Delete address result:', result);
        
        if (result.success) {
            showAlert('success', result.message || 'Adres başarıyla silindi!');
            
            // Close modal
            const modal = bootstrap.Modal.getInstance(document.getElementById('deleteAddressModal'));
            modal.hide();
            
            // Reload addresses
            await loadAddresses();
        } else {
            showAlert('error', result.message || 'Adres silinirken bir hata oluştu.');
        }
    } catch (error) {
        console.error('Delete address error:', error);
        showAlert('error', 'Bir hata oluştu. Lütfen tekrar deneyin.');
    } finally {
        const deleteButton = document.querySelector('#deleteAddressModal .btn-danger');
        hideLoadingState(deleteButton);
        window.deleteAddressId = null;
    }
}

// Utility function to escape HTML
function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

// Update the tab navigation to load addresses when addresses tab is clicked
document.addEventListener('DOMContentLoaded', function() {
    initializeAccountManagement();
    
    // Add event listener for addresses tab
    const addressesTab = document.querySelector('[data-tab="addresses"]');
    if (addressesTab) {
        addressesTab.addEventListener('click', function() {
            // Load addresses when tab is activated
            setTimeout(() => {
                initializeAddressManagement();
            }, 100);
        });
    }
    
    // Add event listener for coupons tab
    const couponsTab = document.querySelector('[data-tab="coupons"]');
    if (couponsTab) {
        couponsTab.addEventListener('click', function() {
            // Load coupons when tab is activated
            setTimeout(() => {
                initializeCouponsManagement();
            }, 100);
        });
    }
});

// =====================================
// COUPONS MANAGEMENT
// =====================================

// Global variables for coupons
let userCoupons = null;
let currentCouponFilter = 'all';

function initializeCouponsManagement() {
    console.log('Initializing coupons management...');
    
    // Initialize filter tabs
    initCouponFilterTabs();
    
    // Load coupons
    loadCoupons();
}

function initCouponFilterTabs() {
    const filterTabs = document.querySelectorAll('.filter-tab');
    filterTabs.forEach(tab => {
        tab.addEventListener('click', function() {
            const filter = this.getAttribute('data-filter');
            setActiveFilterTab(filter);
            filterCoupons(filter);
        });
    });
}

function setActiveFilterTab(filter) {
    const filterTabs = document.querySelectorAll('.filter-tab');
    filterTabs.forEach(tab => {
        tab.classList.remove('active');
        if (tab.getAttribute('data-filter') === filter) {
            tab.classList.add('active');
        }
    });
    currentCouponFilter = filter;
}

async function loadCoupons() {
    console.log('Loading coupons...');
    
    const loadingElement = document.getElementById('coupons-loading');
    const statsElement = document.getElementById('coupon-stats');
    const filterTabsElement = document.getElementById('coupon-filter-tabs');
    const noCouponsElement = document.getElementById('no-coupons');
    const couponsListElement = document.getElementById('coupons-list');
    
    // Show loading
    showElement(loadingElement);
    hideElement(statsElement);
    hideElement(filterTabsElement);
    hideElement(noCouponsElement);
    hideElement(couponsListElement);    try {
        console.log('Making request to: /User/Account?handler=Coupons');
        console.log('Anti-forgery token:', getAntiForgeryToken());
        
        const response = await fetch('/User/Account?handler=Coupons', {
            method: 'GET',
            headers: {
                'RequestVerificationToken': getAntiForgeryToken(),
                'Content-Type': 'application/json'
            }
        });
        
        console.log('Response status:', response.status);
        console.log('Response ok:', response.ok);
        
        if (!response.ok) {
            const errorText = await response.text();
            console.error('Response error text:', errorText);
            throw new Error(`HTTP error! status: ${response.status}`);
        }        const result = await response.json();
        console.log('Coupons loaded successfully:', result);
        console.log('Result isSuccess:', result.isSuccess);
        console.log('Result data:', result.data);
        
        if (result.isSuccess) {
            userCoupons = result.data;
            displayCoupons();
        } else {
            showAlert('error', result.message || 'Kuponlar yüklenirken bir hata oluştu.');
            showElement(noCouponsElement);
        }
    } catch (error) {
        console.error('Load coupons error:', error);
        showAlert('error', 'Kuponlar yüklenirken bir hata oluştu. Lütfen tekrar deneyin.');
        showElement(noCouponsElement);
    } finally {
        hideElement(loadingElement);
    }
}

function displayCoupons() {
    const statsElement = document.getElementById('coupon-stats');
    const filterTabsElement = document.getElementById('coupon-filter-tabs');
    const noCouponsElement = document.getElementById('no-coupons');
    const couponsListElement = document.getElementById('coupons-list');
    
    if (!userCoupons || (!userCoupons.validCoupons.length && !userCoupons.usedCoupons.length && !userCoupons.expiredCoupons.length)) {
        showElement(noCouponsElement);
        return;
    }
    
    // Update stats
    document.getElementById('valid-count').textContent = userCoupons.validCoupons.length;
    document.getElementById('used-count').textContent = userCoupons.usedCoupons.length;
    document.getElementById('expired-count').textContent = userCoupons.expiredCoupons.length;
    
    // Show elements
    showElement(statsElement);
    showElement(filterTabsElement);
    showElement(couponsListElement);
    
    // Filter and display coupons
    filterCoupons(currentCouponFilter);
}

function filterCoupons(filter) {
    console.log('Filtering coupons by:', filter);
    
    if (!userCoupons) return;
    
    const couponsListElement = document.getElementById('coupons-list');
    let couponsToShow = [];
    
    switch (filter) {
        case 'valid':
            couponsToShow = userCoupons.validCoupons;
            break;
        case 'used':
            couponsToShow = userCoupons.usedCoupons;
            break;
        case 'expired':
            couponsToShow = userCoupons.expiredCoupons;
            break;
        default: // 'all'
            couponsToShow = [
                ...userCoupons.validCoupons,
                ...userCoupons.usedCoupons,
                ...userCoupons.expiredCoupons
            ];
    }
    
    if (couponsToShow.length === 0) {
        couponsListElement.innerHTML = `
            <div class="no-coupons-filtered">
                <i class="fas fa-filter"></i>
                <h3>Bu kategoride kupon bulunamadı</h3>
                <p>Farklı bir kategori seçerek kuponlarınızı görüntüleyebilirsiniz.</p>
            </div>
        `;
        return;
    }
      // Sort coupons by creation date (newest first)
    couponsToShow.sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));
    
    // Generate HTML for coupons
    const couponsHTML = couponsToShow.map(coupon => generateCouponHTML(coupon)).join('');
    couponsListElement.innerHTML = couponsHTML;
}

function generateCouponHTML(coupon) {
    const statusClass = coupon.status.toLowerCase();
    const statusIcon = getStatusIcon(coupon.status);
    const statusText = getStatusText(coupon.status);
    
    const discountText = coupon.coupon.discountType === 'Percentage' 
        ? `%${coupon.coupon.discountValue} İndirim`
        : `${coupon.coupon.discountValue.toLocaleString('tr-TR')} ₺ İndirim`;
    
    const expiryDate = new Date(coupon.coupon.endDate).toLocaleDateString('tr-TR');
    const remainingDays = coupon.remainingDays;
    
    let timeInfo = '';
    if (coupon.status === 'Valid' && remainingDays !== null) {
        if (remainingDays > 0) {
            timeInfo = `<span class="time-remaining">${remainingDays} gün kaldı</span>`;
        } else {
            timeInfo = `<span class="time-remaining urgent">Bugün sona eriyor!</span>`;
        }
    } else if (coupon.status === 'Expired') {
        timeInfo = `<span class="expired-date">Süresi doldu</span>`;
    } else if (coupon.status === 'Used') {
        const usedDate = new Date(coupon.usedAt).toLocaleDateString('tr-TR');
        timeInfo = `<span class="used-date">${usedDate} tarihinde kullanıldı</span>`;
    }
      return `
        <div class="coupon-card ${statusClass}" data-coupon-id="${coupon.id}">
            <div class="coupon-header">
                <div class="coupon-status">
                    <i class="fas ${statusIcon}"></i>
                    <span>${statusText}</span>
                </div>
                <div class="coupon-discount">
                    ${discountText}
                </div>
            </div>
            
            <div class="coupon-body">
                <div class="coupon-info">
                    <h4 class="coupon-title">${escapeHtml(coupon.coupon.title)}</h4>
                    <p class="coupon-description">${escapeHtml(coupon.coupon.description || '')}</p>
                    
                    <div class="coupon-details">
                        <div class="detail-item">
                            <i class="fas fa-barcode"></i>
                            <span>Kod: ${escapeHtml(coupon.coupon.code)}</span>
                        </div>
                        <div class="detail-item">
                            <i class="fas fa-calendar"></i>
                            <span>Son Kullanma: ${expiryDate}</span>
                        </div>
                        ${coupon.coupon.minimumOrderAmount ? `
                        <div class="detail-item">
                            <i class="fas fa-shopping-bag"></i>
                            <span>Min. Sipariş: ${coupon.coupon.minimumOrderAmount.toLocaleString('tr-TR')} ₺</span>
                        </div>
                        ` : ''}
                    </div>
                </div>
            </div>
            
            <div class="coupon-footer">
                <div class="coupon-time">
                    ${timeInfo}
                </div>
            </div>
        </div>
    `;
}

function getStatusIcon(status) {
    switch (status) {
        case 'Valid': return 'fa-ticket-alt';
        case 'Used': return 'fa-check-circle';
        case 'Expired': return 'fa-clock';
        default: return 'fa-question-circle';
    }
}

function getStatusText(status) {
    switch (status) {
        case 'Valid': return 'Aktif';
        case 'Used': return 'Kullanıldı';
        case 'Expired': return 'Süresi Doldu';
        default: return 'Bilinmeyen';
    }
}

// Kupon ID'sine göre kupon bulma fonksiyonu
function findCouponById(couponId) {
    if (!userCoupons) return null;
    
    // Tüm kupon listelerinde ara
    const allCoupons = [
        ...userCoupons.validCoupons,
        ...userCoupons.usedCoupons,
        ...userCoupons.expiredCoupons
    ];
    
    return allCoupons.find(coupon => coupon.id.toString() === couponId.toString());
}

// Utility functions for element visibility
function showElement(element) {
    if (element) {
        element.style.display = 'block';
    }
}

function hideElement(element) {
    if (element) {
        element.style.display = 'none';
    }
}

// Add slideOutRight animation
const style = document.createElement('style');
style.textContent = `
    @keyframes slideOutRight {
        from { transform: translateX(0); opacity: 1; }
        to { transform: translateX(100%); opacity: 0; }
    }
`;
document.head.appendChild(style);








