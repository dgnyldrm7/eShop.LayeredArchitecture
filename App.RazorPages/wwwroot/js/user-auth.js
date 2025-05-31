/**
 * User Authentication JavaScript - Modern Interactive Features
 * White Minimal Modern Theme with Enhanced User Experience
 */

(function() {
    'use strict';

    // Initialize when DOM is loaded
    document.addEventListener('DOMContentLoaded', function() {
        initializeAuthFeatures();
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
    }

    // Password Strength Indicator
    function setupPasswordStrength() {
        const passwordInput = document.getElementById('RegisterData_Password');
        if (!passwordInput) return;

        const strengthBar = document.getElementById('password-strength');
        const strengthText = document.getElementById('password-strength-text');

        if (!strengthBar || !strengthText) return;

        passwordInput.addEventListener('input', function() {
            const strength = calculatePasswordStrength(this.value);
            updatePasswordStrength(strength, strengthBar, strengthText);
        });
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
        });
    }

    // Global Functions (accessible from HTML)
    window.togglePassword = function(inputId) {
        const input = document.getElementById(inputId);
        const icon = input.parentElement.querySelector('.password-toggle i');
        
        if (input.type === 'password') {
            input.type = 'text';
            icon.className = 'fas fa-eye-slash';
        } else {
            input.type = 'password';
            icon.className = 'fas fa-eye';
        }
    };

    // Phone number formatting (Turkish format)
    const phoneInput = document.getElementById('RegisterData_PhoneNumber');
    if (phoneInput) {
        phoneInput.addEventListener('input', function(e) {
            let value = e.target.value.replace(/\D/g, '');
            
            if (value.startsWith('90')) {
                value = value.substring(2);
            }
            
            if (value.length > 0) {
                if (value.length <= 3) {
                    value = value;
                } else if (value.length <= 6) {
                    value = value.substring(0, 3) + ' ' + value.substring(3);
                } else if (value.length <= 8) {
                    value = value.substring(0, 3) + ' ' + value.substring(3, 6) + ' ' + value.substring(6);
                } else {
                    value = value.substring(0, 3) + ' ' + value.substring(3, 6) + ' ' + value.substring(6, 8) + ' ' + value.substring(8, 10);
                }
                
                value = '+90 (' + value.substring(0, 3) + ') ' + value.substring(4);
            }
            
            e.target.value = value;
        });
    }

})();
