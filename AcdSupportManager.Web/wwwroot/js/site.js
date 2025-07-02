// Site-wide JavaScript functionality

// Auto-hide alerts after 5 seconds
document.addEventListener('DOMContentLoaded', function() {
    const alerts = document.querySelectorAll('.alert:not(.alert-danger)');
    alerts.forEach(function(alert) {
        setTimeout(function() {
            if (alert.classList.contains('show')) {
                alert.classList.remove('show');
            }
            setTimeout(function() {
                alert.remove();
            }, 150);
        }, 5000);
    });
});

// Loading spinner for forms
function showLoadingSpinner(element) {
    const spinner = document.querySelector('.loading-spinner');
    if (spinner) {
        spinner.style.display = 'block';
    }
    if (element) {
        element.disabled = true;
        element.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Processing...';
    }
}

function hideLoadingSpinner(element, originalText) {
    const spinner = document.querySelector('.loading-spinner');
    if (spinner) {
        spinner.style.display = 'none';
    }
    if (element) {
        element.disabled = false;
        element.innerHTML = originalText;
    }
}

// Form validation enhancement
function enhanceFormValidation() {
    const forms = document.querySelectorAll('form');
    forms.forEach(function(form) {
        form.addEventListener('submit', function(e) {
            const submitBtn = form.querySelector('button[type="submit"]');
            if (submitBtn) {
                const originalText = submitBtn.innerHTML;
                showLoadingSpinner(submitBtn);
                
                // Restore button after 10 seconds as fallback
                setTimeout(function() {
                    hideLoadingSpinner(submitBtn, originalText);
                }, 10000);
            }
        });
    });
}

// Initialize when document is ready
document.addEventListener('DOMContentLoaded', function() {
    enhanceFormValidation();
});

// Smooth scroll to anchors
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        const href = this.getAttribute('href');
        // Ignore if href is just '#'
        if (href === '#') return;
        e.preventDefault();
        if (href && href.length > 1) {
            const target = document.querySelector(href);
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        }
    });
});

// Toast notification function for future use
function showToast(message, type = 'info', duration = 3000) {
    // Create toast element
    const toast = document.createElement('div');
    toast.className = `alert alert-${type} position-fixed`;
    toast.style.cssText = `
        top: 20px;
        right: 20px;
        z-index: 9999;
        min-width: 300px;
        box-shadow: 0 4px 12px rgba(0,0,0,0.15);
        border-radius: 8px;
        opacity: 0;
        transform: translateX(100%);
        transition: all 0.3s ease;
    `;
    toast.innerHTML = `
        <div class="d-flex align-items-center">
            <div class="flex-grow-1">${message}</div>
            <button type="button" class="btn-close ms-2" aria-label="Close"></button>
        </div>
    `;
    
    // Add to page
    document.body.appendChild(toast);
    
    // Animate in
    setTimeout(() => {
        toast.style.opacity = '1';
        toast.style.transform = 'translateX(0)';
    }, 100);
    
    // Auto remove
    setTimeout(() => {
        toast.style.opacity = '0';
        toast.style.transform = 'translateX(100%)';
        setTimeout(() => {
            if (toast.parentNode) {
                toast.parentNode.removeChild(toast);
            }
        }, 300);
    }, duration);
    
    // Manual close
    toast.querySelector('.btn-close').addEventListener('click', () => {
        toast.style.opacity = '0';
        toast.style.transform = 'translateX(100%)';
        setTimeout(() => {
            if (toast.parentNode) {
                toast.parentNode.removeChild(toast);
            }
        }, 300);
    });
}

// ACD Support Manager - Main JavaScript
// Modern ES6+ JavaScript for component functionality

document.addEventListener('DOMContentLoaded', function() {
    
    // Navbar functionality
    initNavbar();
    
    // Dropdown functionality
    initDropdowns();
    
    // Mobile navigation
    initMobileNavigation();
    
    // Form enhancements
    initForms();
    
    // Animation observers
    initAnimations();
});

// Navbar scroll effect
function initNavbar() {
    const navbar = document.querySelector('.navbar');
    if (!navbar) return;
    
    let lastScrollTop = 0;
    
    window.addEventListener('scroll', function() {
        const scrollTop = window.pageYOffset || document.documentElement.scrollTop;
        
        // Add scrolled class for styling
        if (scrollTop > 50) {
            navbar.classList.add('scrolled');
        } else {
            navbar.classList.remove('scrolled');
        }
        
        lastScrollTop = scrollTop;
    }, { passive: true });
}

// Dropdown functionality
function initDropdowns() {
    const dropdowns = document.querySelectorAll('.user-dropdown');
    
    dropdowns.forEach(dropdown => {
        const toggle = dropdown.querySelector('.user-dropdown-toggle');
        const menu = dropdown.querySelector('.dropdown-menu');
        
        if (!toggle || !menu) return;
        
        // Toggle dropdown on click
        toggle.addEventListener('click', function(e) {
            e.preventDefault();
            e.stopPropagation();
            
            // Close other dropdowns
            dropdowns.forEach(otherDropdown => {
                if (otherDropdown !== dropdown) {
                    otherDropdown.classList.remove('open');
                    const otherMenu = otherDropdown.querySelector('.dropdown-menu');
                    if (otherMenu) otherMenu.classList.remove('show');
                }
            });
            
            // Toggle current dropdown
            dropdown.classList.toggle('open');
            menu.classList.toggle('show');
        });
        
        // Handle dropdown items
        const dropdownItems = menu.querySelectorAll('.dropdown-item');
        dropdownItems.forEach(item => {
            item.addEventListener('click', function() {
                // Close dropdown after item click (unless it's a form)
                if (!item.querySelector('form')) {
                    dropdown.classList.remove('open');
                    menu.classList.remove('show');
                }
            });
        });
    });
    
    // Close dropdowns when clicking outside
    document.addEventListener('click', function(e) {
        if (!e.target.closest('.user-dropdown')) {
            dropdowns.forEach(dropdown => {
                dropdown.classList.remove('open');
                const menu = dropdown.querySelector('.dropdown-menu');
                if (menu) menu.classList.remove('show');
            });
        }
    });
    
    // Close dropdowns on escape key
    document.addEventListener('keydown', function(e) {
        if (e.key === 'Escape') {
            dropdowns.forEach(dropdown => {
                dropdown.classList.remove('open');
                const menu = dropdown.querySelector('.dropdown-menu');
                if (menu) menu.classList.remove('show');
            });
        }
    });
}

// Mobile navigation
function initMobileNavigation() {
    const mobileToggle = document.querySelector('.mobile-toggle');
    const navbarNav = document.querySelector('.navbar-nav');
    
    if (!mobileToggle || !navbarNav) return;
    
    mobileToggle.addEventListener('click', function() {
        navbarNav.classList.toggle('show');
        mobileToggle.classList.toggle('active');
        
        // Add/remove body scroll lock
        if (navbarNav.classList.contains('show')) {
            document.body.style.overflow = 'hidden';
        } else {
            document.body.style.overflow = '';
        }
    });
    
    // Close mobile menu when clicking outside
    document.addEventListener('click', function(e) {
        if (!e.target.closest('.navbar') && navbarNav.classList.contains('show')) {
            navbarNav.classList.remove('show');
            mobileToggle.classList.remove('active');
            document.body.style.overflow = '';
        }
    });
    
    // Close mobile menu on window resize
    window.addEventListener('resize', function() {
        if (window.innerWidth > 768 && navbarNav.classList.contains('show')) {
            navbarNav.classList.remove('show');
            mobileToggle.classList.remove('active');
            document.body.style.overflow = '';
        }
    });
}

// Form enhancements
function initForms() {
    // File input enhancements
    const fileInputs = document.querySelectorAll('.form-file-input');
    fileInputs.forEach(input => {
        const label = input.nextElementSibling;
        const originalText = label.textContent;
        
        input.addEventListener('change', function() {
            const files = this.files;
            if (files.length > 0) {
                const fileName = files.length === 1 ? files[0].name : `${files.length} files selected`;
                label.textContent = fileName;
            } else {
                label.textContent = originalText;
            }
        });
    });
    
    // Switch toggles
    const switches = document.querySelectorAll('.form-switch');
    switches.forEach(switchElement => {
        const input = switchElement.querySelector('.form-switch-input');
        if (input) {
            input.addEventListener('change', function() {
                switchElement.classList.toggle('checked', this.checked);
            });
        }
    });
    
    // Form validation enhancement
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        const inputs = form.querySelectorAll('.form-control');
        
        inputs.forEach(input => {
            input.addEventListener('blur', validateInput);
            input.addEventListener('input', clearValidation);
        });
    });
}

// Input validation
function validateInput(e) {
    const input = e.target;
    const value = input.value.trim();
    
    // Remove existing validation classes
    input.classList.remove('is-valid', 'is-invalid');
    
    // Basic validation
    if (input.hasAttribute('required') && !value) {
        input.classList.add('is-invalid');
        showValidationMessage(input, 'This field is required');
        return false;
    }
    
    // Email validation
    if (input.type === 'email' && value) {
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!emailRegex.test(value)) {
            input.classList.add('is-invalid');
            showValidationMessage(input, 'Please enter a valid email address');
            return false;
        }
    }
    
    // Password validation
    if (input.type === 'password' && value) {
        if (value.length < 6) {
            input.classList.add('is-invalid');
            showValidationMessage(input, 'Password must be at least 6 characters long');
            return false;
        }
    }
    
    // If we get here, the input is valid
    input.classList.add('is-valid');
    hideValidationMessage(input);
    return true;
}

function clearValidation(e) {
    const input = e.target;
    input.classList.remove('is-valid', 'is-invalid');
    hideValidationMessage(input);
}

function showValidationMessage(input, message) {
    hideValidationMessage(input); // Remove existing message
    
    const feedback = document.createElement('div');
    feedback.className = 'invalid-feedback';
    feedback.textContent = message;
    
    input.parentNode.appendChild(feedback);
}

function hideValidationMessage(input) {
    const feedback = input.parentNode.querySelector('.invalid-feedback, .valid-feedback');
    if (feedback) {
        feedback.remove();
    }
}

// Animation observers
function initAnimations() {
    if ('IntersectionObserver' in window) {
        const animatedElements = document.querySelectorAll('[class*="animate-"]');
        
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.style.opacity = '1';
                    entry.target.style.transform = 'none';
                }
            });
        }, {
            threshold: 0.1,
            rootMargin: '50px'
        });
        
        animatedElements.forEach(element => {
            // Initially hide elements
            element.style.opacity = '0';
            observer.observe(element);
        });
    }
}

// Utility functions
function showToast(message, type = 'info') {
    // Simple toast notification
    const toast = document.createElement('div');
    toast.className = `toast toast-${type}`;
    toast.textContent = message;
    
    // Apply styles
    Object.assign(toast.style, {
        position: 'fixed',
        top: '20px',
        right: '20px',
        padding: '12px 24px',
        borderRadius: '8px',
        color: 'white',
        fontWeight: '500',
        zIndex: '9999',
        opacity: '0',
        transform: 'translateX(100%)',
        transition: 'all 0.3s ease',
        maxWidth: '300px'
    });
    
    // Set background color based on type
    const colors = {
        info: '#3b82f6',
        success: '#22c55e',
        warning: '#f59e0b',
        error: '#ef4444'
    };
    toast.style.backgroundColor = colors[type] || colors.info;
    
    document.body.appendChild(toast);
    
    // Animate in
    requestAnimationFrame(() => {
        toast.style.opacity = '1';
        toast.style.transform = 'translateX(0)';
    });
    
    // Auto remove
    setTimeout(() => {
        toast.style.opacity = '0';
        toast.style.transform = 'translateX(100%)';
        setTimeout(() => {
            if (toast.parentNode) {
                toast.parentNode.removeChild(toast);
            }
        }, 300);
    }, 4000);
}

// Loading state management
function showLoading(element) {
    if (element) {
        element.classList.add('loading');
        element.disabled = true;
    }
}

function hideLoading(element) {
    if (element) {
        element.classList.remove('loading');
        element.disabled = false;
    }
}

// Smooth scroll to element
function scrollToElement(selector, offset = 80) {
    const element = document.querySelector(selector);
    if (element) {
        const elementPosition = element.getBoundingClientRect().top + window.pageYOffset;
        const offsetPosition = elementPosition - offset;
        
        window.scrollTo({
            top: offsetPosition,
            behavior: 'smooth'
        });
    }
}

// Copy to clipboard
async function copyToClipboard(text) {
    try {
        await navigator.clipboard.writeText(text);
        showToast('Copied to clipboard!', 'success');
        return true;
    } catch (err) {
        // Fallback for older browsers
        const textArea = document.createElement('textarea');
        textArea.value = text;
        textArea.style.position = 'fixed';
        textArea.style.left = '-999999px';
        textArea.style.top = '-999999px';
        document.body.appendChild(textArea);
        textArea.focus();
        textArea.select();
        
        try {
            document.execCommand('copy');
            showToast('Copied to clipboard!', 'success');
            return true;
        } catch (err) {
            showToast('Failed to copy to clipboard', 'error');
            return false;
        } finally {
            document.body.removeChild(textArea);
        }
    }
}

// File Upload Functionality
document.addEventListener('DOMContentLoaded', function() {
    initFileUpload();
});

function initFileUpload() {
    const uploadModal = document.getElementById('uploadModal');
    if (!uploadModal) return;

    const dropZone = document.getElementById('dropZone');
    const fileInput = document.getElementById('fileInput');
    const uploadForm = document.getElementById('uploadForm');
    const projectSelect = document.getElementById('projectSelect');
    const uploadProgress = document.getElementById('uploadProgress');
    const fileInfo = document.getElementById('fileInfo');

    // Remove existing event listeners to prevent duplicates
    if (uploadForm && uploadForm._submitHandler) {
        uploadForm.removeEventListener('submit', uploadForm._submitHandler);
    }

    // Load projects when modal opens
    uploadModal.addEventListener('show.bs.modal', async function() {
        await loadProjects();
    });

    // Reset form when modal closes
    uploadModal.addEventListener('hidden.bs.modal', function() {
        resetUploadForm();
    });

    // Drag and drop functionality
    if (dropZone && fileInput) {
        ['dragenter', 'dragover', 'dragleave', 'drop'].forEach(eventName => {
            dropZone.addEventListener(eventName, preventDefaults, false);
        });

        ['dragenter', 'dragover'].forEach(eventName => {
            dropZone.addEventListener(eventName, () => dropZone.classList.add('dragover'), false);
        });

        ['dragleave', 'drop'].forEach(eventName => {
            dropZone.addEventListener(eventName, () => dropZone.classList.remove('dragover'), false);
        });

        dropZone.addEventListener('drop', handleDrop, false);
        dropZone.addEventListener('click', () => fileInput.click());
        fileInput.addEventListener('change', handleFileSelect);
    }

    // Form submission - store handler reference to prevent duplicates
    if (uploadForm) {
        const submitHandler = handleUploadSubmit;
        uploadForm._submitHandler = submitHandler;
        uploadForm.addEventListener('submit', submitHandler);
    }
}

function preventDefaults(e) {
    e.preventDefault();
    e.stopPropagation();
}

function handleDrop(e) {
    const dt = e.dataTransfer;
    const files = dt.files;
    if (files.length > 0) {
        const fileInput = document.getElementById('fileInput');
        fileInput.files = files;
        handleFileSelect({ target: fileInput });
    }
}

function handleFileSelect(e) {
    const file = e.target.files[0];
    if (file) {
        displayFileInfo(file);
        validateFile(file);
    }
}

function displayFileInfo(file) {
    const fileInfo = document.getElementById('fileInfo');
    const fileIcon = fileInfo.querySelector('.file-icon');
    const fileName = fileInfo.querySelector('.file-name');
    const fileSize = fileInfo.querySelector('.file-size');

    // Set file icon based on extension
    const extension = file.name.split('.').pop().toLowerCase();
    const iconClass = getFileIconClass(extension);
    fileIcon.className = `file-icon ${iconClass}`;

    fileName.textContent = file.name;
    fileSize.textContent = formatFileSize(file.size);
    fileInfo.style.display = 'block';
}

function getFileIconClass(extension) {
    const iconMap = {
        'zip': 'fas fa-file-archive text-warning',
        'rar': 'fas fa-file-archive text-warning', 
        '7z': 'fas fa-file-archive text-warning',
        'exe': 'fas fa-file-code text-info',
        'msi': 'fas fa-file-code text-info',
        'dll': 'fas fa-cogs text-secondary',
        'pdf': 'fas fa-file-pdf text-danger',
        'txt': 'fas fa-file-alt text-muted',
        'log': 'fas fa-file-alt text-muted',
        'xml': 'fas fa-file-code text-success',
        'config': 'fas fa-file-code text-success',
        'sql': 'fas fa-database text-primary'
    };
    return iconMap[extension] || 'fas fa-file text-secondary';
}

function formatFileSize(bytes) {
    if (bytes === 0) return '0 B';
    const k = 1024;
    const sizes = ['B', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
}

function validateFile(file) {
    const maxSize = 100 * 1024 * 1024; // 100 MB
    const allowedExtensions = ['zip', 'exe', 'msi', 'dll', 'pdf', 'txt', 'log', 'xml', 'config', 'sql'];
    const extension = file.name.split('.').pop().toLowerCase();

    if (file.size > maxSize) {
        showToast('File size exceeds 100 MB limit', 'error');
        return false;
    }

    if (!allowedExtensions.includes(extension)) {
        showToast(`File type '.${extension}' is not allowed`, 'error');
        return false;
    }

    return true;
}

async function loadProjects() {
    try {
        const response = await fetch('/Deployment/GetProjects');
        if (response.ok) {
            const projects = await response.json();
            const projectSelect = document.getElementById('projectSelect');
            
            // Clear existing options except the first one
            projectSelect.innerHTML = '<option value="">Select a project...</option>';
            
            projects.forEach(project => {
                const option = document.createElement('option');
                option.value = project.id;
                option.textContent = project.name;
                projectSelect.appendChild(option);
            });
        }
    } catch (error) {
        showToast('Failed to load projects', 'error');
    }
}

async function handleUploadSubmit(e) {
    e.preventDefault();
    
    // Prevent duplicate submissions
    if (window.uploadInProgress) {
        return;
    }
    window.uploadInProgress = true;
    
    const formData = new FormData(e.target);
    const uploadBtn = document.getElementById('uploadBtn');
    const uploadProgress = document.getElementById('uploadProgress');
    const uploadStatusText = document.getElementById('uploadStatusText');
    const progressBar = uploadProgress ? uploadProgress.querySelector('.progress-bar') : null;

    // Get form values
    const projectId = formData.get('ProjectId');
    const notes = formData.get('Notes');
    
    // Check for file - improved validation
    const fileInput = document.getElementById('fileInput');
    let selectedFile = null;
    
    // First check the file input element
    if (fileInput && fileInput.files && fileInput.files.length > 0) {
        selectedFile = fileInput.files[0];
    }
    
    // If no file in input, check FormData
    if (!selectedFile) {
        const file = formData.get('File');
        if (file && file.size > 0 && file.name && file.name !== '') {
            selectedFile = file;
        }
    }
    
    // Validate required fields
    if (!selectedFile || selectedFile.size === 0) {
        showToast('Please select a file to upload', 'error');
        window.uploadInProgress = false;
        return;
    }

    if (!projectId || projectId === '') {
        showToast('Please select a project', 'error');
        window.uploadInProgress = false;
        return;
    }

    try {
        // Show progress
        if (uploadBtn) uploadBtn.disabled = true;
        if (uploadProgress) uploadProgress.style.display = 'block';
        if (progressBar) progressBar.style.width = '0%';
        if (uploadStatusText) uploadStatusText.textContent = 'Uploading...';

        // Create XMLHttpRequest for progress tracking
        const xhr = new XMLHttpRequest();
        
        xhr.upload.addEventListener('progress', function(e) {
            if (e.lengthComputable) {
                const percentComplete = (e.loaded / e.total) * 100;
                if (progressBar) progressBar.style.width = percentComplete + '%';
                if (uploadStatusText) uploadStatusText.textContent = `Uploading... ${Math.round(percentComplete)}%`;
            }
        });

        const response = await new Promise((resolve, reject) => {
            xhr.onload = () => {
                if (xhr.status >= 200 && xhr.status < 300) {
                    resolve(xhr);
                } else {
                    reject(new Error(`HTTP ${xhr.status}: ${xhr.statusText}`));
                }
            };
            xhr.onerror = () => reject(new Error('Upload failed - network error'));
            xhr.open('POST', '/Deployment/Upload');
            xhr.send(formData);
        });

        let result;
        try {
            result = JSON.parse(response.responseText);
        } catch (parseError) {
            throw new Error('Invalid server response');
        }

        if (result.success) {
            if (progressBar) progressBar.style.width = '100%';
            if (uploadStatusText) uploadStatusText.textContent = 'Upload complete!';
            showToast(result.message || 'File uploaded successfully!', 'success');
            
            // Close modal and refresh after short delay
            setTimeout(() => {
                const modal = bootstrap.Modal.getInstance(document.getElementById('uploadModal'));
                if (modal) modal.hide();
                window.location.reload();
            }, 1500);
        } else {
            throw new Error(result.message || 'Upload failed');
        }

    } catch (error) {
        showToast(error.message || 'Upload failed', 'error');
        if (uploadStatusText) uploadStatusText.textContent = 'Upload failed';
        if (progressBar) progressBar.style.width = '0%';
    } finally {
        if (uploadBtn) uploadBtn.disabled = false;
        window.uploadInProgress = false;
    }
}

function resetUploadForm() {
    const uploadForm = document.getElementById('uploadForm');
    const fileInfo = document.getElementById('fileInfo');
    const uploadProgress = document.getElementById('uploadProgress');

    if (uploadForm) uploadForm.reset();
    if (fileInfo) fileInfo.style.display = 'none';
    if (uploadProgress) uploadProgress.style.display = 'none';
}

// Export functions for global use
window.AcdApp = {
    showToast,
    showLoading,
    hideLoading,
    scrollToElement,
    copyToClipboard,
    initFileUpload,
    resetUploadForm,
    downloadFile,
    deleteFile
};

// Make functions globally available (for onclick handlers)
window.downloadFile = downloadFile;
window.deleteFile = deleteFile;

// File operations functions
function downloadFile(fileId) {
    if (!fileId || fileId === 0 || fileId === '0') {
        showToast('Invalid file ID', 'error');
        return;
    }
    
    // Create a temporary link to trigger download
    const downloadUrl = `/Deployment/Download/${fileId}`;
    
    const link = document.createElement('a');
    link.href = downloadUrl;
    link.download = ''; // This will use the filename from the server
    link.style.display = 'none';
    
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}

async function deleteFile(fileId, fileName) {
    if (!fileId || fileId === 0 || fileId === '0') {
        showToast('Invalid file ID', 'error');
        return;
    }
    
    // Show confirmation dialog
    const confirmed = confirm(`Are you sure you want to delete "${fileName}"?`);
    if (!confirmed) {
        return;
    }
    
    try {
        const deleteUrl = `/Deployment/Delete/${fileId}`;
        
        const response = await fetch(deleteUrl, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-Requested-With': 'XMLHttpRequest',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value
            }
        });
        
        if (response.ok) {
            const result = await response.json();
            if (result.success) {
                showToast(result.message || 'File deleted successfully', 'success');
                // Refresh the page to update the file list
                setTimeout(() => {
                    window.location.reload();
                }, 1000);
            } else {
                showToast(result.message || 'Delete failed', 'error');
            }
        } else {
            throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }
    } catch (error) {
        showToast(error.message || 'Delete failed', 'error');
    }
} 