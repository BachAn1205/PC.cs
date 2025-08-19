document.addEventListener('DOMContentLoaded', function () {
    const cartLinks = document.querySelectorAll('a[href="Cart.html"]');

    cartLinks.forEach(link => {
        link.addEventListener('click', function (event) {
            const isLoggedIn = localStorage.getItem('isLoggedIn') === 'true';

            if (!isLoggedIn) {
                event.preventDefault();
                showLoginAlert();
            }
        });
    });

    function showLoginAlert() {
        // Remove any existing alert
        const existingAlert = document.querySelector('.login-alert-toast');
        if (existingAlert) {
            existingAlert.remove();
        }

        // Create the alert element
        const alertDiv = document.createElement('div');
        alertDiv.className = 'login-alert-toast';
        alertDiv.textContent = 'Bạn cần đăng nhập thì mới có thể truy cập vào giỏ hàng';

        // Style the alert
        Object.assign(alertDiv.style, {
            position: 'fixed',
            top: '20px',
            right: '20px',
            backgroundColor: '#dc3545',
            color: 'white',
            padding: '15px 20px',
            borderRadius: '5px',
            zIndex: '1050',
            boxShadow: '0 2px 10px rgba(0,0,0,0.2)',
            opacity: '0',
            transition: 'opacity 0.5s, transform 0.5s',
            transform: 'translateX(100%)'
        });

        document.body.appendChild(alertDiv);

        // Animate in
        setTimeout(() => {
            alertDiv.style.opacity = '1';
            alertDiv.style.transform = 'translateX(0)';
        }, 10);

        // Animate out and remove after 5 seconds
        setTimeout(() => {
            alertDiv.style.opacity = '0';
            alertDiv.style.transform = 'translateX(100%)';
            setTimeout(() => {
                alertDiv.remove();
            }, 500); // wait for animation to finish
        }, 5000);
    }
});
