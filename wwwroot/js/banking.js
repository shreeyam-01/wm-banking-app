// WM Secure Digital Banking Client Interactions

document.addEventListener('DOMContentLoaded', function () {
    // 1. Auto-dismiss temporary alerts after 6 seconds
    const alerts = document.querySelectorAll('.alert-dismissible');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            if (bsAlert) {
                bsAlert.close();
            }
        }, 6000);
    });

    // 2. Copy AI Suggested Response to clipboard
    const copyBtn = document.getElementById('btnCopySuggestedResponse');
    if (copyBtn) {
        copyBtn.addEventListener('click', function () {
            const responseText = document.getElementById('suggestedResponseText');
            if (responseText) {
                navigator.clipboard.writeText(responseText.innerText.trim()).then(function () {
                    const originalHtml = copyBtn.innerHTML;
                    copyBtn.innerHTML = '<i class="bi bi-check2-circle me-1"></i> Copied to Clipboard!';
                    copyBtn.classList.remove('btn-outline-primary');
                    copyBtn.classList.add('btn-success');

                    setTimeout(function () {
                        copyBtn.innerHTML = originalHtml;
                        copyBtn.classList.remove('btn-success');
                        copyBtn.classList.add('btn-outline-primary');
                    }, 2500);
                }).catch(function (err) {
                    console.error('Failed to copy: ', err);
                });
            }
        });
    }

    // 3. Quick Fill Demo Credentials
    window.fillCredentials = function (email, password) {
        const emailInput = document.getElementById('Email');
        const passInput = document.getElementById('Password');
        if (emailInput && passInput) {
            emailInput.value = email;
            passInput.value = password;
        }
    };
});
