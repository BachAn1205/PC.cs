// FILE: PaymentHandle.js (đã chỉnh sửa)
document.addEventListener("DOMContentLoaded", function () {
    const checkoutData = JSON.parse(localStorage.getItem("checkoutData"));
    const codPayment = document.getElementById("cod");
    const onlinePayment = document.getElementById("online");
    const qrCodeContainer = document.getElementById("qrCodeContainer");
    const placeOrderBtn = document.getElementById("placeOrderBtn");

    if (!checkoutData?.items || checkoutData.items.length === 0) {
        alert("⚠️ Không tìm thấy thông tin đơn hàng. Vui lòng thêm sản phẩm vào giỏ hàng trước.");
        window.location.href = "Cart.html";
        return;
    }

    renderOrderItems(checkoutData.items);

    codPayment.addEventListener("change", function () {
        if (this.checked) qrCodeContainer.style.display = "none";
    });

    onlinePayment.addEventListener("change", function () {
        if (this.checked) {
            qrCodeContainer.style.display = "block";
            qrCodeContainer.scrollIntoView({ behavior: "smooth" });
        }
    });

    placeOrderBtn.addEventListener("click", async function (e) {
        e.preventDefault();
        const isValid = validateForm();
        if (!isValid) return;

        const paymentMethod = document.querySelector('input[name="payment"]:checked')?.id || "cod";
        let receiptUrl = "";

        if (paymentMethod === "online") {
            const fileInput = document.getElementById("receiptUpload");
            const file = fileInput?.files[0];

            if (!file) {
                alert("⚠️ Vui lòng tải lên ảnh hóa đơn trước khi đặt hàng.");
                return;
            }

            const formData = new FormData();
            formData.append("file", file);

            try {
                const uploadResponse = await fetch("/api/upload", {
                    method: "POST",
                    body: formData,
                });

                if (!uploadResponse.ok) throw new Error("Không thể upload ảnh.");

                const uploadResult = await uploadResponse.json();
                receiptUrl = uploadResult.fileUrl;
            } catch (error) {
                alert("❌ Lỗi khi upload ảnh hóa đơn.");
                console.error(error);
                return;
            }
        }

        const orderData = {
            customerInfo: {
                lastName: document.getElementById("last-name").value.trim(),
                firstName: document.getElementById("first-name").value.trim(),
                email: document.getElementById("email").value.trim(),
                address: document.getElementById("address").value.trim(),
                city: document.getElementById("city").value.trim(),
                zipCode: document.getElementById("zip-code").value.trim(),
                phone: document.getElementById("phone").value.trim(),
            },
            paymentMethod,
            items: checkoutData.items,
            total: calculateTotal(checkoutData.items),
            orderDate: new Date().toISOString(),
            status: "pending",
            receiptImageUrl: receiptUrl
        };

        await saveOrder(orderData);
        showSuccessMessage();
    });

    const input = document.getElementById('receiptUpload');
    const preview = document.getElementById('receiptPreview');
    if (input) {
        input.addEventListener('change', function () {
            const file = this.files[0];
            if (file) {
                preview.style.display = "block";
                preview.src = URL.createObjectURL(file);
            }
        });
    }
});

function renderOrderItems(items) {
    const container = document.getElementById("orderItemsContainer");
    let total = 0;
    container.innerHTML = "";

    items.forEach((item) => {
        const itemTotal = item.price * item.quantity;
        total += itemTotal;

        const itemElement = document.createElement("div");
        itemElement.className = "order-item";
        itemElement.innerHTML = `
            <span class="item-name">${item.name} × ${item.quantity}</span>
            <span class="item-price">${formatMoney(itemTotal)}</span>
        `;
        container.appendChild(itemElement);
    });

    document.getElementById("totalAmount").textContent = formatMoney(total);
}

function validateForm() {
    const fields = [
        { id: "last-name", name: "Họ", validator: validateRequired },
        { id: "first-name", name: "Tên", validator: validateRequired },
        { id: "email", name: "Email", validator: validateEmail },
        { id: "address", name: "Địa chỉ", validator: validateRequired },
        { id: "city", name: "Thành phố/Tỉnh", validator: validateRequired },
        { id: "zip-code", name: "Mã bưu điện", validator: validateRequired },
        { id: "phone", name: "Số điện thoại", validator: validatePhone },
    ];

    let isValid = true;

    fields.forEach((field) => {
        resetFieldError(field.id);
        const input = document.getElementById(field.id);
        const value = input.value.trim();
        const error = field.validator(value, field.name);

        if (error) {
            showFieldError(field.id, error);
            isValid = false;
        }
    });

    return isValid;
}

function validateRequired(value, fieldName) {
    return !value ? `Vui lòng nhập ${fieldName}` : null;
}
function validateEmail(value, fieldName) {
    if (!value) return `Vui lòng nhập ${fieldName}`;
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) return "Email không hợp lệ";
    return null;
}
function validatePhone(value, fieldName) {
    if (!value) return `Vui lòng nhập ${fieldName}`;
    if (!/^\d{9,}$/.test(value)) return "Số điện thoại phải có ít nhất 9 chữ số";
    return null;
}
function showFieldError(fieldId, message) {
    const input = document.getElementById(fieldId);
    const errorElement = document.getElementById(`${fieldId}-error`);
    if (input && errorElement) {
        input.classList.add("invalid");
        errorElement.textContent = message;
        errorElement.style.display = "block";
    }
}
function resetFieldError(fieldId) {
    const input = document.getElementById(fieldId);
    const errorElement = document.getElementById(`${fieldId}-error`);
    if (input && errorElement) {
        input.classList.remove("invalid");
        errorElement.textContent = "";
        errorElement.style.display = "none";
    }
}
function showSuccessMessage() {
    const successElement = document.getElementById("success-message");
    if (successElement) {
        successElement.style.display = "block";
        successElement.scrollIntoView({ behavior: "smooth" });
        localStorage.removeItem("cart");
        localStorage.removeItem("checkoutData");
        localStorage.setItem("cartUpdated", Date.now());
        setTimeout(() => {
            window.location.href = "Home.html";
        }, 3000);
    }
}
function calculateTotal(items) {
    return items.reduce((total, item) => total + item.price * item.quantity, 0);
}
async function saveOrder(orderData) {
    try {
        const items = orderData.items.map(item => ({
            ProductId: item.id,
            Name: item.name,
            Price: item.price,
            Quantity: item.quantity
        }));
        const orderDto = {
            ...orderData.customerInfo,
            paymentMethod: orderData.paymentMethod,
            items: items,
            total: orderData.total,
            status: orderData.status,
            receiptImageUrl: orderData.receiptImageUrl
        };
        const response = await fetch('/api/Orders', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(orderDto)
        });
        if (!response.ok) throw new Error('Lỗi khi lưu đơn hàng');
        await response.json();
        return true;
    } catch (error) {
        console.error('Lỗi:', error);
        alert('Có lỗi xảy ra khi lưu đơn hàng: ' + error.message);
        return false;
    }
}
function formatMoney(amount) {
    return amount.toLocaleString("vi-VN") + "đ";
}