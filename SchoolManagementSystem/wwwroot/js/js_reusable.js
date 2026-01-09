//Create a reusable CSRF helper
function getCsrfToken() {
    const el = document.querySelector('input[name="__RequestVerificationToken"]');
    if (!el) throw new Error("CSRF token not found");
    return el.value;
}


//Create a reusable apiFetch function
async function apiFetch(url, method = "GET", body = null) {
    const options = {
        method,
        headers: {
            "Content-Type": "application/json",
            "X-CSRF-TOKEN": getCsrfToken()
        }
    };

    if (body) options.body = JSON.stringify(body);

    const response = await fetch(url, options);

    const contentType = response.headers.get("content-type");
    const data = contentType?.includes("application/json")
        ? await response.json()
        : null;

    if (!response.ok) {
        throw data ?? { message: "Server error" };
    }

    return data;
}



//Reusable modal open + data binding
async function openEditModal({
                                 modalId,
                                 fetchUrl,
                                 mapFields
                             }) {
    const modalEl = document.getElementById(modalId);
    const modal = new bootstrap.Modal(modalEl);
    modal.show();

    const data = await apiFetch(fetchUrl);

    Object.keys(mapFields).forEach(key => {
        document.getElementById(mapFields[key]).value = data[key] ?? "";
    });
}


//Reusable update handler
async function updateEntity({
                                url,
                                dto,
                                rowId,
                                updateRow
                            }) {
    await apiFetch(url, "POST", dto);

    const row = document.getElementById(rowId);
    if (row) updateRow(row, dto);

    const modal = bootstrap.Modal.getInstance(
        document.querySelector(".modal.show")
    );
    modal?.hide();

    Swal.fire({
        title: "Success!",
        text: "Updated successfully",
        icon: "success"
    });
}

//Reusable delete function
async function confirmAndDelete({
                                    url,
                                    id,
                                    rowSelector
                                }) {
    const result = await Swal.fire({
        title: "Are you sure?",
        text: "This action cannot be undone",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    });

    if (!result.isConfirmed) return;

    await apiFetch(url, "POST", { id });

    document.querySelector(rowSelector)?.remove();

    Swal.fire("Deleted!", "Record has been deleted.", "success");
}




function openEditParent(id) {
    openEditModal({
        modalId: "editParentModal",
        fetchUrl: `/Parent/GetById?id=${id}`,
        mapFields: {
            id: "editId",
            name: "editName",
            email: "editEmail",
            phone: "editPhone",
            address: "editAddress"
        }
    });
}


document.getElementById('updateParentForm')
    .addEventListener('submit', async e => {
        e.preventDefault();

        const dto = {
            Id: +editId.value,
            Name: editName.value,
            Email: editEmail.value,
            Phone: editPhone.value,
            Address: editAddress.value
        };

        await updateEntity({
            url: "/Parent/Update",
            dto,
            rowId: `parent-row-${dto.Id}`,
            updateRow: (row, d) => {
                row.querySelector(".parent-name").textContent = d.Name;
                row.querySelector(".parent-email").textContent = d.Email;
                row.querySelector(".parent-phone").textContent = d.Phone;
                row.querySelector(".parent-address").textContent = d.Address;
            }
        });
    });


function deleteParent(id) {
    confirmAndDelete({
        url: "/Parent/Delete",
        id,
        rowSelector: `#parent-row-${id}`
    });
}

