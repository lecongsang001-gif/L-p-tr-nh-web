/* BIZBIKE - các tương tác nhỏ cho trang quản lý xe, không thay thế validation trên server. */
(() => {
    "use strict";
    const root = document.querySelector("[data-qlx-page]");
    if (!root) return;
    const $ = (selector) => root.querySelector(selector);
    const $$ = (selector) => [...root.querySelectorAll(selector)];

    $$(".qlx-close-flash").forEach(button => button.addEventListener("click", () => button.closest(".qlx-flash")?.remove()));

    if (root.dataset.qlxPage === "list") {
        // Chọn trạng thái tự áp dụng lọc; tìm kiếm chỉ chạy khi bấm Tìm kiếm / Enter.
        const status = $("#qlxStatus");
        const filterForm = $("#qlxFilterForm");
        status?.addEventListener("change", () => filterForm?.requestSubmit());

        const dialog = $("#qlxConfirmDialog");
        const confirmButton = $("#qlxConfirm");
        const cancelButton = $("#qlxCancel");
        let selectedForm = null;
        let approved = false;
        $$(".qlx-post-form").forEach(form => form.addEventListener("submit", event => {
            if (approved) { approved = false; return; }
            event.preventDefault();
            selectedForm = form;
            if (dialog && typeof dialog.showModal === "function") {
                $("#qlxConfirmTitle").textContent = form.dataset.qlxConfirm || "Xác nhận";
                $("#qlxConfirmDesc").textContent = form.dataset.qlxDescription || "Bạn có chắc chắn muốn thực hiện?";
                confirmButton.textContent = form.dataset.qlxSubmit || "Đồng ý";
                dialog.showModal();
            } else if (window.confirm(form.dataset.qlxDescription || "Bạn có chắc chắn?")) {
                approved = true;
                form.requestSubmit();
            }
        }));
        cancelButton?.addEventListener("click", () => dialog.close());
        confirmButton?.addEventListener("click", () => {
            if (!selectedForm) return;
            dialog.close();
            approved = true;
            selectedForm.requestSubmit();
        });
        dialog?.addEventListener("close", () => { selectedForm = null; });
    }

    if (root.dataset.qlxPage === "form") {
        const form = $("#qlxVehicleForm");
        const file = $("#AnhMoi");
        const preview = $("#qlxImagePreview");
        const fileInfo = $("#qlxFileInfo");
        const description = $("#MoTa");
        const counter = $("#qlxDescriptionCount");
        const save = $("#qlxSaveButton");

        // Gợi ý giá mặc định: tuần = 7 ngày giảm 5%, tháng = 30 ngày giảm 10%, cọc = 3 ngày.
        // Mọi ô đều có thể sửa độc lập. Khi đã sửa tay một ô, đổi giá ngày
        // sẽ không ghi đè ô đó; nút "Tính lại" cho phép áp dụng công thức lại.
        const daily = $("#GiaTheoNgay");
        const weekly = $("#GiaTheoTuan");
        const monthly = $("#GiaTheoThang");
        const deposit = $("#TienCoc");
        const recalculateButton = $("#qlxRecalculatePrices");
        const priceHint = $("#qlxPriceHint");
        const isEditing = Boolean($("#MaXe")?.readOnly);
        const rules = [
            { input: weekly, factor: 7 * 0.95, auto: !isEditing },
            { input: monthly, factor: 30 * 0.90, auto: !isEditing },
            { input: deposit, factor: 3, auto: !isEditing }
        ];

        // Trên trang sửa: giữ nguyên giá đã lưu, chỉ tự cập nhật ô nào đang
        // khớp đúng công thức mặc định. Giá được chỉnh thủ công sẽ được giữ.
        if (isEditing && daily && Number(daily.value) > 0) {
            rules.forEach(rule => {
                if (rule.input) {
                    rule.auto = Number(rule.input.value) === Math.round(Number(daily.value) * rule.factor);
                }
            });
        }

        function calculatePrices(force = false) {
            if (!daily) return;
            const dayPrice = Number(daily.value);
            if (!Number.isFinite(dayPrice) || dayPrice <= 0) {
                if (priceHint) priceHint.textContent = "Vui lòng nhập giá thuê/ngày lớn hơn 0.";
                return;
            }
            rules.forEach(rule => {
                if (!rule.input || (!force && !rule.auto)) return;
                rule.input.value = String(Math.round(dayPrice * rule.factor));
                rule.auto = true;
                // Thông báo cho hệ thống validation nếu đang sử dụng jQuery Validate.
                rule.input.dispatchEvent(new Event("change", { bubbles: true }));
            });
            if (priceHint) priceHint.textContent = force
                ? "Đã tính lại cả ba mức giá; bạn vẫn có thể sửa từng ô."
                : "Đã cập nhật các mức giá tự động; mức giá sửa tay được giữ nguyên.";
        }

        // Sửa tay ở một ô sẽ tắt tính tự động cho đúng ô đó.
        rules.forEach(rule => rule.input?.addEventListener("input", () => {
            rule.auto = false;
            if (priceHint) priceHint.textContent = "Đã giữ mức giá bạn chỉnh tay. Nhấn ‘Tính lại’ để áp dụng công thức mặc định.";
        }));
        daily?.addEventListener("input", () => calculatePrices());
        recalculateButton?.addEventListener("click", () => {
            calculatePrices(true);
            dirty = true;
        });
        // Nếu quay lại trang Thêm sau khi submit lỗi, không ghi đè giá Admin đã nhập.
        if (!isEditing && daily && Number(daily.value) > 0) {
            rules.forEach(rule => {
                if (rule.input && Number(rule.input.value) > 0
                    && Number(rule.input.value) !== Math.round(Number(daily.value) * rule.factor)) {
                    rule.auto = false;
                }
            });
            calculatePrices();
        }
        let objectUrl = null;
        let dirty = false;
        let submitted = false;
        const initialImage = preview?.src;
        const initialHint = fileInfo?.textContent;
        form?.addEventListener("input", () => { dirty = true; });
        form?.addEventListener("change", () => { dirty = true; });

        function updateCount() { if (counter && description) counter.textContent = `${description.value.length} / 500`; }
        description?.addEventListener("input", updateCount);
        updateCount();

        file?.addEventListener("change", () => {
            if (objectUrl) { URL.revokeObjectURL(objectUrl); objectUrl = null; }
            const selected = file.files?.[0];
            if (!selected) { if (preview && initialImage) preview.src = initialImage; if (fileInfo) fileInfo.textContent = initialHint; return; }
            const accepted = ["image/jpeg", "image/png", "image/webp"];
            if (!accepted.includes(selected.type) || selected.size > 5 * 1024 * 1024) {
                window.alert("Chỉ chọn ảnh JPG, PNG, WEBP có dung lượng tối đa 5MB.");
                file.value = "";
                if (preview && initialImage) preview.src = initialImage;
                if (fileInfo) fileInfo.textContent = initialHint;
                return;
            }
            objectUrl = URL.createObjectURL(selected);
            if (preview) preview.src = objectUrl;
            if (fileInfo) fileInfo.textContent = `${selected.name} (${(selected.size / 1024 / 1024).toFixed(2)} MB)`;
        });

        window.addEventListener("beforeunload", event => { if (dirty && !submitted) { event.preventDefault(); event.returnValue = ""; } });
        $$("[data-qlx-leave]").forEach(link => link.addEventListener("click", event => {
            if (dirty && !window.confirm("Bạn có thay đổi chưa lưu. Rời trang mà không lưu?")) event.preventDefault();
            else submitted = true;
        }));
        form?.addEventListener("submit", event => {
            // HTML5 validation + unobtrusive validation xử lý lỗi; server vẫn kiểm tra cuối cùng.
            if (!form.checkValidity() || (window.jQuery && window.jQuery.validator && !window.jQuery(form).valid())) return;
            submitted = true;
            if (save) { save.disabled = true; save.textContent = "Đang lưu..."; }
        });
        window.addEventListener("pagehide", () => { if (objectUrl) URL.revokeObjectURL(objectUrl); });
    }
})();
