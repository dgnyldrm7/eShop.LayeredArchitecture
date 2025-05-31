/**
 * User Authentication JavaScript - Modern Interactive Features
 * White Minimal Modern Theme with Enhanced User Experience
 */

(function() {
    'use strict';    // Initialize when DOM is loaded
    document.addEventListener('DOMContentLoaded', function() {
        initializeAuthFeatures();
        initUserDropdown();
    });

    function initializeAuthFeatures() {
        setupRippleEffects();
        setupPasswordStrength();
        setupFormValidation();
        setupEntranceAnimations();
    }

    // Button Ripple Effects
    function setupRippleEffects() {
        const buttons = document.querySelectorAll('.btn');
        
        buttons.forEach(button => {
            button.addEventListener('click', function(e) {
                createRipple(e, this);
            });
        });
    }

    function createRipple(event, element) {
        const ripple = element.querySelector('.btn-ripple');
        if (!ripple) return;

        const rect = element.getBoundingClientRect();
        const size = Math.max(rect.width, rect.height);
        const x = event.clientX - rect.left - size / 2;
        const y = event.clientY - rect.top - size / 2;

        ripple.style.width = ripple.style.height = size + 'px';
        ripple.style.left = x + 'px';
        ripple.style.top = y + 'px';
        ripple.style.transform = 'scale(0)';
        ripple.style.animation = 'ripple 0.6s linear';

        setTimeout(() => {
            ripple.style.animation = '';
        }, 600);
    }    // Password Strength Indicator
    function setupPasswordStrength() {
        const passwordInput = document.getElementById('RegisterData_Password');
        const confirmPasswordInput = document.getElementById('RegisterData_ConfirmPassword');
        
        if (!passwordInput) return;

        const strengthBar = document.getElementById('password-strength');
        const strengthText = document.getElementById('password-strength-text');

        if (!strengthBar || !strengthText) return;

        passwordInput.addEventListener('input', function() {
            const strength = calculatePasswordStrength(this.value);
            updatePasswordStrength(strength, strengthBar, strengthText);
            
            // FluentValidation entegrasyonu için real-time validation
            validatePasswordRealTime(this.value);
        });

        // Add confirm password validation
        if (confirmPasswordInput) {
            confirmPasswordInput.addEventListener('input', function() {
                validateConfirmPassword(passwordInput.value, this.value);
            });
        }
    }

    function validatePasswordRealTime(password) {
        const passwordInput = document.getElementById('RegisterData_Password');
        const confirmInput = document.getElementById('RegisterData_ConfirmPassword');
        
        if (!passwordInput) return;

        // Clear previous validation messages
        clearValidationErrors(passwordInput);
        
        const errors = [];
        
        if (password.length < 8) {
            errors.push('Şifre en az 8 karakter olmalıdır');
        }
        
        if (!/[A-Z]/.test(password)) {
            errors.push('Şifre en az bir büyük harf içermelidir');
        }
        
        if (!/[a-z]/.test(password)) {
            errors.push('Şifre en az bir küçük harf içermelidir');
        }
        
        if (!/\d/.test(password)) {
            errors.push('Şifre en az bir rakam içermelidir');
        }
        
        if (!/[@$!%*?&]/.test(password)) {
            errors.push('Şifre en az bir özel karakter içermelidir (@$!%*?&)');
        }
        
        // Show validation errors
        if (errors.length > 0 && password.length > 0) {
            showValidationErrors(passwordInput, errors);
        }
        
        // Validate confirm password if it has value
        if (confirmInput && confirmInput.value) {
            validateConfirmPassword(password, confirmInput.value);
        }
    }

    function validateConfirmPassword(password, confirmPassword) {
        const confirmInput = document.getElementById('RegisterData_ConfirmPassword');
        if (!confirmInput) return;
        
        clearValidationErrors(confirmInput);
        
        if (password !== confirmPassword) {
            showValidationErrors(confirmInput, ['Şifreler eşleşmiyor']);
        }
    }

    function showValidationErrors(input, errors) {
        input.classList.add('error');
        input.style.borderColor = '#ef4444';
        
        // Remove existing error messages
        const existingErrors = input.parentElement.querySelectorAll('.client-validation-error');
        existingErrors.forEach(error => error.remove());
        
        // Add new error messages
        errors.forEach(error => {
            const errorElement = document.createElement('span');
            errorElement.className = 'client-validation-error form-error';
            errorElement.textContent = error;
            input.parentElement.appendChild(errorElement);
        });
    }

    function clearValidationErrors(input) {
        input.classList.remove('error');
        input.style.borderColor = '';
        
        const existingErrors = input.parentElement.querySelectorAll('.client-validation-error');
        existingErrors.forEach(error => error.remove());
    }

    function calculatePasswordStrength(password) {
        let score = 0;
        let feedback = '';

        if (password.length === 0) {
            return { score: 0, text: 'Şifre gücü', color: '#e5e7eb' };
        }

        // Length check
        if (password.length >= 8) score += 20;
        if (password.length >= 12) score += 10;

        // Character variety checks
        if (/[a-z]/.test(password)) score += 20;
        if (/[A-Z]/.test(password)) score += 20;
        if (/[0-9]/.test(password)) score += 15;
        if (/[^A-Za-z0-9]/.test(password)) score += 15;

        // Determine strength level
        if (score < 30) {
            feedback = 'Zayıf';
            return { score: score, text: feedback, color: '#ef4444' };
        } else if (score < 60) {
            feedback = 'Orta';
            return { score: score, text: feedback, color: '#f59e0b' };
        } else if (score < 80) {
            feedback = 'İyi';
            return { score: score, text: feedback, color: '#10b981' };
        } else {
            feedback = 'Güçlü';
            return { score: score, text: feedback, color: '#059669' };
        }
    }

    function updatePasswordStrength(strength, strengthBar, strengthText) {
        strengthBar.style.width = strength.score + '%';
        strengthBar.style.backgroundColor = strength.color;
        strengthText.textContent = strength.text;
        strengthText.style.color = strength.color;
    }

    // Form Validation Enhancement
    function setupFormValidation() {
        const forms = document.querySelectorAll('.auth-form');
        
        forms.forEach(form => {
            const inputs = form.querySelectorAll('.form-input');
            
            inputs.forEach(input => {
                input.addEventListener('blur', function() {
                    validateField(this);
                });

                input.addEventListener('input', function() {
                    if (this.classList.contains('error')) {
                        validateField(this);
                    }
                });
            });

            form.addEventListener('submit', function(e) {
                let isValid = true;
                
                inputs.forEach(input => {
                    if (!validateField(input)) {
                        isValid = false;
                    }
                });

                if (!isValid) {
                    e.preventDefault();
                    const firstError = form.querySelector('.form-input.error');
                    if (firstError) {
                        firstError.focus();
                        scrollToElement(firstError);
                    }
                }
            });
        });
    }

    function validateField(input) {
        const value = input.value.trim();
        let isValid = true;

        // Remove previous error state
        input.classList.remove('error');

        // Basic validation
        if (input.hasAttribute('required') && !value) {
            isValid = false;
        }

        // Email validation
        if (input.type === 'email' && value) {
            const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            if (!emailRegex.test(value)) {
                isValid = false;
            }
        }

        // Add error state if invalid
        if (!isValid) {
            input.classList.add('error');
            input.style.borderColor = '#ef4444';
        } else {
            input.style.borderColor = '#10b981';
            setTimeout(() => {
                if (!input.classList.contains('error')) {
                    input.style.borderColor = '';
                }
            }, 2000);
        }

        return isValid;
    }

    // Entrance Animations
    function setupEntranceAnimations() {
        const authCard = document.querySelector('.auth-card');
        if (authCard) {
            authCard.style.opacity = '0';
            authCard.style.transform = 'translateY(30px)';
            
            setTimeout(() => {
                authCard.style.transition = 'all 0.6s ease-out';
                authCard.style.opacity = '1';
                authCard.style.transform = 'translateY(0)';
            }, 100);
        }

        // Animate form elements with stagger
        const formGroups = document.querySelectorAll('.form-group');
        formGroups.forEach((group, index) => {
            group.style.opacity = '0';
            group.style.transform = 'translateY(20px)';
            
            setTimeout(() => {
                group.style.transition = 'all 0.4s ease-out';
                group.style.opacity = '1';
                group.style.transform = 'translateY(0)';
            }, 200 + (index * 100));
        });
    }

    // Utility Functions
    function scrollToElement(element) {
        element.scrollIntoView({
            behavior: 'smooth',
            block: 'center'
        });    }

    // Global Functions (accessible from HTML)
    window.togglePassword = function(inputId) {
        const input = document.getElementById(inputId);
        if (!input) return;
        
        const passwordWrapper = input.closest('.password-input-wrapper');
        if (!passwordWrapper) return;
        
        const icon = passwordWrapper.querySelector('.password-toggle i');
        if (!icon) return;
        
        if (input.type === 'password') {
            input.type = 'text';
            icon.className = 'fas fa-eye-slash';
        } else {
            input.type = 'password';
            icon.className = 'fas fa-eye';
        }    };    // Phone number formatting (Turkish format)
    const phoneInput = document.getElementById('RegisterData_PhoneNumber');
    if (phoneInput) {
        phoneInput.addEventListener('input', function(e) {
            // Get only digits from input
            let digits = e.target.value.replace(/\D/g, '');
            
            // Remove country code if entered (90)
            if (digits.startsWith('90')) {
                digits = digits.substring(2);
            }
            
            // Limit to 10 digits (Turkish mobile number length)
            if (digits.length > 10) {
                digits = digits.substring(0, 10);
            }
            
            // Format the number progressively
            let formatted = '';
            if (digits.length > 0) {
                // Always start with +90
                formatted = '+90';
                
                if (digits.length >= 1) {
                    // Add opening parenthesis and first digit(s)
                    formatted += ' (' + digits.substring(0, Math.min(3, digits.length));
                    
                    if (digits.length >= 4) {
                        // Close parenthesis and add space, then next 3 digits
                        formatted += ') ' + digits.substring(3, Math.min(6, digits.length));
                        
                        if (digits.length >= 7) {
                            // Add space and next 2 digits
                            formatted += ' ' + digits.substring(6, Math.min(8, digits.length));
                            
                            if (digits.length >= 9) {
                                // Add space and last 2 digits
                                formatted += ' ' + digits.substring(8, Math.min(10, digits.length));
                            }
                        }
                    } else if (digits.length === 3) {
                        // Just close the parenthesis if exactly 3 digits
                        formatted += ')';
                    }
                }
            }
            
            e.target.value = formatted;
        });

        // Set placeholder
        phoneInput.placeholder = '+90 (555) 123 45 67';
    }    // User Dropdown Menu Functions
    function initUserDropdown() {
        console.log('Initializing user dropdown...');
        
        // Wait a bit to ensure DOM is fully loaded
        setTimeout(() => {
            const userDropdownContainer = document.querySelector('.user-dropdown-container');
            const userDropdownBtn = document.querySelector('.user-dropdown-btn');
            const dropdownMenu = document.querySelector('.user-dropdown-menu');

            console.log('Dropdown elements found:', {
                container: !!userDropdownContainer,
                button: !!userDropdownBtn,
                menu: !!dropdownMenu
            });

            if (!userDropdownContainer || !userDropdownBtn || !dropdownMenu) {
                console.log('Some dropdown elements not found, retrying in 500ms...');
                setTimeout(initUserDropdown, 500);
                return;
            }

            console.log('Dropdown elements found, setting up events');

            // Remove any existing active class to reset state
            userDropdownContainer.classList.remove('active');

            // Close dropdown when clicking outside
            document.addEventListener('click', function(e) {
                if (!userDropdownContainer.contains(e.target)) {
                    userDropdownContainer.classList.remove('active');
                    console.log('Dropdown closed by outside click');
                }
            });

            // Close dropdown on escape key
            document.addEventListener('keydown', function(e) {
                if (e.key === 'Escape') {
                    userDropdownContainer.classList.remove('active');
                    console.log('Dropdown closed by escape key');
                }
            });

            // Listen for window resize to reinitialize if needed
            let resizeTimeout;
            window.addEventListener('resize', function() {
                clearTimeout(resizeTimeout);
                resizeTimeout = setTimeout(() => {
                    console.log('Window resized, checking dropdown...');
                    // Close any open dropdown
                    userDropdownContainer.classList.remove('active');
                }, 250);
            });

            console.log('User dropdown initialized successfully');
        }, 100);
    }

    // Global function for the onclick handler
    window.toggleUserDropdown = function(event) {
        event.preventDefault();
        event.stopPropagation();
        
        console.log('Toggle dropdown called');
        
        const userDropdownContainer = document.querySelector('.user-dropdown-container');
        if (userDropdownContainer) {
            const wasActive = userDropdownContainer.classList.contains('active');
            userDropdownContainer.classList.toggle('active');
            const isNowActive = userDropdownContainer.classList.contains('active');
            
            console.log('Dropdown state changed:', {
                wasActive: wasActive,
                isNowActive: isNowActive,
                element: userDropdownContainer
            });
        } else {
            console.error('User dropdown container not found!');
        }
        
        return false;
    };

    // Reinitialize dropdown on DOM changes (for responsive behavior)
    function reinitDropdownOnMediaChange() {
        if (window.matchMedia) {
            const mediaQuery = window.matchMedia('(max-width: 768px)');
            mediaQuery.addListener(function(mq) {
                console.log('Media query changed:', mq.matches ? 'mobile' : 'desktop');
                // Small delay to let CSS changes apply
                setTimeout(() => {
                    initUserDropdown();
                }, 100);
            });
        }
    }

    // Call reinit function
    reinitDropdownOnMediaChange();

})();
