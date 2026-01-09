// Open modal and populate with data
function openEditParent(id, options = {}) {
    const {
        modalSelector = '#editParentModal',
        idFieldSelector = '#editId',
        nameFieldSelector = '#editName',
        emailFieldSelector = '#editEmail',
        phoneFieldSelector = '#editPhone',
        addressFieldSelector = '#editAddress',
        endpoint = 'Parent/GetById'
    } = options;

    const modalEl = $(modalSelector);
    const modal = new bootstrap.Modal(modalEl);
    modal.show();

    fetch(`${endpoint}?id=${id}`)
        .then(response => response.json())
        .then(data => {
            $(idFieldSelector).val(data.id);
            $(nameFieldSelector).val(data.name);
            $(emailFieldSelector).val(data.email);
            $(phoneFieldSelector).val(data.phone);
            $(addressFieldSelector).val(data.address);
        })
        .catch(error => {
            console.error('Error loading parent data:', error);
            alert('Failed to load parent information');
        });
}

// Update parent with configurable parameters
function updateParentAJAX(dto, options = {}) {
    const {
        tokenSelector = 'input[name="__RequestVerificationToken"]',
        endpoint = '/Parent/Update',
        successCallback = defaultUpdateSuccess,
        errorCallback = defaultUpdateError,
        rowSelector = (id) => `#parent-row-${id}`,
        modalSelector = '#editParentModal',
        successAlertOptions = {
            title: "Success!",
            text: "Parent information updated successfully.",
            imageUrl: "https://i.pinimg.com/originals/28/19/f4/2819f40ba32623309d48433fd7166b7d.gif",
            imageWidth: 400,
            imageHeight: 200,
            imageAlt: "Custom image"
        }
    } = options;

    const token = document.querySelector(tokenSelector)?.value;

    fetch(endpoint, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "X-CSRF-TOKEN": token
        },
        body: JSON.stringify(dto)
    })
        .then(async response => {
            const type = response.headers.get("content-type");

            if (!response.ok) {
                const err = type?.includes("application/json")
                    ? await response.json()
                    : { message: "Server error" };
                throw err;
            }

            return response.json();
        })
        .then(data => {
            if (typeof successCallback === 'function') {
                successCallback(dto, {
                    rowSelector,
                    modalSelector,
                    successAlertOptions
                });
            } else {
                defaultUpdateSuccess(dto, {
                    rowSelector,
                    modalSelector,
                    successAlertOptions
                });
            }
        })
        .catch(err => {
            if (typeof errorCallback === 'function') {
                errorCallback(err);
            } else {
                defaultUpdateError(err);
            }
        });
}

// Default success handler for update
function defaultUpdateSuccess(dto, options = {}) {
    const {
        rowSelector,
        modalSelector,
        successAlertOptions
    } = options;

    const row = document.querySelector(rowSelector(dto.Id));

    if (row) {
        const nameElement = row.querySelector(".parent-name");
        const emailElement = row.querySelector(".parent-email");
        const phoneElement = row.querySelector(".parent-phone");
        const addressElement = row.querySelector(".parent-address");

        if (nameElement) {
            nameElement.innerHTML =
                `<i class="fas fa-user-circle me-2 text-primary"></i>${dto.Name}`;
        }
        if (emailElement) emailElement.textContent = dto.Email;
        if (phoneElement) phoneElement.textContent = dto.Phone;
        if (addressElement) addressElement.textContent = dto.Address;
    }

    const modal = bootstrap.Modal.getInstance(
        document.querySelector(modalSelector)
    );
    if (modal) modal.hide();

    Swal.fire(successAlertOptions);
}

// Default error handler for update
function defaultUpdateError(err) {
    alert(err.message || "An error occurred while updating");
}

// Delete parent with configurable parameters
function deleteParent(id, options = {}) {
    const {
        tokenSelector = 'input[name="__RequestVerificationToken"]',
        endpoint = '/Parent/Delete',
        successCallback = defaultDeleteSuccess,
        errorCallback = defaultDeleteError,
        rowSelector = (id) => `#parent-row-${id}`,
        confirmOptions = {
            title: "Are you sure?",
            text: "You won't be able to revert this!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "Yes, delete it!"
        },
        successAlertOptions = {
            title: "Deleted!",
            text: "Parent has been deleted successfully.",
            icon: "success"
        }
    } = options;

    const token = document.querySelector(tokenSelector)?.value;

    Swal.fire(confirmOptions).then((result) => {
        if (result.isConfirmed) {
            fetch(endpoint, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "X-CSRF-TOKEN": token
                },
                body: JSON.stringify({ id })
            })
                .then(async response => {
                    let data;
                    try {
                        data = await response.json();
                    } catch {
                        throw { message: "Server returned invalid response" };
                    }

                    if (!response.ok) throw data;
                    return data;
                })
                .then(data => {
                    if (typeof successCallback === 'function') {
                        successCallback(id, {
                            rowSelector,
                            successAlertOptions
                        });
                    } else {
                        defaultDeleteSuccess(id, {
                            rowSelector,
                            successAlertOptions
                        });
                    }
                })
                .catch(err => {
                    if (typeof errorCallback === 'function') {
                        errorCallback(err);
                    } else {
                        defaultDeleteError(err);
                    }
                });
        }
    });
}

// Default success handler for delete
function defaultDeleteSuccess(id, options = {}) {
    const {
        rowSelector,
        successAlertOptions
    } = options;

    const row = document.querySelector(rowSelector(id));
    if (row) row.remove();

    Swal.fire(successAlertOptions);
}

// Default error handler for delete
function defaultDeleteError(err) {
    alert(err.message ?? "Delete failed");
}

// Initialize form submit handler
function initializeUpdateForm(options = {}) {
    const {
        formSelector = '#updateParentForm',
        idFieldSelector = '#editId',
        nameFieldSelector = '#editName',
        emailFieldSelector = '#editEmail',
        phoneFieldSelector = '#editPhone',
        addressFieldSelector = '#editAddress',
        updateFunction = updateParentAJAX
    } = options;

    const form = document.querySelector(formSelector);
    if (!form) return;

    form.addEventListener('submit', function(e) {
        e.preventDefault();

        const dto = {
            Id: parseInt(document.querySelector(idFieldSelector).value),
            Name: document.querySelector(nameFieldSelector).value,
            Email: document.querySelector(emailFieldSelector).value,
            Phone: document.querySelector(phoneFieldSelector).value,
            Address: document.querySelector(addressFieldSelector).value
        };

        updateFunction(dto);
    });
}

// Example usage with custom configuration:
/*
// Custom open with different selectors
openEditParent(1, {
    modalSelector: '#customModal',
    nameFieldSelector: '#customName',
    endpoint: 'CustomParent/GetById'
});

// Custom update with different success handler
updateParentAJAX(dto, {
    successCallback: (dto, options) => {
        console.log('Custom success:', dto);
        // Custom logic here
    },
    successAlertOptions: {
        title: "Custom Success!",
        text: "Updated with custom message",
        icon: "success"
    }
});

// Custom delete with different confirmation
deleteParent(1, {
    confirmOptions: {
        title: "Confirm Deletion",
        text: "This will permanently remove the parent record.",
        icon: "question",
        confirmButtonText: "Delete",
        cancelButtonText: "Cancel"
    }
});

// Initialize with custom form
initializeUpdateForm({
    formSelector: '#customUpdateForm',
    idFieldSelector: '#customId',
    updateFunction: customUpdateFunction
});
*/

// Initialize default form handler on DOM ready
document.addEventListener('DOMContentLoaded', function() {
    initializeUpdateForm();
});