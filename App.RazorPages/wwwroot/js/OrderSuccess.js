/* ===================================
   SUCCESS ORDER PAGE — Script
   =================================== */

// ─── TOGGLE COLLAPSIBLE CARDS ───
function toggleCard(headerEl) {
    const card = headerEl.closest('.collapsible');
    if (!card) return;
    card.classList.toggle('open');

    // Recalculate progress bar if delivery card is toggled
    setTimeout(() => initProgressBar(), 400);
}

// ─── CONFETTI ANIMATION ───
class ConfettiCannon {
    constructor(canvas) {
        this.canvas = canvas;
        this.ctx = canvas.getContext('2d');
        this.particles = [];
        this.animating = false;
        this.resize();
        window.addEventListener('resize', () => this.resize());
    }

    resize() {
        this.canvas.width = window.innerWidth;
        this.canvas.height = window.innerHeight;
    }

    createParticle(x, y) {
        const colors = [
            '#16a34a', '#22c55e', '#059669',
            '#d97706', '#f59e0b', '#eab308',
            '#2563eb', '#3b82f6',
            '#7c3aed', '#8b5cf6',
            '#db2777', '#ec4899',
            '#e11d48', '#06b6d4'
        ];
        return {
            x,
            y,
            vx: (Math.random() - 0.5) * 18,
            vy: Math.random() * -22 - 8,
            gravity: 0.4,
            color: colors[Math.floor(Math.random() * colors.length)],
            size: Math.random() * 8 + 3,
            rotation: Math.random() * 360,
            rotationSpeed: (Math.random() - 0.5) * 12,
            opacity: 1,
            decay: Math.random() * 0.015 + 0.005,
            shape: Math.random() > 0.5 ? 'rect' : 'circle',
            wobble: Math.random() * 10,
            wobbleSpeed: Math.random() * 0.1 + 0.05
        };
    }

    burst(x, y, count = 80) {
        for (let i = 0; i < count; i++) {
            this.particles.push(this.createParticle(x, y));
        }
        if (!this.animating) {
            this.animating = true;
            this.animate();
        }
    }

    fullScreenBurst() {
        const cx = this.canvas.width / 2;
        const cy = this.canvas.height * 0.3;
        this.burst(cx, cy, 120);
        setTimeout(() => this.burst(cx * 0.3, cy * 0.8, 60), 200);
        setTimeout(() => this.burst(cx * 1.7, cy * 0.8, 60), 400);
    }

    animate() {
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);

        this.particles.forEach((p, index) => {
            p.vy += p.gravity;
            p.x += p.vx + Math.sin(p.wobble) * 0.5;
            p.y += p.vy;
            p.rotation += p.rotationSpeed;
            p.wobble += p.wobbleSpeed;
            p.opacity -= p.decay;
            p.vx *= 0.99;

            if (p.opacity <= 0) {
                this.particles.splice(index, 1);
                return;
            }

            this.ctx.save();
            this.ctx.translate(p.x, p.y);
            this.ctx.rotate((p.rotation * Math.PI) / 180);
            this.ctx.globalAlpha = p.opacity;
            this.ctx.fillStyle = p.color;

            if (p.shape === 'rect') {
                this.ctx.fillRect(-p.size / 2, -p.size / 4, p.size, p.size / 2);
            } else {
                this.ctx.beginPath();
                this.ctx.arc(0, 0, p.size / 2, 0, Math.PI * 2);
                this.ctx.fill();
            }

            this.ctx.restore();
        });

        if (this.particles.length > 0) {
            requestAnimationFrame(() => this.animate());
        } else {
            this.animating = false;
            this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
        }
    }
}

// ─── SCROLL ANIMATIONS ───
function initScrollAnimations() {
    const observer = new IntersectionObserver(
        (entries) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    entry.target.classList.add('visible');
                }
            });
        },
        { threshold: 0.1, rootMargin: '0px 0px -40px 0px' }
    );

    document.querySelectorAll('.animate-on-scroll').forEach((el) => {
        observer.observe(el);
    });
}

// ─── COPY ORDER NUMBER ───
function initCopyOrderNumber() {
    const copyable = document.querySelector('.copyable');
    if (!copyable) return;

    copyable.addEventListener('click', async () => {
        const orderNum = copyable.getAttribute('data-copy');
        if (!orderNum) return;

        try {
            await navigator.clipboard.writeText(orderNum);
            showCopyTooltip(copyable, 'Kopyalandı!');
        } catch {
            // Fallback
            const ta = document.createElement('textarea');
            ta.value = orderNum;
            document.body.appendChild(ta);
            ta.select();
            document.execCommand('copy');
            document.body.removeChild(ta);
            showCopyTooltip(copyable, 'Kopyalandı!');
        }
    });
}

function showCopyTooltip(el, text) {
    let tooltip = el.querySelector('.copy-tooltip');
    if (!tooltip) {
        tooltip = document.createElement('span');
        tooltip.className = 'copy-tooltip';
        el.style.position = 'relative';
        el.appendChild(tooltip);
    }
    tooltip.textContent = text;
    tooltip.classList.add('show');

    setTimeout(() => tooltip.classList.remove('show'), 1500);
}

// ─── COUNTDOWN TIMER ───
function initCountdown() {
    const daysEl = document.getElementById('cd-days');
    const hoursEl = document.getElementById('cd-hours');
    const minsEl = document.getElementById('cd-mins');
    const secsEl = document.getElementById('cd-secs');

    if (!daysEl) return;

    // Target: 3 days from now
    const target = new Date();
    target.setDate(target.getDate() + 3);
    target.setHours(14, 0, 0, 0);

    function update() {
        const now = new Date();
        let diff = target - now;
        if (diff < 0) diff = 0;

        const days = Math.floor(diff / (1000 * 60 * 60 * 24));
        const hours = Math.floor((diff / (1000 * 60 * 60)) % 24);
        const mins = Math.floor((diff / (1000 * 60)) % 60);
        const secs = Math.floor((diff / 1000) % 60);

        daysEl.textContent = String(days).padStart(2, '0');
        hoursEl.textContent = String(hours).padStart(2, '0');
        minsEl.textContent = String(mins).padStart(2, '0');
        secsEl.textContent = String(secs).padStart(2, '0');
    }

    update();
    setInterval(update, 1000);
}

// ─── PROGRESS BAR ANIMATION ───
function initProgressBar() {
    const fill = document.querySelector('.progress-bar-fill');
    if (!fill) return;

    const steps = document.querySelectorAll('.tracker-step');
    const completedSteps = document.querySelectorAll('.tracker-step.completed').length;
    const activeSteps = document.querySelectorAll('.tracker-step.active').length;

    const totalSteps = steps.length - 1;
    const progress = (completedSteps + activeSteps * 0.5) / totalSteps;

    // Calculate width
    const tracker = document.querySelector('.progress-tracker');
    const trackerWidth = tracker.offsetWidth - 48; // subtract padding
    const fillWidth = trackerWidth * progress;

    setTimeout(() => {
        fill.style.width = fillWidth + 'px';
    }, 500);
}

// ─── SPARKLE EFFECT ON TOTAL PRICE ───
function addSparkleEffect() {
    const totalValue = document.querySelector('.payment-row.total .pay-value');
    if (!totalValue) return;

    totalValue.addEventListener('mouseenter', () => {
        totalValue.style.transform = 'scale(1.05)';
        totalValue.style.transition = 'transform 0.3s ease';
    });

    totalValue.addEventListener('mouseleave', () => {
        totalValue.style.transform = 'scale(1)';
    });
}

// ─── INIT ───
document.addEventListener('DOMContentLoaded', () => {
    // Confetti
    const canvas = document.getElementById('confetti-canvas');
    if (canvas) {
        const confetti = new ConfettiCannon(canvas);
        setTimeout(() => confetti.fullScreenBurst(), 600);
        // Second burst for extra joy
        setTimeout(() => confetti.fullScreenBurst(), 2000);
    }

    // Scroll animations
    initScrollAnimations();

    // Copy order number
    initCopyOrderNumber();

    // Countdown
    initCountdown();

    // Progress bar
    initProgressBar();

    // Sparkle effect
    addSparkleEffect();

    // Recalculate progress bar on resize
    window.addEventListener('resize', () => {
        initProgressBar();
    });
});
