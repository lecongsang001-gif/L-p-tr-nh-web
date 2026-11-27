document.addEventListener("DOMContentLoaded", function () {

    const matKhau = document.getElementById("MatKhau");
    const xacNhan = document.getElementById("XacNhanMatKhau");
    const thanhDoManh = document.getElementById("passwordStrength");
    const thongBao = document.getElementById("strengthText");
    const thongBaoKhop = document.getElementById("passwordMatch");

    // Hiện và ẩn mật khẩu
    document.querySelectorAll(".toggle-password").forEach(button => {

        button.addEventListener("click", function () {

            const input = document.getElementById(button.dataset.target);

            if (input.type === "password") {
                input.type = "text";
                button.textContent = "Ẩn";
            } else {
                input.type = "password";
                button.textContent = "Hiện";
            }

        });
    });

    // Đánh giá độ mạnh mật khẩu
    matKhau.addEventListener("input", function () {

        const password = matKhau.value;
        let diem = 0;

        if (password.length >= 8) diem++;
        if (/[A-Z]/.test(password)) diem++;
        if (/[a-z]/.test(password)) diem++;
        if (/[0-9]/.test(password)) diem++;
        if (/[^a-zA-Z0-9\s]/.test(password)) diem++;

        thanhDoManh.style.width = (diem * 20) + "%";

        if (password.length === 0) {
            thongBao.textContent = "";
        }
        else if (diem <= 2) {
            thanhDoManh.style.background = "#ef4444";
            thongBao.textContent = "Mật khẩu yếu";
            thongBao.style.color = "#ef4444";
        }
        else if (diem <= 4) {
            thanhDoManh.style.background = "#c4a260";
            thongBao.textContent = "Mật khẩu trung bình";
            thongBao.style.color = "#9b7b3d";
        }
        else {
            thanhDoManh.style.background = "#22c55e";
            thongBao.textContent = "Mật khẩu mạnh";
            thongBao.style.color = "#22c55e";
        }

        kiemTraMatKhau();
    });

    // Kiểm tra xác nhận mật khẩu
    function kiemTraMatKhau() {

        if (xacNhan.value === "") {
            thongBaoKhop.textContent = "";
            return;
        }

        if (matKhau.value === xacNhan.value) {
            thongBaoKhop.textContent = "✓ Mật khẩu đã khớp";
            thongBaoKhop.style.color = "#22c55e";
        }
        else {
            thongBaoKhop.textContent = "✕ Mật khẩu chưa khớp";
            thongBaoKhop.style.color = "#ef4444";
        }
    }

    xacNhan.addEventListener("input", kiemTraMatKhau);

    // Chỉ cho phép nhập số
    const sdt = document.getElementById("Sdt");
    const cccd = document.getElementById("Cccd");

    sdt.addEventListener("input", function () {
        this.value = this.value.replace(/[^0-9]/g, "");
    });

    cccd.addEventListener("input", function () {
        this.value = this.value.replace(/[^0-9]/g, "");
    });

    // Hiệu ứng khi chọn ô nhập
    document.querySelectorAll(".register-group input").forEach(input => {

        input.addEventListener("focus", function () {
            this.closest(".register-group").classList.add("focused");
        });

        input.addEventListener("blur", function () {
            this.closest(".register-group").classList.remove("focused");
        });

    });

    // Hiệu ứng khi gửi đăng ký
    const form = document.querySelector(".register-right form");
    const button = document.querySelector(".register-button");

    form.addEventListener("submit", function (event) {

        if (event.defaultPrevented || !form.checkValidity()) {
            return;
        }

        if (window.jQuery && jQuery.fn.valid && !jQuery(form).valid()) {
            return;
        }

        button.disabled = true;

        button.innerHTML = `
            <span class="loading-spinner"></span>
            Đang tạo tài khoản...
        `;

    });

});