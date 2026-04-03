document.addEventListener("DOMContentLoaded", function () {

    const backButtons = document.querySelectorAll(".btn-back[data-url]");
    const confirmBackBtn = document.getElementById("confirmBackBtn");
    const modalElement = document.getElementById('confirmBackModal');

    if (!modalElement) return;

    const modal = new bootstrap.Modal(modalElement);

    let targetUrl = null;

    const form = document.getElementById("editForm"); // ✅ FIXED

    if (form && typeof $ !== "undefined") {
        $(form).data('original', $(form).serialize());
    }

    backButtons.forEach(btn => {
        btn.addEventListener("click", function (e) {
            e.preventDefault();

            targetUrl = this.getAttribute("data-url");

            let isDirty = false;

            if (form && typeof $ !== "undefined") {
                isDirty = $(form).serialize() !== $(form).data('original');
            }

            console.log("Dirty:", isDirty);

            if (isDirty) {
                modal.show();
            } else {
                window.location.href = targetUrl;
            }
        });
    });

    if (confirmBackBtn) {
        confirmBackBtn.addEventListener("click", function () {
            if (targetUrl) {
                window.location.href = targetUrl;
            }
        });
    }

});