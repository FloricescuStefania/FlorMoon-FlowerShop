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

    // Open the Order History tab when the address ends with #orders-tab
    if (window.location.hash === "#orders-tab") {
        const ordersTabBtn = document.querySelector('a[href="#orders-tab"]');
        if (ordersTabBtn) ordersTabBtn.click();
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


// -- Wishlist heart -- //
document.addEventListener("DOMContentLoaded", function () {
    const wishlistButtons = document.querySelectorAll(".btn-wishlist-toggle");

    let localWishlist = JSON.parse(localStorage.getItem("wishlist")) || [];
    localWishlist.forEach(productId => {
        const heartIcon = document.getElementById(`heart-${productId}`);
        if (heartIcon) {
            heartIcon.classList.remove("far");
            heartIcon.classList.add("fas");
            heartIcon.style.color = "#e74c3c";
        }
    });

    wishlistButtons.forEach(button => {
        button.addEventListener("click", function (e) {
            const isLogged = button.getAttribute("data-logged") === "true";

            if (!isLogged) {
                e.preventDefault();

                const productId = parseInt(this.getAttribute("data-product-id"));
                const heartIcon = this.querySelector(".heart-icon");
                let wishlist = JSON.parse(localStorage.getItem("wishlist")) || [];

                if (wishlist.includes(productId)) {
                    wishlist = wishlist.filter(id => id !== productId);
                    heartIcon.classList.remove("fas");
                    heartIcon.classList.add("far");
                    heartIcon.style.color = "#333";
                } else {
                    wishlist.push(productId);
                    heartIcon.classList.remove("far");
                    heartIcon.classList.add("fas");
                    heartIcon.style.color = "#e74c3c";
                }

                localStorage.setItem("wishlist", JSON.stringify(wishlist));
            }
        });
    });
});

//-- Guest Wishlist --//
    document.addEventListener("DOMContentLoaded", function () {
        const guestGrid = document.getElementById("guest-wishlist-grid");
        if (!guestGrid) return;

        let wishlist = JSON.parse(localStorage.getItem("wishlist")) || [];

        if (wishlist.length === 0) {
            document.getElementById("guest-empty-state").style.display = "block";
            return;
        }

        const params = new URLSearchParams();
        wishlist.forEach(id => params.append("ids", id));

        fetch(`/Wishlist/GetGuestProducts?${params.toString()}`)
            .then(response => response.json())
            .then(products => {
                if (products.length === 0) {
                    document.getElementById("guest-empty-state").style.display = "block";
                    return;
                }

                document.getElementById("guest-title").style.display = "block";
                guestGrid.innerHTML = "";

                products.forEach(product => {
                    const card = document.createElement("div");
                    card.className = "wishlist-card-simple";
                    card.id = `guest-card-${product.productID}`;

                    const link = document.createElement("a");
                    link.href = `/Store/Product/${product.productID}`;
                    link.className = "product-info-link";

                    const imageContainer = document.createElement("div");
                    imageContainer.className = "image-container";
                    const img = document.createElement("img");
                    img.src = `/Images/${product.imagePath || 'no-image.png'}`;
                    img.alt = product.productName;
                    img.dataset.fallback = "/Images/no-image.png";
                    setupImageFallback(img);
                    imageContainer.appendChild(img);

                    const name = document.createElement("h5");
                    name.className = "product-name-wish";
                    name.textContent = product.productName;

                    const price = document.createElement("p");
                    price.className = "product-price-wish";
                    price.textContent = `${product.price.toFixed(2)} €`;

                    link.append(imageContainer, name, price);

                    const removeBtn = document.createElement("button");
                    removeBtn.type = "button";
                    removeBtn.className = "btn-wishlist-remove";
                    removeBtn.textContent = "Remove";
                    removeBtn.addEventListener("click", function () {
                        removeGuestItem(product.productID);
                    });

                    card.append(link, removeBtn);
                    guestGrid.appendChild(card);
                });
            })
            .catch(error => console.error("Error fetching guest wishlist:", error));
    });


function removeGuestItem(productId) {
    let wishlist = JSON.parse(localStorage.getItem("wishlist")) || [];
    wishlist = wishlist.filter(id => id !== productId);
    localStorage.setItem("wishlist", JSON.stringify(wishlist));

    const card = document.getElementById(`guest-card-${productId}`);
    if (card) card.remove();

    if (wishlist.length === 0) {
        document.getElementById("guest-title").style.display = "none";
        document.getElementById("guest-empty-state").style.display = "block";
    }
}


// --- HELPERS FOR ELEMENTS THAT USED INLINE HANDLERS ---

// Image fallback: <img data-fallback="/Images/no-image.png">
function setupImageFallback(img) {
    const fallback = img.dataset.fallback;
    if (!fallback) return;

    const useFallback = function () {
        if (!img.src.endsWith(fallback)) img.src = fallback;
    };

    img.addEventListener("error", useFallback);
    if (img.complete && img.naturalWidth === 0) useFallback();
}

document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll("img[data-fallback]").forEach(setupImageFallback);

    // Catalog filters: <select data-filter-change>
    document.querySelectorAll("[data-filter-change]").forEach(el => {
        el.addEventListener("change", filter);
    });

    // Submit a form from a link: <a data-submit-form="formId">
    document.querySelectorAll("[data-submit-form]").forEach(link => {
        link.addEventListener("click", function (e) {
            e.preventDefault();
            const form = document.getElementById(this.dataset.submitForm);
            if (form) form.submit();
        });
    });

    // Edit review: <button data-toggle-edit="reviewId">
    document.querySelectorAll("[data-toggle-edit]").forEach(btn => {
        btn.addEventListener("click", function () {
            const id = this.dataset.toggleEdit;
            const displayDiv = document.getElementById("display-review-" + id);
            const editDiv = document.getElementById("edit-form-" + id);
            if (!displayDiv || !editDiv) return;

            const opening = editDiv.style.display === "none";
            editDiv.style.display = opening ? "block" : "none";
            displayDiv.style.display = opening ? "none" : "block";
        });
    });
});

// Confirmation before submit: <form data-confirm="Are you sure?">
document.addEventListener("submit", function (e) {
    const message = e.target.dataset ? e.target.dataset.confirm : null;
    if (message && !confirm(message)) {
        e.preventDefault();
    }
});


// --- CHECKOUT: fill / clear the address and phone from the saved profile data ---
document.addEventListener("DOMContentLoaded", function () {
    const checkbox = document.getElementById("useDefault");
    const address = document.getElementById("Address");
    const phone = document.getElementById("PhoneNumber");
    if (!checkbox || !address || !phone) return;

    checkbox.addEventListener("change", async function () {
        if (!checkbox.checked) {
            address.value = "";
            phone.value = "";
            return;
        }

        try {
            const response = await fetch("/ShoppingCart/SavedData", { credentials: "same-origin" });
            if (!response.ok) return;
            const data = await response.json();
            address.value = data.address;
            phone.value = data.phone;
        } catch (error) {
            console.error("Error loading saved data:", error);
        }
    });
});
