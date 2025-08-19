// Đối với LoginHandle.js
const loginForm = document.querySelector("form");
loginForm.removeEventListener("submit", handleLogin); // Dọn sự kiện cũ nếu có
loginForm.addEventListener("submit", handleLogin);

async function handleLogin(e) {
    e.preventDefault();
    e.stopImmediatePropagation(); // Ngăn các handler khác

    // Phần code xử lý đăng nhập như cũ
    const data = {
        email: document.getElementById("email").value,
        password: document.getElementById("password").value
    };

    try {
        const response = await fetch("/Account/Login", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(data)
        });

        if (response.ok) {
            const result = await response.json();
            alert(result.message);
            localStorage.setItem("isLoggedIn", "true");
            localStorage.setItem("userEmail", data.email);
            localStorage.setItem("userFullName", result.fullName);
            localStorage.setItem("userPhone", result.phone);
            setTimeout(() => {
                window.location.href = "Home.html";
            }, 1500);
        } else {
            const err = await response.json();
            alert("Đăng nhập thất bại: " + err.message);
        }
    } catch (error) {
        console.error("Lỗi khi đăng nhập:", error);
        alert("Có lỗi xảy ra khi đăng nhập");
    }
}