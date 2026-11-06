/* Increasing number of products */
document.addEventListener("DOMContentLoaded", function () {
    const qtyInput = document.getElementById('product-quantity');
    const hiddenQty = document.getElementById('hidden-quantity');
    const increaseBtn = document.getElementById('increase-qty');
    const decreaseBtn = document.getElementById('decrease-qty');

    if (increaseBtn && decreaseBtn && qtyInput) {
        increaseBtn.onclick = function () {
            let currentVal = parseInt(qtyInput.value) || 1;
            qtyInput.value = currentVal + 1;
            if (hiddenQty) hiddenQty.value = qtyInput.value;
        };

        decreaseBtn.onclick = function () {
            let currentVal = parseInt(qtyInput.value) || 1;
            if (currentVal > 1) {
                qtyInput.value = currentVal - 1;
                if (hiddenQty) hiddenQty.value = qtyInput.value;
            }
        };
    }
});

/* --- sorting categories --- */
function filter() {
    const catElement = document.getElementById("catFilter");
    const sortElement = document.getElementById("sortFilter");

    if (catElement && sortElement) {
        const cat = catElement.value;
        const sort = sortElement.value;

        window.location.href = `/Store?category=${encodeURIComponent(cat)}&sort=${sort}#catalog-section`;
    }
}

document.addEventListener("DOMContentLoaded", function () {
    if (window.location.hash === "#catalog-section") {
        const target = document.getElementById("catalog-section");
        if (target) target.scrollIntoView();
    }
});


// --- NAVIGATION ---
document.addEventListener("DOMContentLoaded", function () {
    const tabLinks = document.querySelectorAll('a[data-bs-toggle="tab"]');
    if (tabLinks.length > 0) {
        tabLinks.forEach(link => {
            link.addEventListener('click', function (e) {
                e.preventDefault();
                document.querySelectorAll('.profile-nav-item').forEach(li => li.classList.remove('active'));
                this.parentElement.classList.add('active');

                document.querySelectorAll('.tab-pane').forEach(pane => pane.classList.remove('show', 'active'));
                const targetId = this.getAttribute('href');
                const targetPane = document.querySelector(targetId);
                if (targetPane) {
                    targetPane.classList.add('show', 'active');
                }
            });
        });
    }

    //--- TOGGLE PASSWORD - CHANGE PASSWORD FORM ---
    const toggleButtons = document.querySelectorAll(".toggle-password");
    if (toggleButtons.length > 0) {
        toggleButtons.forEach(btn => {
            btn.addEventListener("click", function () {
                const targetId = this.getAttribute("data-target");
                const input = document.getElementById(targetId);
                const icon = this.querySelector("i");

                if (input && input.type === "password") {
                    input.type = "text";
                    icon.classList.replace("fa-eye", "fa-eye-slash");
                } else if (input) {
                    input.type = "password";
                    icon.classList.replace("fa-eye-slash", "fa-eye");
                }
            });
        });
    }

    const passError = document.querySelector("#password-tab .text-danger");
    if (passError && passError.innerText.trim() !== "") {
        const passTabBtn = document.querySelector('a[href="#password-tab"]');
        if (passTabBtn) passTabBtn.click();
    }
});


//-- Profile Avatars --//
document.addEventListener("DOMContentLoaded", function () {
    var tabLinks = document.querySelectorAll('.profile-nav a[data-bs-toggle="tab"]');
    tabLinks.forEach(function (link) {
        link.addEventListener('shown.bs.tab', function (e) {
            document.querySelectorAll('.profile-nav-item').forEach(li => li.classList.remove('active'));
            e.target.closest('.profile-nav-item').classList.add('active');
        });
    });

    var fileInput = document.getElementById('avatarFileInput');
    var avatarPreview = document.getElementById('profileAvatarPreview');

    if (fileInput && avatarPreview) {
        fileInput.addEventListener('change', function () {
            var file = this.files[0];
            if (file) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    avatarPreview.setAttribute('src', e.target.result);
                }
                reader.readAsDataURL(file);
            }
        });
    }
});

// --- PREVIEW PHOTO PRODUCT EDIT ---
document.addEventListener("DOMContentLoaded", function () {
    const imageFileInput = document.getElementById('imageFile');
    const imagePreview = document.getElementById('imagePreview');

    if (imageFileInput && imagePreview) {
        imageFileInput.addEventListener('change', function () {
            const file = this.files[0];
            if (file) {
                imagePreview.src = URL.createObjectURL(file);
            }
        });
    }
});