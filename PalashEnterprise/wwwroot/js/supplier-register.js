(function () {
    "use strict";

    const rowsBody = document.getElementById("productRowsBody");
    const addRowBtn = document.getElementById("addProductRowBtn");
    const form = document.getElementById("supplierForm");
    const msgBox = document.getElementById("supplierFormMsg");
    let rowCount = 0;

    function addProductRow() {
        rowCount++;
        const tr = document.createElement("tr");
        tr.innerHTML =
            '<td><input type="text" class="prod-name" placeholder="e.g. Basmati Rice 5kg" ' +
            'style="width:100%;padding:9px 12px;border:1px solid var(--border);border-radius:9px;font-size:13px;"></td>' +
            '<td><input type="file" class="prod-image" accept="image/*" ' +
            'style="width:100%;font-size:12.5px;"></td>' +
            '<td><button type="button" class="btn btn-danger-ghost small remove-row-btn">Remove</button></td>';
        rowsBody.appendChild(tr);

        tr.querySelector(".remove-row-btn").addEventListener("click", function () {
            tr.remove();
        });
    }

    addRowBtn.addEventListener("click", addProductRow);

    // Start with one empty row so the form doesn't look empty.
    addProductRow();

    function showMessage(text, isError) {
        msgBox.style.display = "flex";
        msgBox.style.borderColor = isError ? "var(--danger)" : "var(--success)";
        msgBox.style.color = isError ? "var(--danger)" : "var(--success)";
        msgBox.textContent = text;
    }

    form.addEventListener("submit", async function (e) {
        e.preventDefault();
        msgBox.style.display = "none";

        const submitBtn = form.querySelector('button[type="submit"]');
        submitBtn.disabled = true;

        try {
            const formData = new FormData();
            formData.append("SupplierName", document.getElementById("supName").value.trim());
       
            formData.append("Mobile", document.getElementById("supMobile").value.trim());
            formData.append("Email", document.getElementById("supEmail").value.trim());
            formData.append("Gstin", document.getElementById("supGstin").value.trim());
           
            formData.append("Address", document.getElementById("supAddress").value.trim());
            formData.append("City", document.getElementById("supCity").value.trim());
            formData.append("State", document.getElementById("supState").value.trim());
            formData.append("PinCode", document.getElementById("supPincode").value.trim());
            formData.append("Remarks", document.getElementById("supRemarks").value.trim());

            // ProductNames[i] and ProductImages[i] must stay paired by index —
            // always append both for every row, even if the image is empty.
            const rows = rowsBody.querySelectorAll("tr");
            rows.forEach(function (row) {
                const name = row.querySelector(".prod-name").value.trim();
                const fileInput = row.querySelector(".prod-image");
                const file = fileInput.files.length ? fileInput.files[0] : null;

                if (!name && !file) return; // skip fully-empty rows

                formData.append("ProductNames", name);
                if (file) {
                    formData.append("ProductImages", file, file.name);
                } else {
                    formData.append("ProductImages", new Blob([]), "none");
                }
            });

            const response = await fetch("/Admin/SaveSupplier", {
                method: "POST",
                body: formData
            });

            const result = await response.json();

            if (response.ok && result.success) {
                showMessage(result.message || "Supplier registered successfully.", false);
                form.reset();
                rowsBody.innerHTML = "";
                rowCount = 0;
                addProductRow();
            } else {
                showMessage(result.message || "Unable to save supplier. Please check the form and try again.", true);
            }
        } catch (err) {
            showMessage("Something went wrong while saving. Please try again.", true);
            console.error(err);
        } finally {
            submitBtn.disabled = false;
        }
    });

    document.getElementById("clearFormBtn").addEventListener("click", function () {
        msgBox.style.display = "none";
        rowsBody.innerHTML = "";
        rowCount = 0;
        addProductRow();
    });
})();
