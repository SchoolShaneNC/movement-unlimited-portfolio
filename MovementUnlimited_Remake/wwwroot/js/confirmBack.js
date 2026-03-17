document.addEventListener("DOMContentLoaded", function () {
    const backButtons = document.querySelectorAll(".btn-back[data-url]");
    const confirmBackBtn = document.getElementById("confirmBackBtn");
    const modalElement = document.getElementById('confirmBackModal');
    const modal = new bootstrap.Modal(modalElement);

    let targetUrl = null;

    backButtons.forEach(btn => {
        btn.addEventListener("click", function (e) {
            e.preventDefault();

            targetUrl = this.getAttribute("data-url");

            const form = document.querySelector("form");
            const isDirty = form && $(form).serialize() !== $(form).data('original');

            if (isDirty) {
                modal.show();
            } else {
                window.location.href = targetUrl;
            }
        });
    });

    //Handle confirm back button click
    confirmBackBtn.addEventListener("click", function () {
        if (targetUrl) {
            window.location.href = targetUrl;
        }
    });

    const form = document.querySelector("form");
    if (form) {
        $(form).data('original', $(form).serialize());
    }
});