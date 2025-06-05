/**
 * Hero Slider Admin Management JavaScript
 * AJAX-based CRUD operations for Hero Slider management
 */

let deleteId = 0;

// Create Modal'ını aç
function showCreateModal() {
    document.getElementById('modalTitle').textContent = 'Yeni Hero Slider Ekle';
    document.getElementById('heroSliderForm').reset();
    document.getElementById('sliderId').value = '0';
    $('#heroSliderModal').modal('show');
}

// Edit Modal'ını aç
function showEditModal(id) {
    document.getElementById('modalTitle').textContent = 'Hero Slider Düzenle';
    
    // Hero Slider verilerini getir
    fetch(`/Admin/HeroSlider/Index?handler=GetById&id=${id}`, {
        method: 'GET',
        headers: {
            'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
        }
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            const slider = data.data;
            document.getElementById('sliderId').value = slider.id;
            document.getElementById('title').value = slider.title;
            document.getElementById('subtitle').value = slider.subtitle || '';
            document.getElementById('imageUrl').value = slider.imageUrl;
            document.getElementById('buttonText').value = slider.buttonText || '';
            document.getElementById('buttonUrl').value = slider.buttonUrl || '';
            document.getElementById('displayOrder').value = slider.displayOrder;
            document.getElementById('isActive').checked = slider.isActive;
            
            // Tarih formatlarını ayarla
            if (slider.startDate) {
                const startDate = new Date(slider.startDate);
                document.getElementById('startDate').value = startDate.toISOString().slice(0, 16);
            } else {
                document.getElementById('startDate').value = '';
            }
            
            if (slider.endDate) {
                const endDate = new Date(slider.endDate);
                document.getElementById('endDate').value = endDate.toISOString().slice(0, 16);
            } else {
                document.getElementById('endDate').value = '';
            }
            
            $('#heroSliderModal').modal('show');
        } else {
            showAlert('error', data.message || 'Hero Slider verisi alınamadı.');
        }
    })
    .catch(error => {
        console.error('Error:', error);
        showAlert('error', 'Bir hata oluştu.');
    });
}

// Hero Slider kaydet (Create/Update)
function saveHeroSlider() {
    const form = document.getElementById('heroSliderForm');
    
    // Form validasyonu
    if (!form.checkValidity()) {
        form.reportValidity();
        return;
    }
    
    const formData = new FormData(form);
    const id = parseInt(document.getElementById('sliderId').value);
    const isEdit = id > 0;
    
    // Tarih değerlerini kontrol et
    const startDateValue = formData.get('StartDate');
    const endDateValue = formData.get('EndDate');
    
    const jsonData = {
        Id: id,
        Title: formData.get('Title'),
        Subtitle: formData.get('Subtitle') || '',
        ImageUrl: formData.get('ImageUrl'),
        ButtonText: formData.get('ButtonText') || '',
        ButtonUrl: formData.get('ButtonUrl') || '',
        DisplayOrder: parseInt(formData.get('DisplayOrder')),
        IsActive: document.getElementById('isActive').checked,
        StartDate: startDateValue || null,
        EndDate: endDateValue || null
    };

    const handler = isEdit ? 'Update' : 'Create';
    
    // Kaydet butonunu devre dışı bırak
    const saveButton = document.querySelector('button[onclick="saveHeroSlider()"]');
    const originalText = saveButton.innerHTML;
    saveButton.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Kaydediliyor...';
    saveButton.disabled = true;
    
    fetch(`/Admin/HeroSlider/Index?handler=${handler}`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
        },
        body: JSON.stringify(jsonData)
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            showAlert('success', data.message);
            $('#heroSliderModal').modal('hide');
            setTimeout(() => location.reload(), 1500);
        } else {
            showAlert('error', data.message);
        }
    })
    .catch(error => {
        console.error('Error:', error);
        showAlert('error', 'Bir hata oluştu.');
    })
    .finally(() => {
        // Kaydet butonunu tekrar aktif et
        saveButton.innerHTML = originalText;
        saveButton.disabled = false;
    });
}

// Delete Modal'ını aç
function confirmDelete(id, name) {
    deleteId = id;
    document.getElementById('sliderNameToDelete').textContent = name;
    $('#deleteModal').modal('show');
}

// Hero Slider sil
function deleteHeroSlider() {
    const deleteButton = document.querySelector('button[onclick="deleteHeroSlider()"]');
    const originalText = deleteButton.innerHTML;
    deleteButton.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Siliniyor...';
    deleteButton.disabled = true;
    
    fetch(`/Admin/HeroSlider/Index?handler=Delete&id=${deleteId}`, {
        method: 'POST',
        headers: {
            'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
        }
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            showAlert('success', data.message);
            $('#deleteModal').modal('hide');
            setTimeout(() => location.reload(), 1500);
        } else {
            showAlert('error', data.message);
        }
    })
    .catch(error => {
        console.error('Error:', error);
        showAlert('error', 'Bir hata oluştu.');
    })
    .finally(() => {
        deleteButton.innerHTML = originalText;
        deleteButton.disabled = false;
    });
}

// Status toggle
function toggleStatus(id) {
    const button = document.querySelector(`button[onclick="toggleStatus(${id})"]`);
    const originalHtml = button.innerHTML;
    button.innerHTML = '<i class="fas fa-spinner fa-spin"></i>';
    button.disabled = true;
    
    fetch(`/Admin/HeroSlider/Index?handler=ToggleStatus&id=${id}`, {
        method: 'POST',
        headers: {
            'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
        }
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            showAlert('success', data.message);
            setTimeout(() => location.reload(), 1500);
        } else {
            showAlert('error', data.message);
        }
    })
    .catch(error => {
        console.error('Error:', error);
        showAlert('error', 'Bir hata oluştu.');
    })
    .finally(() => {
        button.innerHTML = originalHtml;
        button.disabled = false;
    });
}

// Alert göster
function showAlert(type, message) {
    const alertClass = type === 'success' ? 'alert-success' : 'alert-danger';
    const iconClass = type === 'success' ? 'fas fa-check-circle' : 'fas fa-exclamation-triangle';
    
    const alertHtml = `
        <div class="alert ${alertClass} alert-dismissible fade show" role="alert">
            <i class="${iconClass} me-2"></i>
            ${message}
            <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                <span aria-hidden="true">&times;</span>
            </button>
        </div>
    `;
    
    // Mevcut alert'leri temizle
    const existingAlerts = document.querySelectorAll('.alert');
    existingAlerts.forEach(alert => alert.remove());
    
    // Yeni alert'i ekle
    const cardBody = document.querySelector('.card-body');
    cardBody.insertAdjacentHTML('afterbegin', alertHtml);
    
    // Alert'i otomatik olarak kapat (başarı mesajları için)
    if (type === 'success') {
        setTimeout(() => {
            const alertElement = document.querySelector('.alert');
            if (alertElement) {
                alertElement.remove();
            }
        }, 5000);
    }
}

// Görsel URL önizleme (isteğe bağlı)
function previewImage() {
    const imageUrl = document.getElementById('imageUrl').value;
    const previewContainer = document.getElementById('imagePreview');
    
    if (imageUrl && previewContainer) {
        previewContainer.innerHTML = `
            <div class="mt-2">
                <small class="text-muted">Önizleme:</small><br>
                <img src="${imageUrl}" alt="Önizleme" class="img-thumbnail" style="max-width: 200px; max-height: 100px; object-fit: cover;">
            </div>
        `;
    } else if (previewContainer) {
        previewContainer.innerHTML = '';
    }
}

// Sayfa yüklendiğinde çalışacak fonksiyonlar
$(document).ready(function() {
    // Görsel URL değiştiğinde önizleme göster
    $('#imageUrl').on('input', function() {
        previewImage();
    });
    
    // Form submit olayını yakala
    $('#heroSliderForm').on('submit', function(e) {
        e.preventDefault();
        saveHeroSlider();
    });
    
    // Modal kapandığında formu temizle
    $('#heroSliderModal').on('hidden.bs.modal', function () {
        document.getElementById('heroSliderForm').reset();
        const previewContainer = document.getElementById('imagePreview');
        if (previewContainer) {
            previewContainer.innerHTML = '';
        }
    });
    
    // Sayfa yüklendiğinde alert'leri otomatik kapat
    setTimeout(() => {
        $('.alert').fadeOut();
    }, 5000);
});
