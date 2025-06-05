// PopularItems Admin Panel JavaScript Functions
$(document).ready(function() {
    // Image preview handlers
    $('#createImageUrl').on('input', function() {
        showImagePreview($(this).val(), '#createImagePreview', '#createPreviewImg');
    });
    
    $('#editImageUrl').on('input', function() {
        showImagePreview($(this).val(), '#editImagePreview', '#editPreviewImg');
    });

    // Form submit handlers
    $('#createForm').on('submit', function(e) {
        e.preventDefault();
        submitCreateForm();
    });

    $('#editForm').on('submit', function(e) {
        e.preventDefault();
        submitEditForm();
    });

    // Reset forms when modals are closed
    $('#createModal').on('hidden.bs.modal', function() {
        resetForm('#createForm');
    });

    $('#editModal').on('hidden.bs.modal', function() {
        resetForm('#editForm');
    });
});

// Image preview functionality
function showImagePreview(url, previewContainerId, previewImgId) {
    if (url && isValidUrl(url)) {
        $(previewImgId).attr('src', url);
        $(previewContainerId).removeClass('d-none');
    } else {
        $(previewContainerId).addClass('d-none');
    }
}

// URL validation
function isValidUrl(string) {
    try {
        new URL(string);
        return true;
    } catch (_) {
        return false;
    }
}

// Reset form function
function resetForm(formId) {
    $(formId)[0].reset();
    $(formId).find('.is-invalid').removeClass('is-invalid');
    $(formId).find('.invalid-feedback').text('');
    $('#createImagePreview, #editImagePreview').addClass('d-none');
}

// Edit item function - called from table buttons
function editItem(id, name, imageUrl, shopUrl, aosDelay, displayOrder, isActive) {
    $('#editId').val(id);
    $('#editName').val(name);
    $('#editImageUrl').val(imageUrl);
    $('#editShopUrl').val(shopUrl);
    $('#editAosDelay').val(aosDelay);
    $('#editDisplayOrder').val(displayOrder);
    $('#editIsActive').prop('checked', isActive === 'true');
    
    // Show image preview if exists
    if (imageUrl) {
        showImagePreview(imageUrl, '#editImagePreview', '#editPreviewImg');
    }
    
    $('#editModal').modal('show');
}

// Delete confirmation function - called from table buttons
function confirmDelete(id, name) {
    $('#deleteMessage').text(`"${name}" adlı popüler ürünü silmek istediğinizden emin misiniz?`);
    $('#confirmDeleteBtn').off('click').on('click', function() {
        deleteItem(id);
    });
    $('#deleteModal').modal('show');
}

// Toggle status function - called from table buttons
function toggleStatus(id, name, currentStatus) {
    const action = currentStatus ? 'pasif' : 'aktif';
    $('#statusMessage').text(`"${name}" adlı ürünü ${action} yapmak istediğinizden emin misiniz?`);
    $('#statusBtnText').text(currentStatus ? 'Pasif Yap' : 'Aktif Yap');
    $('#confirmStatusBtn').off('click').on('click', function() {
        toggleItemStatus(id);
    });
    $('#statusModal').modal('show');
}

// Create form submission
function submitCreateForm() {
    const submitBtn = $('#createSubmitBtn');
    const spinner = submitBtn.find('.spinner-border');
    
    submitBtn.prop('disabled', true);
    spinner.removeClass('d-none');
    
    clearValidationErrors('#createForm');

    const formData = {
        name: $('#createName').val(),
        imageUrl: $('#createImageUrl').val(),
        shopUrl: $('#createShopUrl').val() || null,
        aosDelay: $('#createAosDelay').val() || "0",
        displayOrder: parseInt($('#createDisplayOrder').val()),
        isActive: $('#createIsActive').is(':checked')
    };    $.ajax({
        url: window.PopularItemsConfig ? window.PopularItemsConfig.createUrl : '/Admin/PopularItems?handler=Create',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(formData),
        headers: {
            'RequestVerificationToken': window.PopularItemsConfig ? window.PopularItemsConfig.requestVerificationToken : $('input[name="__RequestVerificationToken"]').val()
        },
        success: function(response) {
            if (response.success) {
                showToast('success', 'Başarılı!', response.message);
                $('#createModal').modal('hide');
                setTimeout(() => location.reload(), 1000);
            } else {
                showToast('error', 'Hata!', response.message);
                if (response.errors) {
                    displayValidationErrors(response.errors, '#createForm');
                }
            }
        },
        error: function(xhr) {
            handleAjaxError(xhr, '#createForm');
        },
        complete: function() {
            submitBtn.prop('disabled', false);
            spinner.addClass('d-none');
        }
    });
}

// Edit form submission
function submitEditForm() {
    const submitBtn = $('#editSubmitBtn');
    const spinner = submitBtn.find('.spinner-border');
    
    submitBtn.prop('disabled', true);
    spinner.removeClass('d-none');
    
    clearValidationErrors('#editForm');

    const formData = {
        id: parseInt($('#editId').val()),
        name: $('#editName').val(),
        imageUrl: $('#editImageUrl').val(),
        shopUrl: $('#editShopUrl').val() || null,
        aosDelay: $('#editAosDelay').val() || "0",
        displayOrder: parseInt($('#editDisplayOrder').val()),
        isActive: $('#editIsActive').is(':checked')
    };    $.ajax({
        url: window.PopularItemsConfig ? window.PopularItemsConfig.updateUrl : '/Admin/PopularItems?handler=Update',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(formData),
        headers: {
            'RequestVerificationToken': window.PopularItemsConfig ? window.PopularItemsConfig.requestVerificationToken : $('input[name="__RequestVerificationToken"]').val()
        },
        success: function(response) {
            if (response.success) {
                showToast('success', 'Başarılı!', response.message);
                $('#editModal').modal('hide');
                setTimeout(() => location.reload(), 1000);
            } else {
                showToast('error', 'Hata!', response.message);
                if (response.errors) {
                    displayValidationErrors(response.errors, '#editForm');
                }
            }
        },
        error: function(xhr) {
            handleAjaxError(xhr, '#editForm');
        },
        complete: function() {
            submitBtn.prop('disabled', false);
            spinner.addClass('d-none');
        }
    });
}

// Delete item
function deleteItem(id) {
    const submitBtn = $('#confirmDeleteBtn');
    const spinner = submitBtn.find('.spinner-border');
    
    submitBtn.prop('disabled', true);
    spinner.removeClass('d-none');    $.ajax({
        url: window.PopularItemsConfig ? window.PopularItemsConfig.deleteUrl : '/Admin/PopularItems?handler=Delete',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ id: id }),
        headers: {
            'RequestVerificationToken': window.PopularItemsConfig ? window.PopularItemsConfig.requestVerificationToken : $('input[name="__RequestVerificationToken"]').val()
        },
        success: function(response) {
            if (response.success) {
                showToast('success', 'Başarılı!', response.message);
                $('#deleteModal').modal('hide');
                setTimeout(() => location.reload(), 1000);
            } else {
                showToast('error', 'Hata!', response.message);
            }
        },
        error: function(xhr) {
            let errorMessage = 'Bir hata oluştu';
            if (xhr.responseJSON && xhr.responseJSON.message) {
                errorMessage = xhr.responseJSON.message;
            }
            showToast('error', 'Hata!', errorMessage);
        },
        complete: function() {
            submitBtn.prop('disabled', false);
            spinner.addClass('d-none');
        }
    });
}

// Toggle item status
function toggleItemStatus(id) {
    const submitBtn = $('#confirmStatusBtn');
    const spinner = submitBtn.find('.spinner-border');
    
    submitBtn.prop('disabled', true);
    spinner.removeClass('d-none');    $.ajax({
        url: window.PopularItemsConfig ? window.PopularItemsConfig.toggleStatusUrl : '/Admin/PopularItems?handler=ToggleStatus',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ id: id }),
        headers: {
            'RequestVerificationToken': window.PopularItemsConfig ? window.PopularItemsConfig.requestVerificationToken : $('input[name="__RequestVerificationToken"]').val()
        },
        success: function(response) {
            if (response.success) {
                showToast('success', 'Başarılı!', response.message);
                $('#statusModal').modal('hide');
                setTimeout(() => location.reload(), 1000);
            } else {
                showToast('error', 'Hata!', response.message);
            }
        },
        error: function(xhr) {
            let errorMessage = 'Bir hata oluştu';
            if (xhr.responseJSON && xhr.responseJSON.message) {
                errorMessage = xhr.responseJSON.message;
            }
            showToast('error', 'Hata!', errorMessage);
        },
        complete: function() {
            submitBtn.prop('disabled', false);
            spinner.addClass('d-none');
        }
    });
}

// Clear validation errors
function clearValidationErrors(formId) {
    $(formId).find('.is-invalid').removeClass('is-invalid');
    $(formId).find('.invalid-feedback').text('');
}

// Display validation errors
function displayValidationErrors(errors, formId) {
    Object.keys(errors).forEach(key => {
        const input = $(formId).find(`[name="${key.toLowerCase()}"]`);
        if (input.length) {
            input.addClass('is-invalid');
            input.siblings('.invalid-feedback').text(errors[key][0]);
        }
    });
}

// Handle AJAX errors
function handleAjaxError(xhr, formId) {
    let errorMessage = 'Bir hata oluştu';
    if (xhr.responseJSON && xhr.responseJSON.message) {
        errorMessage = xhr.responseJSON.message;
    }
    showToast('error', 'Hata!', errorMessage);
    
    if (xhr.responseJSON && xhr.responseJSON.errors) {
        displayValidationErrors(xhr.responseJSON.errors, formId);
    }
}

// Show toast notification
function showToast(type, title, message) {
    const alertClass = type === 'success' ? 'alert-success' : 'alert-danger';
    const toast = `
        <div class="alert ${alertClass} alert-dismissible fade show position-fixed" role="alert" 
             style="top: 20px; right: 20px; z-index: 9999; min-width: 300px;">
            <strong>${title}</strong> ${message}
            <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                <span aria-hidden="true">&times;</span>
            </button>
        </div>
    `;
    
    $('body').append(toast);
    
    // Auto remove after 3 seconds
    setTimeout(() => {
        $('.alert').fadeOut(500, function() {
            $(this).remove();
        });
    }, 3000);
}
