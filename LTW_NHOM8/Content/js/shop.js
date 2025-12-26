(function () {
    function currentUrl() {
        const url = new URL(window.location.href);
        url.pathname = "/Product/Shop";
        return url;
    }

    function setOrDelete(url, key, value) {
        const v = (value || "").trim();
        if (!v) url.searchParams.delete(key);
        else url.searchParams.set(key, v);
    }

    function resetPage(url) {
        url.searchParams.set("page", "1");
    }

    function go(url) {
        window.location.href = url.toString();
    }

    document.addEventListener("DOMContentLoaded", function () {

        // ===== A) SEARCH =====
        const frmSearch = document.getElementById("frmSearch");
        if (frmSearch) {
            frmSearch.addEventListener("submit", function (e) {
                e.preventDefault();
                const url = currentUrl();
                resetPage(url);

                const txt = document.getElementById("txtSearch");
                setOrDelete(url, "q", txt ? txt.value : "");

                go(url);
            });
        }

        // ===== B) PRICE FILTER =====
        const frmPrice = document.getElementById("frmPrice");
        if (frmPrice) {
            frmPrice.addEventListener("submit", function (e) {
                e.preventDefault();
                const url = currentUrl();
                resetPage(url);

                const checked = document.querySelector("input[name='price']:checked");
                setOrDelete(url, "price", checked ? checked.value : "");

                go(url);
            });
        }

        // ===== C) CATEGORY =====
        document.querySelectorAll(".js-category").forEach(function (a) {
            a.addEventListener("click", function (e) {
                e.preventDefault();
                const url = currentUrl();
                resetPage(url);

                const cid = this.getAttribute("data-categoryid") || "";
                setOrDelete(url, "categoryId", cid);

                go(url);
            });
        });

        // ===== D) SORT =====
        document.querySelectorAll(".js-sort").forEach(function (a) {
            a.addEventListener("click", function (e) {
                e.preventDefault();
                const url = currentUrl();
                resetPage(url);

                const sort = this.getAttribute("data-sort") || "new";
                setOrDelete(url, "sort", sort);

                go(url);
            });
        });

        // ===== E) PAGINATION =====
        document.querySelectorAll("a.js-page").forEach(function (a) {
            a.addEventListener("click", function (e) {
                e.preventDefault();

                const href = this.getAttribute("href") || "";
                const m = href.match(/page=(\d+)/);
                const targetPage = m ? m[1] : "1";

                const url = currentUrl();
                url.searchParams.set("page", targetPage);

                go(url);
            });
        });

    });
})();
