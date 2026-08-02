document.addEventListener("DOMContentLoaded", function () {
    const searchInput = document.getElementById("globalSearchInput");
    const searchButton = document.getElementById("globalSearchButton");
    const suggestions = document.getElementById("globalSearchSuggestions");
    let searchTimer = null;

    async function loadSuggestions() {
        if (!searchInput || !suggestions) return;
        const keyword = searchInput.value.trim();
        if (!keyword) {
            suggestions.classList.remove("show");
            suggestions.innerHTML = "";
            return;
        }
        try {
            const response = await fetch("/Home/GoiYTimKiem?tuKhoa=" + encodeURIComponent(keyword));
            const data = await response.json();
            if (!data.length) {
                suggestions.innerHTML = '<div class="suggestion-empty">Không tìm thấy sản phẩm phù hợp.</div>';
            } else {
                suggestions.innerHTML = data.map(item => {
                    const image = (item.hinhAnh || "/images/product-default.svg").split("|")[0];
                    return `<a href="${item.duongDan}"><img src="${image}" alt=""><span>${escapeHtml(item.ten)}</span><small>${escapeHtml(item.loai)}</small></a>`;
                }).join("");
            }
            suggestions.classList.add("show");
        } catch {
            suggestions.innerHTML = '<div class="suggestion-empty">Không thể tải gợi ý tìm kiếm.</div>';
            suggestions.classList.add("show");
        }
    }

    function goToSearch() {
        if (!searchInput) return;
        window.location.href = "/SanPham?tuKhoa=" + encodeURIComponent(searchInput.value.trim());
    }

    if (searchInput) {
        searchInput.addEventListener("input", function () {
            clearTimeout(searchTimer);
            searchTimer = setTimeout(loadSuggestions, 220);
        });
        searchInput.addEventListener("keydown", function (event) {
            if (event.key === "Enter") {
                event.preventDefault();
                goToSearch();
            }
        });
    }
    if (searchButton) searchButton.addEventListener("click", goToSearch);
    document.addEventListener("click", event => {
        if (suggestions && searchInput && !suggestions.contains(event.target) && event.target !== searchInput) {
            suggestions.classList.remove("show");
        }
    });


    const mainProductImage = document.getElementById("mainProductImage");
    const productThumbs = document.querySelectorAll("[data-product-image]");

    productThumbs.forEach(button => {
        button.addEventListener("click", function () {
            if (!mainProductImage) {
                return;
            }

            mainProductImage.src = button.dataset.productImage;

            productThumbs.forEach(item => item.classList.remove("active"));
            button.classList.add("active");
        });
    });

    document.querySelectorAll("[data-cart-row]").forEach(row => {
        const input = row.querySelector("[data-quantity-input]");
        const minus = row.querySelector("[data-quantity-minus]");
        const plus = row.querySelector("[data-quantity-plus]");
        const total = row.querySelector("[data-line-total]");
        const error = row.querySelector("[data-cart-error]");
        let oldValue = Number(input.value);

        async function update(value) {
            error.textContent = "";
            const body = new URLSearchParams({ chiTietId: row.dataset.id, soLuong: value });
            try {
                const response = await fetch("/GioHang/CapNhatSoLuong", {
                    method: "POST",
                    headers: { "Content-Type": "application/x-www-form-urlencoded" },
                    body: body.toString()
                });
                const data = await response.json();
                if (!response.ok || !data.thanhCong) throw new Error(data.thongBao || "Không thể cập nhật số lượng.");
                oldValue = value;
                input.value = value;
                total.textContent = formatMoney(data.thanhTien);
                const subtotal = document.getElementById("cartSubtotal");
                const cartTotal = document.getElementById("cartTotal");
                const count = document.getElementById("cartCount");
                if (subtotal) subtotal.textContent = formatMoney(data.tamTinh);
                if (cartTotal) cartTotal.textContent = formatMoney(data.tamTinh);
                if (count) count.textContent = data.tongSoLuong;
            } catch (ex) {
                input.value = oldValue;
                error.textContent = ex.message;
            }
        }

        minus?.addEventListener("click", () => update(Math.max(1, Number(input.value) - 1)));
        plus?.addEventListener("click", () => {
            const next = Number(input.value) + 1;
            const max = Number(input.max);
            if (max && next > max) {
                error.textContent = "Số lượng không được vượt quá tồn kho.";
                return;
            }
            update(next);
        });
        input?.addEventListener("change", () => {
            const value = Number(input.value);
            if (!Number.isInteger(value) || value < 1) {
                input.value = oldValue;
                error.textContent = "Số lượng tối thiểu là 1.";
                return;
            }
            update(value);
        });
    });

    const bankBox = document.getElementById("bankTransferBox");
    const paymentCod = document.getElementById("paymentCod");
    const paymentQr = document.getElementById("paymentQr");

    function toggleBankBox() {
        if (!bankBox || !paymentQr) {
            return;
        }

        bankBox.hidden = !paymentQr.checked;
    }

    paymentCod?.addEventListener("change", toggleBankBox);
    paymentQr?.addEventListener("change", toggleBankBox);

    toggleBankBox();

    const petFile = document.querySelector('input[name="TepAnh"]');
    const petPreview = document.getElementById("petPreviewImage");
    const petName = document.querySelector('input[name="TenThuCung"]');
    const petType = document.querySelector('select[name="Loai"]');
    const petBreed = document.querySelector('input[name="Giong"]');
    if (petFile && petPreview) {
        petFile.addEventListener("change", () => {
            const file = petFile.files[0];
            if (file) petPreview.src = URL.createObjectURL(file);
        });
    }
    bindPreview(petName, "petPreviewName");
    bindPreview(petType, "petPreviewType");
    bindPreview(petBreed, "petPreviewBreed");

    const importRows = document.getElementById("importRows");
    const addImportRow = document.getElementById("addImportRow");
    if (importRows && addImportRow) {
        addImportRow.addEventListener("click", () => {
            const first = importRows.querySelector(".import-row");
            if (!first) return;
            const clone = first.cloneNode(true);
            clone.querySelectorAll("input").forEach(input => input.value = input.type === "number" ? (input.name.includes("SoLuong") ? "1" : "0") : "");
            clone.querySelectorAll("select").forEach(select => select.selectedIndex = 0);
            clone.querySelector("[data-import-total]").textContent = "0 đ";
            importRows.appendChild(clone);
            renumberRows(importRows, ".import-row", "ChiTiets");
            calculateImportTotals();
        });
        importRows.addEventListener("click", event => {
            if (event.target.classList.contains("remove-import-row")) {
                const rows = importRows.querySelectorAll(".import-row");
                if (rows.length > 1) event.target.closest(".import-row").remove();
                renumberRows(importRows, ".import-row", "ChiTiets");
                calculateImportTotals();
            }
        });
        importRows.addEventListener("input", calculateImportTotals);
        calculateImportTotals();
    }

    const appointmentSelect = document.getElementById("invoiceAppointment");
    const appointmentInfo = document.getElementById("appointmentInvoiceInfo");
    if (appointmentSelect && appointmentInfo) {
        appointmentSelect.addEventListener("change", async () => {
            if (!appointmentSelect.value) {
                appointmentInfo.textContent = "Chọn lịch hẹn để xem khách hàng, thú cưng, dịch vụ và đơn giá.";
                return;
            }
            try {
                const response = await fetch("/HoaDonDichVu/LayThongTinLich/" + appointmentSelect.value);
                const data = await response.json();
                appointmentInfo.innerHTML = `
                    <div>
                        <strong>Khách hàng:</strong>
                        ${escapeHtml(data.khachHang || "")}
                    </div>
                    <div>
                        <strong>Thú cưng:</strong>
                        ${escapeHtml(data.thuCung || "")}
                    </div>
                    <div>
                        <strong>Dịch vụ:</strong>
                        ${escapeHtml(data.dichVu || "")}
                    </div>
                    <div>
                        <strong>Người phụ trách:</strong>
                        ${escapeHtml(data.nhanVien || "")}
                    </div>
                    <div>
                        <strong>Đơn giá:</strong>
                        ${formatMoney(data.donGia || 0)}
                    </div>
                `;
            } catch {
                appointmentInfo.textContent = "Không thể tải thông tin lịch hẹn.";
            }
        });
    }

    function calculateImportTotals() {
        if (!importRows) return;
        let grand = 0;
        importRows.querySelectorAll(".import-row").forEach(row => {
            const quantity = Number(row.querySelector('input[name*="SoLuong"]').value || 0);
            const price = Number(row.querySelector('input[name*="DonGiaNhap"]').value || 0);
            const total = quantity * price;
            grand += total;
            row.querySelector("[data-import-total]").textContent = formatMoney(total);
        });
        const grandElement = document.getElementById("importGrandTotal");
        if (grandElement) grandElement.textContent = formatMoney(grand);
    }

    function renumberRows(container, selector, prefix) {
        container.querySelectorAll(selector).forEach((row, index) => {
            row.querySelectorAll("input, select, textarea").forEach(input => {
                if (input.name) input.name = input.name.replace(new RegExp(prefix + "\\[\\d+\\]"), `${prefix}[${index}]`);
                if (input.id) input.id = input.id.replace(new RegExp(prefix + "_\\d+__"), `${prefix}_${index}__`);
            });
        });
    }

    function bindPreview(element, targetId) {
        const target = document.getElementById(targetId);
        if (!element || !target) return;
        element.addEventListener("input", () => target.textContent = element.value || "Chưa có");
        element.addEventListener("change", () => target.textContent = element.value || "Chưa có");
    }

    function formatMoney(value) {
        return new Intl.NumberFormat("vi-VN").format(Number(value || 0)) + " đ";
    }

    function escapeHtml(value) {
        return String(value).replace(/[&<>'"]/g, character => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", "'": "&#039;", '"': "&quot;" }[character]));
    }
    /* =========================
   HOME BANNER AUTO SLIDE
   ========================= */
    document.addEventListener("DOMContentLoaded", function () {
        const slider = document.getElementById("homeBannerSlider");

        if (!slider) return;

        const slides = slider.querySelectorAll(".banner-slide");

        if (slides.length <= 1) return;

        let currentIndex = 0;

        function showSlide(index) {
            slides.forEach((slide, i) => {
                slide.classList.toggle("active", i === index);
            });
        }

        setInterval(() => {
            currentIndex++;
            if (currentIndex >= slides.length) {
                currentIndex = 0;
            }
            showSlide(currentIndex);
        }, 10000); // 10 giây
    });
});
