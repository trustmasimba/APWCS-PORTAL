// Toastr functionality (simplified version)
let toastCounter = 0;

function showToast(type, message, title = '') {
    const toastId = 'toast-' + (++toastCounter);
    const icons = {
        success: 'fas fa-check-circle',
        error: 'fas fa-times-circle'
    };

    if (!title) {
        title = type === 'success' ? 'Success!' : 'Error!';
    }

    const toastHtml = `
                <div id="${toastId}" class="toast-notification toast-${type}">
                    <div class="toast-icon">
                        <i class="${icons[type]}"></i>
                    </div>
                    <div class="toast-content">
                        <div class="toast-title">${title}</div>
                        <div class="toast-message">${message}</div>
                    </div>
                    <button class="toast-close" onclick="removeToast('${toastId}')">&times;</button>
                </div>
            `;

    $('#toastr-container').append(toastHtml);
    const $toast = $('#' + toastId);

    setTimeout(() => $toast.addClass('show'), 50);
    setTimeout(() => removeToast(toastId), 4000);

    return toastId;
}

function removeToast(toastId) {
    const $toast = $('#' + toastId);
    if ($toast.length) {
        $toast.addClass('hide');
        setTimeout(() => $toast.remove(), 400);
    }
}

// MAIN VALIDATION FUNCTION
function validateForm(formId, options = {}) {
    // Default configuration
    const config = {
        showToast: false,              // Show toast notifications
        highlightErrors: true,         // Highlight invalid fields
        scrollToFirst: false,          // Scroll to first invalid field
        clearPrevious: true,           // Clear previous validation states
        showSummary: false,            // Show validation summary
        excludeTypes: ['hidden', 'button', 'submit', 'reset'], // Input types to exclude
        excludeNames: [],              // Input names to exclude
        customMessages: {},            // Custom error messages
        validateEmpty: true,           // Validate empty values
        validateHidden: false,         // Include hidden fields
        onSuccess: null,               // Success callback
        onError: null,                 // Error callback
        onField: null                  // Per-field callback
    };

    // Merge user options with defaults
    Object.assign(config, options);

    // Get form element
    const $form = $('#' + formId);
    if (!$form.length) {
        console.error(`Form with ID '${formId}' not found`);
        return false;
    }

    // Clear previous validation states if requested
    if (config.clearPrevious) {
        clearFormValidation(formId);
    }

    // Get all form inputs
    let $inputs = $form.find('input, select, textarea');

    // Filter out excluded types and names
    $inputs = $inputs.filter(function () {
        const $this = $(this);
        const type = $this.attr('type') || $this.prop('tagName').toLowerCase();
        const name = $this.attr('name') || '';

        // Exclude by type
        if (config.excludeTypes.includes(type)) {
            return false;
        }

        // Exclude by name
        if (config.excludeNames.includes(name)) {
            return false;
        }

        // Exclude hidden fields if not validating them
        if (!config.validateHidden && $this.is(':hidden')) {
            return false;
        }

        return true;
    });

    let isValid = true;
    let errors = [];
    let firstInvalidField = null;

    // Validate each input
    $inputs.each(function (index, element) {
        const $input = $(element);
        const fieldName = $input.attr('name') || $input.attr('id') || `field_${index}`;
        let fieldLabel = getFieldLabel($input) || fieldName;

        let fieldValid = true;
        let errorMessage = '';

        // Get field value
        let value = getFieldValue($input);

        // Validate based on field type and requirements
        if (config.validateEmpty) {
            // Check if field is required (has required attribute or is marked with *)
            const isRequired = $input.prop('required-field') ||
                $input.hasClass('required-field') ||
                $input.closest('.form-row').find('h6').hasClass('required-field') ||
                $input.closest('.form-row').find('.required-field').length > 0;

            if (isRequired && isEmpty(value)) {
                fieldValid = false;
                errorMessage = config.customMessages[fieldName] || `${fieldLabel} is required`;
            }
        }

        // Additional validation for specific input types
        if (fieldValid && !isEmpty(value)) {
            const inputType = $input.attr('type');

            switch (inputType) {
                case 'email':
                    if (!isValidEmail(value)) {
                        fieldValid = false;
                        errorMessage = config.customMessages[fieldName] || 'Please enter a valid email address';
                    }
                    break;
                case 'url':
                    if (!isValidUrl(value)) {
                        fieldValid = false;
                        errorMessage = config.customMessages[fieldName] || 'Please enter a valid URL';
                    }
                    break;
                case 'number':
                    if (!isValidNumber(value)) {
                        fieldValid = false;
                        errorMessage = config.customMessages[fieldName] || 'Please enter a valid number';
                    }
                    break;
            }
        }

        // Apply validation styling and messages
        if (config.highlightErrors) {

            $input.removeClass('validation-error validation-success');
            const $errorSpan = $(`#${$input.attr('id') || fieldName}-error`);

            if (!fieldValid) {
                $input.addClass('validation-error');
                if ($errorSpan.length) {
                    $errorSpan.text(errorMessage).show();
                }
            } else {
                $input.addClass('validation-success');
                if ($errorSpan.length) {
                    $errorSpan.hide();
                }
            }
        }

        // Track first invalid field
        if (!fieldValid && !firstInvalidField) {
            firstInvalidField = $input;
        }

        // Call per-field callback if provided
        if (typeof config.onField === 'function') {
            config.onField(fieldName, fieldValid, errorMessage, $input);
        }

        // Track overall validity and errors
        if (!fieldValid) {
            isValid = false;
            errors.push({
                field: fieldName,
                label: fieldLabel,
                message: errorMessage,
                element: $input
            });
        }
    });

    // Scroll to first invalid field if requested
    if (!isValid && config.scrollToFirst && firstInvalidField) {
        $('html, body').animate({
            scrollTop: firstInvalidField.offset().top - 100
        }, 500);
        firstInvalidField.focus();
    }

    // Show summary if requested
    if (config.showSummary) {
        showValidationSummary(formId, isValid, errors);
    }

    // Show toast notifications if requested
    if (config.showToast) {
        if (isValid) {
            showToast('success', 'All fields are valid!', 'Validation Passed');
        } else {
            showToast('error', `${errors.length} field(s) need attention`, 'Validation Failed');
        }
    }

    // Call success/error callbacks
    if (isValid && typeof config.onSuccess === 'function') {
        config.onSuccess(formId, $form);
    } else if (!isValid && typeof config.onError === 'function') {
        config.onError(formId, errors, $form);
    }

    // Return validation result
    return {
        isValid: isValid,
        errors: errors,
        errorCount: errors.length,
        form: $form,
        firstInvalidField: firstInvalidField
    };
}

// Helper Functions
function getFieldValue($input) {

    const type = $input.attr('type');
    const tagName = $input.prop('tagName').toLowerCase();

    let val = $input.val();
    if (type === 'checkbox' || type === 'radio') {
        return $input.is(':checked') ? val : '';
    } else if (tagName === 'select') {
        return val || '';
    } else {
        return val || '';
    }
}

function isEmpty(value) {
    return value === null || value === undefined || value === '' || value === "" ||
        (typeof value === 'string' && value.trim() === '');
}

function getFieldLabel($input) {
    // Try to find associated label
    const id = $input.attr('id');

    if (id) {
        const $label = $input.parent().prev().find('h6');
        if ($label.length) {
            return $label.text().replace('*', '').replace(':', '').trim();
        }
    }

    // Try to find label in same form group
// .parent()
//         .prev()
//         .find('h6 strong')
//         .text()
//         .trim();
    
    
    const $label = $input.parent().prev().find('h6');
    if ($label.length) {
        return $label.text().replace('*', '').trim();
    }

    return $input.attr('placeholder') || $input.attr('name') || 'Field';
}

function isValidEmail(email) {
    const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return re.test(email);
}

function isValidUrl(url) {
    try {
        new URL(url);
        return true;
    } catch {
        return false;
    }
}

function isValidNumber(value) {
    return !isNaN(value) && !isNaN(parseFloat(value));
}

function clearFormValidation(formId) {
    const $form = $('#' + formId);
    $form.find('input, select, textarea').removeClass('validation-error validation-success');
    $form.find('.error-message').hide().text('');
    $(`#${formId}-summary`).hide().removeClass('success error');
}

function showValidationSummary(formId, isValid, errors) {
    const $summary = $(`#${formId}-summary`);
    if (!$summary.length) return;

    $summary.removeClass('success error').show();

    if (isValid) {
        $summary.addClass('success').html(`
                    <i class="fas fa-check-circle mr-2"></i>
                    <strong>Validation Successful!</strong> All fields are properly filled.
                `);
    } else {
        let errorHtml = `
                    <i class="fas fa-exclamation-triangle mr-2"></i>
                    <strong>Validation Failed!</strong> Please fix the following issues:
                    <ul class="mt-2 mb-0">
                `;
        errors.forEach(error => {
            errorHtml += `<li>${error.label}: ${error.message}</li>`;
        });
        errorHtml += '</ul>';
        $summary.addClass('error').html(errorHtml);
    }
}

function validateRegistrationForm(formId) {

    const result = validateForm(formId, {
        showToast: true,
        highlightErrors: true,
        scrollToFirst: true,
        showSummary: true,
        customMessages: {
            'username': 'Username must be provided',
            'terms': 'You must agree to the terms and conditions'
        }
    });
}

function clearAllValidations() {
    ['personalForm', 'registrationForm', 'contactForm'].forEach(formId => {
        clearFormValidation(formId);
    });
    showToast('success', 'All validation states cleared', 'Cleared');
}

// Initialize demo
$(document).ready(function () {
    console.log('Generic Form Validation Demo Ready');
    console.log('Use validateForm(formId, options) to validate any form');
});