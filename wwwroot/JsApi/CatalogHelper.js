/* أدوات مساعدة مشتركة لصفحات الكتالوج (الترتيب، النجوم، المفضلة، الحالات الفارغة) */
(function (global) {
    "use strict";

    function escapeHtml(value) {
        if (value === null || value === undefined) return "";
        return String(value)
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#39;");
    }

    function parseSortSelection(value) {
        switch (value) {
            case "MinPrice":
                return { sortBy: "Price", sortOrder: "asc" };
            case "MaxPrice":
                return { sortBy: "Price", sortOrder: "desc" };
            case "MaxRatePercentage":
                return { sortBy: "RatePercentage", sortOrder: "desc" };
            case "MinRatePercentage":
                return { sortBy: "RatePercentage", sortOrder: "asc" };
            default:
                return { sortBy: "", sortOrder: "" };
        }
    }

    function parseFavoriteResponse(res) {
        if (res === true || res === "true") return "added";
        if (res === false || res === "false") return "removed";
        return "unauthenticated";
    }

    function handleFavoriteResult(res, reloadFn) {
        var state = parseFavoriteResponse(res);
        if (state === "added" || state === "removed") {
            if (typeof reloadFn === "function") reloadFn();
            return state;
        }
        var returnUrl = encodeURIComponent(window.location.pathname + window.location.search);
        window.location.href = "/Identity/Account/Login?ReturnUrl=" + returnUrl;
        return state;
    }

    function renderStars(ratePercentage) {
        var pct = Number(ratePercentage);
        if (!Number.isFinite(pct) || pct < 0) pct = 0;
        if (pct > 100) pct = 100;
        return `
            <div class="rating position-relative" aria-label="التقييم ${Math.round(pct)}%">
                <div class="rating-upper d-flex">
                    <i class="bi bi-star-fill text-black-50"></i>
                    <i class="bi bi-star-fill text-black-50"></i>
                    <i class="bi bi-star-fill text-black-50"></i>
                    <i class="bi bi-star-fill text-black-50"></i>
                    <i class="bi bi-star-fill text-black-50"></i>
                </div>
                <div class="rating-lower d-flex position-absolute top-0 start-0 overflow-hidden" style="width:${pct}%">
                    <i class="bi bi-star-fill text-warning"></i>
                    <i class="bi bi-star-fill text-warning"></i>
                    <i class="bi bi-star-fill text-warning"></i>
                    <i class="bi bi-star-fill text-warning"></i>
                    <i class="bi bi-star-fill text-warning"></i>
                </div>
            </div>`;
    }

    function renderFavoriteButton(isFavorite, onclickExpr) {
        var active = isFavorite === 2;
        var cls = active ? "is-active" : "";
        var icon = active ? "bi-heart-fill text-danger" : "bi-heart";
        var label = active ? "إزالة من المفضلة" : "إضافة إلى المفضلة";
        return `
            <button type="button" title="${label}" aria-label="${label}" onclick="event.preventDefault(); event.stopPropagation(); ${onclickExpr}"
                    class="btn-favorite ${cls} rounded-pill btn position-absolute d-flex fw-bold justify-content-center align-items-center">
                <i class="bi ${icon} fs-5 lh-1 m-0"></i>
            </button>`;
    }

    function formatPrice(price) {
        var num = Number(price || 0);
        return new Intl.NumberFormat("en-US", {
            style: "currency",
            currency: "USD",
            minimumFractionDigits: 2
        }).format(num);
    }

    function renderNoResultCard(resetFnName) {
        var resetCall = resetFnName || "getAll()";
        return `
            <div class="card shadow-sm my-5 border" style="max-width: 500px; border-radius: var(--radius-md, 12px);">
                <div class="card-body p-4">
                    <div class="d-flex justify-content-center align-items-center flex-column text-center">
                        <i class="bx bx-error-circle text-main mb-2" style="font-size: 76px;"></i>
                        <h3 class="mb-2 fw-bold" style="color: var(--brand-800, #632189);">لا توجد نتائج</h3>
                        <p class="text-secondary mb-4">حاول ضبط مرشحات البحث للحصول على نتائج مطابقة.</p>
                        <button type="button" class="btn-brand btn-brand--sm" onclick="${resetCall}">عرض الكل</button>
                    </div>
                </div>
            </div>`;
    }

    function renderOfflineCard() {
        return `
            <div class="card shadow-sm border my-5 mx-auto" style="max-width: 500px; border-radius: var(--radius-md, 12px);">
                <div class="card-body p-4">
                    <div class="d-flex justify-content-center align-items-center flex-column text-center">
                        <i class="bx bx-wifi-off text-danger mb-2" style="font-size: 76px;"></i>
                        <h3 class="mb-2 text-danger fw-bold">لا يوجد اتصال بالإنترنت</h3>
                        <p class="text-secondary mb-0">تفقّد اتصالك بالإنترنت ثم حاول مجدداً.</p>
                    </div>
                </div>
            </div>`;
    }

    async function fetchJson(url, options) {
        try {
            var response = await fetch(url, options);
            if (response.ok) {
                return await response.json();
            }
            console.error("Request failed:", url, response.status);
            return null;
        } catch (err) {
            console.error("Network error:", url, err);
            return null;
        }
    }

    function showNotLoginAlert(message) {
        var msg = message || "يرجى منك تسجيل الدخول أولاً";
        if (typeof Swal !== "undefined") {
            Swal.fire({
                text: msg,
                icon: "info",
                showCancelButton: true,
                confirmButtonColor: "#8E3AB8",
                cancelButtonColor: "#64748B",
                confirmButtonText: "تسجيل الدخول",
                cancelButtonText: "إلغاء"
            }).then(function (result) {
                if (result.isConfirmed) {
                    window.location = "/Identity/Account/Login?ReturnUrl=" + encodeURIComponent(window.location.pathname + window.location.search);
                }
            });
        } else {
            window.location = "/Identity/Account/Login?ReturnUrl=" + encodeURIComponent(window.location.pathname + window.location.search);
        }
    }

    function showArticleCopiedToast() {
        if (typeof Swal !== "undefined") {
            Swal.fire({
                text: "تم نسخ رابط المقال",
                icon: "success",
                confirmButtonColor: "#8E3AB8",
                timer: 1800,
                showConfirmButton: false
            });
        }
    }

    function copyTextFallback(text) {
        var input = document.createElement("input");
        input.value = text;
        document.body.appendChild(input);
        input.select();
        document.execCommand("copy");
        document.body.removeChild(input);
        showArticleCopiedToast();
    }

    function initArticleShareDelegate() {
        if (global.__liaqatiShareInit) return;
        global.__liaqatiShareInit = true;
        document.addEventListener("click", function (e) {
            var shareBtn = e.target && e.target.closest ? e.target.closest(".share-article") : null;
            if (!shareBtn) return;
            e.preventDefault();
            var relUrl = shareBtn.getAttribute("data-url") || window.location.pathname;
            var fullUrl = relUrl.indexOf("http") === 0 ? relUrl : (window.location.origin + relUrl);
            var title = shareBtn.getAttribute("data-title") || document.title;
            if (navigator.share) {
                navigator.share({ title: title, url: fullUrl }).catch(function () { });
            } else if (navigator.clipboard && navigator.clipboard.writeText) {
                navigator.clipboard.writeText(fullUrl).then(showArticleCopiedToast, function () { copyTextFallback(fullUrl); });
            } else {
                copyTextFallback(fullUrl);
            }
        });
    }

    initArticleShareDelegate();
    if (typeof global.ShowNotLoginAlert !== "function") {
        global.ShowNotLoginAlert = function () { showNotLoginAlert(); };
    }

    function bindCounters(groupLabels, counters) {
        if (!Array.isArray(counters)) return;
        for (var i = 0; i < groupLabels.length && i < counters.length; i++) {
            if (groupLabels[i].control) groupLabels[i].control.disabled = counters[i] === 0;
            if (groupLabels[i].lastElementChild) groupLabels[i].lastElementChild.innerHTML = "(" + counters[i] + ")";
        }
    }

    global.LiaqatiCatalog = {
        escapeHtml: escapeHtml,
        parseSortSelection: parseSortSelection,
        parseFavoriteResponse: parseFavoriteResponse,
        handleFavoriteResult: handleFavoriteResult,
        showNotLoginAlert: showNotLoginAlert,
        bindCounters: bindCounters,
        renderStars: renderStars,
        renderFavoriteButton: renderFavoriteButton,
        formatPrice: formatPrice,
        renderNoResultCard: renderNoResultCard,
        renderOfflineCard: renderOfflineCard,
        fetchJson: fetchJson
    };
})(window);
