// Theme Management System
class ThemeManager {
    constructor() {
        this.currentTheme = 'default';
        this.init();
    }

    async init() {
        // Load user's saved theme on page load (await)
        await this.loadUserTheme();
        // Set up theme change listeners
        this.setupThemeListeners();
        // Apply theme to document (kullanıcı teması yüklendikten sonra)
        this.applyTheme(this.currentTheme);
    }

    async loadUserTheme() {
        try {
            if (typeof userAuthenticated !== 'undefined' && userAuthenticated) {
                const response = await fetch('/Profile/GetUserTheme');
                if (response.ok) {
                    const data = await response.json();
                    this.currentTheme = data.theme || 'default';
                } else {
                    // Fallback to localStorage for non-authenticated users
                    this.currentTheme = localStorage.getItem('theme') || 'default';
                }
            } else {
                // Use localStorage for non-authenticated users
                this.currentTheme = localStorage.getItem('theme') || 'default';
            }
        } catch (error) {
            console.warn('Failed to load user theme, using default:', error);
            this.currentTheme = localStorage.getItem('theme') || 'default';
        }
    }

    setupThemeListeners() {
        // Listen for theme selection changes in Settings page
        const themeSelect = document.getElementById('themeSelect');
        if (themeSelect) {
            themeSelect.addEventListener('change', (e) => {
                this.changeTheme(e.target.value);
            });
        }

        // Listen for theme buttons if they exist
        document.querySelectorAll('[data-theme-btn]').forEach(btn => {
            btn.addEventListener('click', (e) => {
                const theme = e.target.getAttribute('data-theme-btn');
                this.changeTheme(theme);
            });
        });

        // Listen for theme cards in settings
        document.querySelectorAll('.theme-card').forEach(card => {
            card.addEventListener('click', (e) => {
                const theme = card.getAttribute('data-theme');
                if (theme) {
                    this.changeTheme(theme);
                }
            });
        });
    }

    async changeTheme(newTheme) {
        if (newTheme === this.currentTheme) return;

        try {
            // Update theme in database if user is authenticated
            if (typeof userAuthenticated !== 'undefined' && userAuthenticated) {
                const response = await fetch('/Profile/UpdateTheme', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/x-www-form-urlencoded',
                        'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
                    },
                    body: `theme=${encodeURIComponent(newTheme)}`
                });

                if (response.ok) {
                    const result = await response.json();
                    if (result.success) {
                        this.currentTheme = newTheme;
                        this.applyTheme(newTheme);
                        this.updateThemeUI();
                        this.showThemeChangeSuccess();
                        
                        // Also save to localStorage as backup
                        localStorage.setItem('theme', newTheme);
                    } else {
                        throw new Error(result.message || 'Failed to update theme');
                    }
                } else {
                    throw new Error('Server error while updating theme');
                }
            } else {
                // For non-authenticated users, just use localStorage
                this.currentTheme = newTheme;
                localStorage.setItem('theme', newTheme);
                this.applyTheme(newTheme);
                this.updateThemeUI();
                this.showThemeChangeSuccess();
            }
        } catch (error) {
            console.error('Failed to change theme:', error);
            this.showThemeChangeError(error.message);
        }
    }

    applyTheme(theme) {
        // Remove existing theme attributes
        document.documentElement.removeAttribute('data-theme');
        
        // Apply new theme
        if (theme !== 'default') {
            document.documentElement.setAttribute('data-theme', theme);
        }
        
        // Trigger custom event for other components that might need to react
        window.dispatchEvent(new CustomEvent('themeChanged', { 
            detail: { theme: theme } 
        }));
    }

    updateThemeUI() {
        // Update theme select dropdown
        const themeSelect = document.getElementById('themeSelect');
        if (themeSelect) {
            themeSelect.value = this.currentTheme;
        }

        // Update theme cards
        document.querySelectorAll('.theme-card').forEach(card => {
            const cardTheme = card.getAttribute('data-theme');
            if (cardTheme === this.currentTheme) {
                card.classList.add('selected');
            } else {
                card.classList.remove('selected');
            }
        });

        // Update theme buttons
        document.querySelectorAll('[data-theme-btn]').forEach(btn => {
            const btnTheme = btn.getAttribute('data-theme-btn');
            if (btnTheme === this.currentTheme) {
                btn.classList.add('active');
            } else {
                btn.classList.remove('active');
            }
        });
    }

    showThemeChangeSuccess() {
        // Show success notification if toastr is available
        if (typeof toastr !== 'undefined') {
            toastr.success('Theme updated successfully!');
        } else {
            // Fallback to simple alert or custom notification
            console.log('Theme updated successfully!');
        }
    }

    showThemeChangeError(message) {
        // Show error notification if toastr is available
        if (typeof toastr !== 'undefined') {
            toastr.error(`Failed to update theme: ${message}`);
        } else {
            // Fallback to simple alert
            alert(`Failed to update theme: ${message}`);
        }
    }

    // Public method to get current theme
    getCurrentTheme() {
        return this.currentTheme;
    }

    // Public method to get available themes
    getAvailableThemes() {
        return ['default', 'dark', 'colorful'];
    }

    // Public method to check if a theme is valid
    isValidTheme(theme) {
        return this.getAvailableThemes().includes(theme);
    }
}

// Theme Previewer for Settings page
class ThemePreviewer {
    constructor() {
        this.originalTheme = null;
        this.previewMode = false;
    }

    startPreview(theme) {
        if (!this.previewMode) {
            this.originalTheme = window.themeManager.getCurrentTheme();
            this.previewMode = true;
        }
        
        window.themeManager.applyTheme(theme);
        this.showPreviewControls();
    }

    applyPreview() {
        if (this.previewMode) {
            const currentTheme = document.documentElement.getAttribute('data-theme') || 'default';
            window.themeManager.changeTheme(currentTheme);
            this.endPreview();
        }
    }

    cancelPreview() {
        if (this.previewMode && this.originalTheme) {
            window.themeManager.applyTheme(this.originalTheme);
            this.endPreview();
        }
    }

    endPreview() {
        this.previewMode = false;
        this.originalTheme = null;
        this.hidePreviewControls();
    }

    showPreviewControls() {
        const controls = document.getElementById('theme-preview-controls');
        if (controls) {
            controls.style.display = 'block';
        }
    }

    hidePreviewControls() {
        const controls = document.getElementById('theme-preview-controls');
        if (controls) {
            controls.style.display = 'none';
        }
    }
}

// Initialize theme management when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    // Initialize theme manager
    window.themeManager = new ThemeManager();
    window.themePreviewer = new ThemePreviewer();
    
    // Auto-detect system theme preference if supported
    if (window.matchMedia) {
        const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');
        
        // Only apply auto-detection for new users without saved preference
        if (!localStorage.getItem('theme') && typeof userAuthenticated === 'undefined') {
            const preferredTheme = mediaQuery.matches ? 'dark' : 'default';
            window.themeManager.changeTheme(preferredTheme);
        }
        
        // Listen for system theme changes
        mediaQuery.addEventListener('change', function(e) {
            // Only auto-switch if user hasn't manually set a theme
            if (!localStorage.getItem('theme-user-set')) {
                const newTheme = e.matches ? 'dark' : 'default';
                window.themeManager.changeTheme(newTheme);
            }
        });
    }
    
    console.log('Theme management initialized');
});

// Export for external use
window.ThemeManager = ThemeManager;
window.ThemePreviewer = ThemePreviewer; 