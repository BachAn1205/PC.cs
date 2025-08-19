// Đối với RegisterHandle.js
const registerForm = document.querySelector("form");
registerForm.removeEventListener("submit", handleRegister);
registerForm.addEventListener("submit", handleRegister);

async function handleRegister(e) {
    e.preventDefault();
    e.stopImmediatePropagation();

    const data = {
        FullName: document.getElementById("fullName").value,
        Email: document.getElementById("email").value,
        Phone: document.getElementById("phone").value,
        Password: document.getElementById("password").value
    };

    const confirmPassword = document.getElementById("confirmPassword").value;
    if (data.Password !== confirmPassword) {
        alert("Mật khẩu không khớp!");
        return;
    }

    try {
        const response = await fetch("/Account/Register", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(data)
        });

        const result = await response.json();
        if (result.success) {
            alert("Đăng ký thành công!");
            window.location.href = "Login.html";
        } else {
            alert("Đăng ký thất bại: " + result.message);
        }
    } catch (error) {
        console.error("Lỗi khi đăng ký:", error);
        alert("Có lỗi xảy ra khi đăng ký");
    }
}