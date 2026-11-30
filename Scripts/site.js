$(function () {
    // Sidebar toggle and off-canvas mobile behavior
    function openSidebar() {
        $(".sidebar").addClass("open");
        $("#sidebarBackdrop").addClass("show");
        $("body").addClass("sidebar-open-locked");
    }

    function closeSidebar() {
        $(".sidebar").removeClass("open");
        $("#sidebarBackdrop").removeClass("show");
        $("body").removeClass("sidebar-open-locked");
    }

    $(document).on("click", "#btnSidebarToggle, .sidebar-toggle, .sidebar-toggle-btn", function (e) {
        e.preventDefault();
        e.stopPropagation();
        if ($(".sidebar").hasClass("open")) {
            closeSidebar();
        } else {
            openSidebar();
        }
    });

    $(document).on("click", "#btnCloseSidebar, .sidebar-close-btn, #sidebarBackdrop", function (e) {
        e.preventDefault();
        closeSidebar();
    });

    // Auto-close sidebar on mobile when a nav link is clicked
    $(document).on("click", ".sidebar-nav a.nav-item", function () {
        if ($(window).width() <= 992) {
            closeSidebar();
        }
    });

    // Close on Escape key press
    $(document).on("keydown", function (e) {
        if (e.key === "Escape" || e.keyCode === 27) {
            closeSidebar();
            if ($("#notificationPanel").hasClass("open")) {
                $("#notificationOverlay").fadeOut(150);
                $("#notificationPanel").removeClass("open");
            }
        }
    });

    // Clean up mobile sidebar state when resizing back to desktop
    $(window).on("resize", function () {
        if ($(window).width() > 992 && $(".sidebar").hasClass("open")) {
            closeSidebar();
        }
    });

    // Notification Panel Toggle
    $("#btnNotifications").on("click", function (e) {
        e.preventDefault();
        $("#notificationOverlay").fadeIn(150);
        $("#notificationPanel").addClass("open");
    });

    $("#btnCloseNotification, #notificationOverlay").on("click", function () {
        $("#notificationOverlay").fadeOut(150);
        $("#notificationPanel").removeClass("open");
    });

    // Password visibility toggle
    $(".password-toggle").on("click", function () {
        var input = $(this).closest(".password-wrapper").find("input");
        var icon = $(this).find("i");
        if (input.attr("type") === "password") {
            input.attr("type", "text");
            icon.removeClass("bi-eye").addClass("bi-eye-slash");
        } else {
            input.attr("type", "password");
            icon.removeClass("bi-eye-slash").addClass("bi-eye");
        }
    });

    // Auto-populate and trigger page-level filters from URL parameter (?q=... or ?search=...)
    (function () {
        var urlParams = new URLSearchParams(window.location.search);
        var q = urlParams.get('q') || urlParams.get('search');
        if (!q) return;

        var cleanQ = q.trim();
        setTimeout(function () {
            // 1. Product List
            var prodInput = document.getElementById('prodSearchInput');
            if (prodInput) {
                prodInput.value = cleanQ;
                if (typeof window.filterProductsTable === 'function') {
                    window.filterProductsTable();
                } else {
                    prodInput.dispatchEvent(new Event('input', { bubbles: true }));
                    prodInput.dispatchEvent(new Event('keyup', { bubbles: true }));
                }
            }

            // 2. Sales List
            var salesInput = document.getElementById('salesSearchInput');
            if (salesInput) {
                salesInput.value = cleanQ;
                if (typeof window.filterRows === 'function') {
                    window.filterRows();
                } else {
                    salesInput.dispatchEvent(new Event('input', { bubbles: true }));
                }
            }

            // 3. Supplier List
            var suppInput = document.getElementById('suppSearchInput');
            if (suppInput) {
                suppInput.value = cleanQ;
                if (typeof window.filterSuppliersTable === 'function') {
                    window.filterSuppliersTable();
                } else {
                    suppInput.dispatchEvent(new Event('input', { bubbles: true }));
                    suppInput.dispatchEvent(new Event('keyup', { bubbles: true }));
                }
            }

            // 4. Customer List
            var custInput = document.getElementById('custSearchInput');
            if (custInput) {
                custInput.value = cleanQ;
                if (typeof window.filterCustomerTable === 'function') {
                    window.filterCustomerTable();
                } else {
                    custInput.dispatchEvent(new Event('input', { bubbles: true }));
                    custInput.dispatchEvent(new Event('keyup', { bubbles: true }));
                }
            }

            // 5. Stock Movements
            var movInput = document.getElementById('movSearchInput');
            if (movInput) {
                movInput.value = cleanQ;
                if (typeof window.filterMovementsTable === 'function') {
                    window.filterMovementsTable();
                } else {
                    movInput.dispatchEvent(new Event('input', { bubbles: true }));
                    movInput.dispatchEvent(new Event('keyup', { bubbles: true }));
                }
            }

            // 6. Stock Overview ASP TextBox
            var txtSearch = document.getElementById('txtSearch') || document.querySelector('input[id*="txtSearch"]');
            if (txtSearch && !txtSearch.value) {
                txtSearch.value = cleanQ;
            }
        }, 100);
    })();
});

