// CampaignBanners Admin Panel JavaScript Functions
console.log('Campaign Banners JavaScript loaded successfully');
$(document).ready(function() {
    console.log('Campaign Banners document ready');
    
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
    });    // Data attributes button handlers
    $(document).on('click', '.edit-btn', function() {
        console.log('Edit button clicked');
        const $btn = $(this);
        editBanner(
            $btn.data('id'),
            $btn.data('title'),
            $btn.data('subtitle'),
            $btn.data('discount-text'),
            $btn.data('end-date'),
            $btn.data('image-url'),
            $btn.data('button-text'),
            $btn.data('button-link'),
            $btn.data('text-color'),
            $btn.data('background-color'),
            $btn.data('display-order'),
            $btn.data('is-active')
        );
    });

    $(document).on('click', '.delete-btn', function() {
        console.log('Delete button clicked');
        const $btn = $(this);
        confirmDelete($btn.data('id'), $btn.data('title'));
    });

    $(document).on('click', '.toggle-btn', function() {
        console.log('Toggle button clicked');
        const $btn = $(this);
        toggleStatus($btn.data('id'), $btn.data('title'), $btn.data('is-active'));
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

// Edit banner function - called from table buttons
function editBanner(id, title, subtitle, discountText, endDate, imageUrl, buttonText, buttonLink, textColor, backgroundColor, displayOrder, isActive) {
    $('#editId').val(id);
    $('#editTitle').val(title);
    $('#editSubtitle').val(subtitle);
    $('#editDiscountText').val(discountText);
    $('#editEndDate').val(endDate);
    $('#editImageUrl').val(imageUrl);
    $('#editButtonText').val(buttonText);
    $('#editButtonLink').val(buttonLink);
    $('#editTextColor').val(textColor);
    $('#editBackgroundColor').val(backgroundColor);
    $('#editDisplayOrder').val(displayOrder);
    $('#editIsActive').prop('checked', isActive === 'true' || isActive === true);
    
    // Show image preview if exists
    if (imageUrl) {
        showImagePreview(imageUrl, '#editImagePreview', '#editPreviewImg');
    }
    
    $('#editModal').modal('show');
}

// Delete confirmation function - called from table buttons
function confirmDelete(id, title) {
    $('#deleteItemName').text(title);
    $('#confirmDeleteBtn').off('click').on('click', function() {
        deleteBanner(id);
    });
    $('#deleteModal').modal('show');
}

// Toggle status function - called from table buttons
function toggleStatus(id, title, currentStatus) {
    const isCurrentlyActive = currentStatus === 'true' || currentStatus === true;
    const action = isCurrentlyActive ? 'pasif' : 'aktif';
    $('#statusMessage').text(`"${title}" adlı banner'ı ${action} yapmak istediğinizden emin misiniz?`);
    $('#statusBtnText').text(isCurrentlyActive ? 'Pasif Yap' : 'Aktif Yap');
    $('#confirmStatusBtn').off('click').on('click', function() {
        toggleBannerStatus(id);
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
        title: $('#createTitle').val(),
        subtitle: $('#createSubtitle').val(),
        discountText: $('#createDiscountText').val(),
        endDate: $('#createEndDate').val(),
        imageUrl: $('#createImageUrl').val(),
        buttonText: $('#createButtonText').val() || 'SHOP NOW',
        buttonLink: $('#createButtonLink').val() || '#',
        textColor: $('#createTextColor').val() || '#333333',
        backgroundColor: $('#createBackgroundColor').val() || '#ffffff',
        displayOrder: parseInt($('#createDisplayOrder').val()) || 0,
        isActive: $('#createIsActive').is(':checked')
    };    $.ajax({
        url: '/admin/campaign-banners?handler=Create',
        type: 'POST',
        data: formData,
        headers: {
            'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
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
        title: $('#editTitle').val(),
        subtitle: $('#editSubtitle').val(),
        discountText: $('#editDiscountText').val(),
        endDate: $('#editEndDate').val(),
        imageUrl: $('#editImageUrl').val(),
        buttonText: $('#editButtonText').val() || 'SHOP NOW',
        buttonLink: $('#editButtonLink').val() || '#',
        textColor: $('#editTextColor').val() || '#333333',
        backgroundColor: $('#editBackgroundColor').val() || '#ffffff',
        displayOrder: parseInt($('#editDisplayOrder').val()) || 0,
        isActive: $('#editIsActive').is(':checked')
    };    $.ajax({
        url: '/admin/campaign-banners?handler=Update',
        type: 'POST',
        data: formData,
        headers: {
            'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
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

// Delete banner
function deleteBanner(id) {
    const submitBtn = $('#confirmDeleteBtn');
    const spinner = submitBtn.find('.spinner-border');
    
    submitBtn.prop('disabled', true);
    spinner.removeClass('d-none');    $.ajax({
        url: '/admin/campaign-banners?handler=Delete',
        type: 'POST',
        data: { id: id },
        headers: {
            'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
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

// Toggle banner status
function toggleBannerStatus(id) {
    const submitBtn = $('#confirmStatusBtn');
    const spinner = submitBtn.find('.spinner-border');
    
    submitBtn.prop('disabled', true);
    spinner.removeClass('d-none');    $.ajax({
        url: '/admin/campaign-banners?handler=ToggleStatus',
        type: 'POST',
        data: { id: id },
        headers: {
            'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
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
    for (const field in errors) {
        const input = $(formId).find(`[name="${field}"]`);
        if (input.length > 0) {
            input.addClass('is-invalid');
            input.siblings('.invalid-feedback').text(errors[field][0]);
        }
    }
}

// Handle AJAX errors
function handleAjaxError(xhr, formId) {
    let errorMessage = 'Bir hata oluştu';
    
    if (xhr.responseJSON) {
        if (xhr.responseJSON.message) {
            errorMessage = xhr.responseJSON.message;
        } else if (xhr.responseJSON.errors) {
            displayValidationErrors(xhr.responseJSON.errors, formId);
            return;
        }
    }
    
    showToast('error', 'Hata!', errorMessage);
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
