/* ===============================
   CSRF Helper (ASP.NET)
================================ */
function getCsrfToken() {
    const token = $('input[name="__RequestVerificationToken"]').val();
    if (!token) throw new Error("CSRF token not found");
    return token;
}
/* ===============================
   Reusable AJAX Helper
================================ */
function apiAjax(url, method = "GET", data = null) {
    const headers = {};
    if (method !== "GET") {
        headers["X-CSRF-TOKEN"] = getCsrfToken();
    }

    return $.ajax({
        url: url,
        method: method,
        contentType: "application/json",
        dataType: "json",
        headers: headers,
        data: data ? JSON.stringify(data) : null
    }).fail(xhr => {
        const err = xhr.responseJSON ?? { message: "Server error" };
        throw err;
    });
}


/* ===============================
   Reusable Modal + Data Binding
================================ */
async function openEditModal({ modalId, fetchUrl, mapFields,onAfterLoad  }) {
    const modalEl = $(`#${modalId}`);
    modalEl.modal('show');

    const data = await apiAjax(fetchUrl);

    $.each(mapFields, function (key, inputId) {
        let value = data[key];

        // ✅ Fix for date input
        if (value && typeof value === "string" && value.includes("T0")) {
            value = value.split("T")[0];
        }
        
        $(`#${inputId}`).val(value ?? "").trigger("change");
    });
<<<<<<< HEAD
    // 🔥 hook for nested data
    if (typeof onAfterLoad === "function") {
        onAfterLoad(data);
    }
=======
>>>>>>> origin/master
 
}


/* ===============================
   Reusable Update Handler
================================ */
async function updateEntity({ url, dto, rowId, updateRow }) {
    await apiAjax(url, "POST", dto);

    const row = $(`#${rowId}`);
    if (row.length) updateRow(row, dto);

    $('.modal.show').modal('hide');
    
    Swal.fire({
        title: "Success!",
        text: "Updated successfully",
        icon: "success"
    });
    row.addClass('row-updated');
    setTimeout(() => {
        row.removeClass('row-updated');
    }, 30000);
}


/* ===============================
   Reusable Delete Handler
================================ */
async function confirmAndDelete({ url, id, rowSelector }) {
    const result = await Swal.fire({
        title: "Are you sure?",
        text: "This action cannot be undone",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    });

    if (!result.isConfirmed) return;

    await apiAjax(url, "POST", { id });

    $(rowSelector).remove();

    Swal.fire("Deleted!", "Record has been deleted.", "success");
}



/* ===============================
   Reusable Modal Manager
================================ */
const ModalManager = {

    /**
     * Initialize a modal with dynamic content loading
     * @param {string} modalId - The ID of the modal element
     * @param {Object} options - Configuration options
     * @param {string} options.title - Modal title
     * @param {string} options.size - Modal size (sm, lg, xl, or empty)
     * @param {boolean} options.backdropStatic - Prevent closing on backdrop click
     * @param {Function} options.onShow - Callback when modal is shown
     * @param {Function} options.onHide - Callback when modal is hidden
     * @param {Function} options.onSubmit - Callback when submit button is clicked
     */
    initModal: function(modalId, options = {}) {
        const defaultOptions = {
            title: 'Modal',
            size: '',
            backdropStatic: false,
            onShow: null,
            onHide: null,
            onSubmit: null,
            submitText: 'Save',
            cancelText: 'Cancel',
            showFooter: true,
            closeOnSubmit: true
        };

        const config = { ...defaultOptions, ...options };
        const $modal = $(`#${modalId}`);

        if (!$modal.length) {
            console.error(`Modal with ID "${modalId}" not found`);
            return null;
        }

        // Set modal size class
        if (config.size) {
            $modal.find('.modal-dialog').addClass(`modal-${config.size}`);
        }

        // Set backdrop option
        if (config.backdropStatic) {
            $modal.data('bs-modal', { backdrop: 'static', keyboard: false });
        }

        // Set title
        if (config.title) {
            $modal.find('.modal-title').text(config.title);
        }

        // Configure footer
        const $footer = $modal.find('.modal-footer');
        if (config.showFooter) {
            $footer.show();

            // Update button texts
            $footer.find('.btn-primary').text(config.submitText);
            $footer.find('.btn-secondary').text(config.cancelText);

            // Handle submit button
            $footer.find('.btn-primary').off('click').on('click', function(e) {
                e.preventDefault();
                if (typeof config.onSubmit === 'function') {
                    config.onSubmit($modal);
                }
                if (config.closeOnSubmit) {
                    $modal.modal('hide');
                }
            });
        } else {
            $footer.hide();
        }

        // Set up event handlers
        $modal.off('shown.bs.modal hidden.bs.modal');

        if (typeof config.onShow === 'function') {
            $modal.on('shown.bs.modal', function() {
                config.onShow($modal);
            });
        }

        if (typeof config.onHide === 'function') {
            $modal.on('hidden.bs.modal', function() {
                config.onHide($modal);
            });
        }

        return {
            show: function() {
                $modal.modal('show');
            },
            hide: function() {
                $modal.modal('hide');
            },
            toggle: function() {
                $modal.modal('toggle');
            },
            getElement: function() {
                return $modal;
            },
            loadContent: function(url, data = null) {
                return this.loadContentAsync(url, data);
            },
            loadContentAsync: async function(url, data = null) {
                try {
                    const response = await apiAjax(url, 'GET', data);
                    $modal.find('.modal-body').html(response.html || response);
                    return response;
                } catch (error) {
                    console.error('Failed to load modal content:', error);
                    this.showError('Failed to load content');
                    throw error;
                }
            },
            showError: function(message) {
                $modal.find('.modal-body').html(`
                    <div class="alert alert-danger">
                        <i class="fas fa-exclamation-triangle"></i>
                        ${message}
                    </div>
                `);
            },
            showLoading: function() {
                $modal.find('.modal-body').html(`
                    <div class="text-center p-4">
                        <div class="spinner-border text-primary" role="status">
                            <span class="visually-hidden">Loading...</span>
                        </div>
                        <p class="mt-2">Loading...</p>
                    </div>
                `);
            },
            resetForm: function() {
                $modal.find('form').each(function() {
                    if ($(this).data('reset') !== false) {
                        $(this)[0].reset();
                        $(this).find('.is-invalid').removeClass('is-invalid');
                        $(this).find('.invalid-feedback').remove();
                    }
                });
            }
        };
    },

    /**
     * Open a modal with dynamic content from an ASP.NET endpoint
     * @param {string} url - Endpoint URL to load content from
     * @param {Object} options - Modal and AJAX options
     */
    openModal: async function(url, options = {}) {
        const modalId = options.modalId || 'dynamicModal';

        // Create modal if it doesn't exist
        if (!$(`#${modalId}`).length) {
            this.createModalElement(modalId, options);
        }

        const modal = this.initModal(modalId, options);

        if (options.showLoading !== false) {
            modal.showLoading();
        }

        modal.show();

        if (url) {
            try {
                await modal.loadContentAsync(url, options.data);
            } catch (error) {
                // Error already handled in loadContentAsync
            }
        }

        return modal;
    },

    /**
     * Create a modal HTML element dynamically
     * @param {string} id - Modal ID
     * @param {Object} options - Modal options
     */
    createModalElement: function(id, options = {}) {
        const modalHtml = `
            <div class="modal fade" id="${id}" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog ${options.size ? `modal-${options.size}` : ''}">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title">${options.title || 'Modal'}</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <!-- Content will be loaded here -->
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                                ${options.cancelText || 'Cancel'}
                            </button>
                            <button type="button" class="btn btn-primary">
                                ${options.submitText || 'Save'}
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        `;

        $('body').append(modalHtml);
    },

    /**
     * Submit form data from modal to ASP.NET endpoint
     * @param {string} url - Endpoint URL
     * @param {jQuery} $modal - Modal element
     * @param {Object} options - AJAX options
     */
    submitForm: async function(url, $modal, options = {}) {
        const form = $modal.find('form')[0];
       
      /*  if (!form) {
            throw new Error('No form found in modal');
        }

        if (!form.checkValidity()) {
            form.classList.add('was-validated');
            return;
        }*/

        const formData = new FormData(form);
      
        const submitBtn = $modal.find('.btn-primary');
        const originalText = submitBtn.html();

        try {
            // Show loading state
            submitBtn.prop('disabled', true).html(`
                <span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
                Processing...
            `);
            const headers = {};
            const method = (options.method || 'POST').toUpperCase();
            if (method !== 'GET') {
                headers["X-CSRF-TOKEN"] = getCsrfToken();
            }

            // Use your existing apiAjax function
            const response = await $.ajax({
                url: url,
                method: options.method || 'POST',
                data: formData,
                processData: false,
                contentType: false,
                headers: headers
            });
           
            if (options.onSuccess) {
                showToast(['success'])
             /*   options.onSuccess(response, $modal);*/
            } else {
              
                $modal.modal('hide');
                if (response.message) {
                    this.showToast('Success', response.message, 'success');
                }
            }

            return response;

        } catch (error) {
            console.error('Form submission error:', error);

            if (options.onError) {
                options.onError(error, $modal);
                showToast(['error'])
                //const types = ['default', 'success', 'error', 'info'];

            } else {
               
                showToast(['error'])
                
                const errorMessage = error.responseJSON?.message || 'An error occurred';
                this.showToast('Error', errorMessage, 'danger');
            }

            throw error;
        } finally {
            // Restore button state
            submitBtn.prop('disabled', false).html(originalText);
        }
    },

    /**
     * Show a toast notification
     * @param {string} title - Toast title
     * @param {string} message - Toast message
     * @param {string} type - Bootstrap alert type (success, danger, warning, info)
     */
    showToast: function(title, message, type = 'info') {
        const toastId = 'toast-' + Date.now();
        const toastHtml = `
            <div id="${toastId}" class="toast align-items-center text-bg-${type} border-0" role="alert">
                <div class="d-flex">
                    <div class="toast-body">
                        <strong>${title}:</strong> ${message}
                    </div>
                    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
                </div>
            </div>
        `;

        $('#toastContainer').append(toastHtml);
        const toast = new bootstrap.Toast(document.getElementById(toastId));
        toast.show();

        // Remove toast after it's hidden
        $(`#${toastId}`).on('hidden.bs.toast', function() {
            $(this).remove();
        });
    }
};

// Create toast container if it doesn't exist
if (!$('#toastContainer').length) {
    $('body').append('<div id="toastContainer" class="toast-container position-fixed top-0 end-0 p-3"></div>');
}





//==============================================================///
//parent js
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

function openEditTeacher(id) {
    openEditModal({
        modalId: "editTeacherModal",
        fetchUrl: `/Teacher/GetById?id=${id}`,
        mapFields: {
            id: "editId",
            teacherId: "editTeacherId",
            name: "editName",
            email: "editEmail",
            phone: "editPhone",
            hireDate: "editHireDate",
<<<<<<< HEAD
            subjectspecialization:"editSubject",
            GradeLevel:"editGradeLevel",
            SectionId:"editSectionId",
        },
        onAfterLoad: (data) => {
            if (data.classes && data.classes.length > 0) {
                $('#editGradeLevel').val(data.classes[0].gradeLevel);
                $('#editSectionId').val(data.classes[0].sectionId);
            } else {
                $('#editGradeLevel').val('');
                $('#editSectionId').val('');
            }
=======
            subjectspecialization:"editSubject"
>>>>>>> origin/master
        }
    });
}


/*
||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||
                        update form 
|||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||| 
*/
$('#updateParentForm').on('submit', async function (e) {
    e.preventDefault();

    const dto = {
        Id: +$('#editId').val(),
        Name: $('#editName').val(),
        Email: $('#editEmail').val(),
        Phone: $('#editPhone').val(),
        Address: $('#editAddress').val()
    };

    await updateEntity({
        url: "/Parent/Update",
        dto,
        rowId: `parent-row-${dto.Id}`,
        updateRow: (row, d) => {
            row.find(".parent-name").html(`
        <i class="fas fa-user-circle me-2 text-primary"></i>
        ${d.Name}
    `);
           
            row.find(".parent-email").text(d.Email);
            row.find(".parent-phone").text(d.Phone);
            row.find(".parent-address").text(d.Address);
        }
    });
});

$('#updateTeacherForm').on('submit', async function (e) {
    e.preventDefault();
    console.log(123)
    const dto = {
        Id: +$('#editId').val(),
        Name: $('#editName').val(),
        Email: $('#editEmail').val(),
        Phone: $('#editPhone').val(),
        Address: $('#editAddress').val(),
        HireDate: $('#editHireDate').val(),
        SubjectSpecialization: $('#editSubject').val(),
<<<<<<< HEAD
        Classes: [
            {
                GradeLevel: +$('#editGradeLevel').val(),
                SectionId: $('#editSectionId').val()
            }
        ]
=======
>>>>>>> origin/master
    };

    await updateEntity({
        url: "/Teacher/Update",
        dto,
        rowId: `teacher-cards-${dto.Id}`,
        updateRow: (card, d) => {
            card.find(".teacher-name").text(d.Name);

            card.find(".fa-envelope")
                .next("span")
                .text(d.Email);

            card.find(".fa-phone")
                .next("span")
                .text(d.Phone);

            card.find(".subject-badge").text(d.SubjectSpecialization);
            card.find(".teacher-info-item div div").first()
                .text(d.SubjectSpecialization);

            card.find(".hire-date")
                .text(new Date(d.HireDate).toLocaleDateString());
<<<<<<< HEAD

            // Update classes
            const classesHtml = d.Classes && d.Classes.length > 0
                ? d.Classes.map(c => `<div class="teacher-class">Grade ${c.GradeLevel} - Section ${c.SectionId}</div>`).join('')
                : '<div class="teacher-class">No Classes</div>';

            card.find(".teacher-classes").html(`
            <h5>Classes:</h5>
            ${classesHtml}
        `);
=======
>>>>>>> origin/master
        }
    });
});

/*
|||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||
*/


//
function deleteParent(id) {
    confirmAndDelete({
        url: "/Parent/Delete",
        id,
        rowSelector: `#parent-row-${id}`
    });
}
//====================== end parent========================================///

$(document).ready(function () {
    let allSubjects = new Set(); // Store unique subjects

    PagedDataLoader.init({
        url: "/Teacher/GetPaged",
        pageSize: 6,
        container: "#teachersGrid",
        pagination: "#pagination",
        searchInput: "#searchInput",
        sortSelect: "#sortSelect",
        subjectFilter: "#subjectFilter",

        // Callback when data is loaded
        onDataLoaded: function(items) {
            updateSubjectFilter(items);
            const newCount = countNewThisMonth(items);
            document.getElementById("teacher-new").innerText = newCount;
        },

        onError: function(xhr, status, error) {
            console.error("AJAX Error:", error);
            console.error("Status:", status);
        },

        renderItem: function (t) {
            // Store subject if present
            if (t.subjectspecialization) {
                allSubjects.add(t.subjectspecialization);
            }

            // Generate initials from name (max 2 letters)
            const initials = t.name && t.name.trim() !== ''
                ? t.name
                    .split(' ')
                    .filter(part => part.length > 0)
                    .map(x => x[0])
                    .join('')
                    .substring(0, 2)
                    .toUpperCase()
                : '??';

            // Format hire date

  
            let hireDate = 'N/A';
            if (t.hireDate) {
                try {
                    hireDate = new Date(t.hireDate).toLocaleDateString();
                } catch (e) {
                    hireDate = t.hireDate;
                }
            }
            
            // Render classes if any
            const classesHtml = t.classes && t.classes.length > 0
                ? t.classes.map(c => `<div class="teacher-class">Grade ${c.gradeLevel} - Section ${c.sectionId}</div>`).join('')
                : '<div class="teacher-class">No Classes</div>';

            return `
        <div class="col-lg-4 col-md-6 teachers-card" id="teacher-cards-${t.id}">
            <div class="teacher-card">
                <div class="teacher-header text-center">
                    <div class="teacher-avatar">${initials}</div>
                    <div class="teacher-name">${t.name || 'N/A'}</div>
                    <div class="teacher-id">ID: ${t.teacherId || 'N/A'}</div>
                </div>
                <div class="teacher-body">
                    <div class="teacher-info-item">
                        <i class="fas fa-envelope"></i>
                        <span>${t.email || 'N/A'}</span>
                    </div>
                    <div class="teacher-info-item">
                        <i class="fas fa-phone"></i>
                        <span>${t.phone || 'N/A'}</span>
                    </div>
                    <div class="teacher-info-item">
                        <i class="fas fa-book"></i>
                        <div>
                            <div>${t.subjectspecialization || 'N/A'}</div>
                            <span class="subject-badge">${t.subjectspecialization || ''}</span>
                        </div>
                    </div>
                    <div class="teacher-info-item">
                        <i class="fas fa-calendar-alt"></i>
                        <div>
                            <div>Hired</div>
                            <span class="hire-date">${hireDate}</span>
                        </div>
                    </div>

                    <!-- Classes -->
                    <div class="teacher-classes">
                        <h5>Classes:</h5>
                        ${classesHtml}
                    </div>

                    <div class="action-buttons">
                        <button class="action-btn action-btn-view" data-id="${t.teacherId}">
                            <i class="fas fa-eye"></i> View
                        </button>
                        <button class="action-btn action-btn-edit" onclick="openEditTeacher(${t.id})" data-id="${t.teacherId}">
                            <i class="fas fa-edit"></i> Edit
                        </button>
                        <button class="action-btn action-btn-delete" data-id="${t.id}">
                            <i class="fas fa-trash"></i> Delete
                        </button>
                    </div>
                </div>
            </div>
        </div>
    `;
        }

    });

    // Function to update subject filter dropdown
    function updateSubjectFilter(items) {
        const subjectFilter = $("#subjectFilter");

        // Clear existing options except the first one
        subjectFilter.find("option:not(:first)").remove();

        // Create a set of unique subjects from all loaded items
        const subjectsSet = new Set();

        // Collect subjects from current page items
        items.forEach(item => {
            if (item.subjectspecialization && item.subjectspecialization.trim() !== '') {
                subjectsSet.add(item.subjectspecialization);
            }
        });

        // Add any previously collected subjects
        allSubjects.forEach(subject => {
            subjectsSet.add(subject);
        });

        // Convert set to array and sort alphabetically
        const sortedSubjects = Array.from(subjectsSet).sort();

        // Add sorted subjects to dropdown
        sortedSubjects.forEach(subject => {
            subjectFilter.append(`<option value="${subject}">${subject}</option>`);
        });
    }
});

const PagedDataLoader = (function () {
    let state = {
        url: "",
        pageSize: 10,
        container: "",
        pagination: "",
        searchInput: "",
        sortSelect: "",
        subjectFilter: "",
        renderItem: null,
        onError: null,
        onDataLoaded: null // New callback
    };

    function load(page = 1) {
        const requestData = {
            page: page,
            pageSize: state.pageSize
        };

        if (state.searchInput) {
            const searchVal = $(state.searchInput).val();
            if (searchVal) requestData.search = searchVal;
        }

        if (state.sortSelect) {
            const sortVal = $(state.sortSelect).val();
            if (sortVal) requestData.sort = sortVal;
        }

        if (state.subjectFilter) {
            const subjectVal = $(state.subjectFilter).val();
            if (subjectVal) requestData.subject = subjectVal;
        }

        console.log("Loading data with filters:", requestData);

        $.ajax({
            url: state.url,
            method: "GET",
            data: requestData,
            dataType: "json",
            success: function(res) {
                console.log("Response received:", res);

                let data = res;
                if (res.data) {
                    data = res.data;
                }

                if (!res.isSuccess && res.isSuccess !== undefined) {
                    console.warn("API returned unsuccessful:", res.message || "Unknown error");
                    renderItems([]);
                    renderPagination({ totalItems: 0, pageNumber: 1, pageSize: state.pageSize });

                    // Call data loaded callback even if empty
                    if (state.onDataLoaded) {
                        state.onDataLoaded([]);
                    }
                    return;
                }

                const items = data.items || data.teachers || data || [];
                const totalItems = data.totalItems || data.totalCount || 0;
                const currentPage = data.pageNumber || data.currentPage || page;
                const pageSize = data.pageSize || state.pageSize;

                console.log(`Rendering ${items.length} items`);

                renderItems(items);
                renderPagination({
                    totalItems: totalItems,
                    pageNumber: currentPage,
                    pageSize: pageSize
                });

                // Call data loaded callback with items
                if (state.onDataLoaded) {
                    state.onDataLoaded(items);
                }
            },
            error: function(xhr, status, error) {
                console.error("AJAX Error:", error);
                console.error("Status:", status);
                console.error("Response:", xhr.responseText);

                if (state.onError) {
                    state.onError(xhr, status, error);
                }

                const container = $(state.container);
                container.html(`
                    <div class="col-12 text-center text-danger">
                        <p>Error loading data. Please try again.</p>
                        <button class="btn btn-primary" onclick="PagedDataLoader.load()">Retry</button>
                    </div>
                `);

                // Call data loaded callback with empty array on error
                if (state.onDataLoaded) {
                    state.onDataLoaded([]);
                }
            }
        });
    }

    function renderItems(items) {
        const container = $(state.container);

        if (container.length === 0) {
            console.error("Container not found:", state.container);
            return;
        }

        container.empty();

        if (!items || items.length === 0) {
            container.html(`
                <div class="col-12">
                    <div class="text-center py-5">
                        <i class="fas fa-users-slash fa-3x text-muted mb-3"></i>
                        <h5>No teachers found</h5>
                        <p class="text-muted">Try adjusting your search or filter criteria</p>
                    </div>
                </div>
            `);
            return;
        }

        items.forEach((item, index) => {
            try {
                const html = state.renderItem(item);
                container.append(html);
            } catch (e) {
                console.error(`Error rendering item ${index}:`, e);
            }
        });
    }

    function renderPagination(paged) {
        const pagination = $(state.pagination);

        if (pagination.length === 0) {
            console.warn("Pagination container not found:", state.pagination);
            return;
        }

        pagination.empty();

        const totalPages = Math.ceil(paged.totalItems / paged.pageSize);
        const current = paged.pageNumber;

        if (totalPages <= 1) {
            return;
        }

        const prevDisabled = current === 1 ? "disabled" : "";
        pagination.append(`
            <li class="page-item ${prevDisabled}">
                <a class="page-link" href="#" data-page="${current - 1}" aria-label="Previous">
                    <i class="fas fa-chevron-left"></i>
                </a>
            </li>
        `);

        const maxVisiblePages = 5;
        let startPage = Math.max(1, current - Math.floor(maxVisiblePages / 2));
        let endPage = Math.min(totalPages, startPage + maxVisiblePages - 1);

        if (endPage - startPage + 1 < maxVisiblePages) {
            startPage = Math.max(1, endPage - maxVisiblePages + 1);
        }

        if (startPage > 1) {
            pagination.append(`
                <li class="page-item">
                    <a class="page-link" href="#" data-page="1">1</a>
                </li>
                ${startPage > 2 ? '<li class="page-item disabled"><span class="page-link">...</span></li>' : ''}
            `);
        }

        for (let i = startPage; i <= endPage; i++) {
            const activeClass = i === current ? "active" : "";
            pagination.append(`
                <li class="page-item ${activeClass}">
                    <a class="page-link" href="#" data-page="${i}">${i}</a>
                </li>
            `);
        }

        if (endPage < totalPages) {
            pagination.append(`
                ${endPage < totalPages - 1 ? '<li class="page-item disabled"><span class="page-link">...</span></li>' : ''}
                <li class="page-item">
                    <a class="page-link" href="#" data-page="${totalPages}">${totalPages}</a>
                </li>
            `);
        }

        const nextDisabled = current === totalPages ? "disabled" : "";
        pagination.append(`
            <li class="page-item ${nextDisabled}">
                <a class="page-link" href="#" data-page="${current + 1}" aria-label="Next">
                    <i class="fas fa-chevron-right"></i>
                </a>
            </li>
        `);
    }

    function debounce(fn, delay) {
        let timer;
        return function () {
            const context = this;
            const args = arguments;
            clearTimeout(timer);
            timer = setTimeout(() => fn.apply(context, args), delay);
        };
    }

    function init(config) {
        state = { ...state, ...config };

        console.log("PagedDataLoader initialized with:", state);

        // Initialize subject filter with "All Subjects" option
        if (state.subjectFilter) {
            const subjectFilter = $(state.subjectFilter);
            if (subjectFilter.find("option").length === 0) {
                subjectFilter.append('<option value="">All Subjects</option>');
            }
        }

        $(state.container).empty();

        $(document).on("click", `${state.pagination} a[data-page]`, function (e) {
            e.preventDefault();
            const page = parseInt($(this).data("page"));
            if (!isNaN(page) && page > 0) {
                load(page);
            }
        });

        if (state.searchInput) {
            $(state.searchInput).on(
                "input",
                debounce(() => {
                    console.log("Search triggered");
                    load(1);
                }, 500)
            );
        }

        if (state.sortSelect) {
            $(state.sortSelect).on("change", function() {
                console.log("Sort changed to:", $(this).val());
                load(1);
            });
        }

        if (state.subjectFilter) {
            $(state.subjectFilter).on("change", function() {
                console.log("Subject filmainNavter changed to:", $(this).val());
                load(1);
            });
        }

        setTimeout(() => load(1), 100);
    }

    return {
        init,
        load
    };
})();


function openAssignClassModal() {

    ModalManager.openModal(null, {
        title: 'Assign Class to Teacher',
        size: 'lg',

        onShow: async function ($modal) {
            $modal.find('.modal-body').html('<p>Loading...</p>');

            const response = await apiAjax('/Teacher/AssignmentForm', 'GET');
            const teachers = response; // ✅ FIXED
           
            let teacherOptions = teachers.map(t =>
                `<option value="${t.id}">${t.name}</option>`
            ).join('');
            const csrfToken = getCsrfToken();


            const formHtml = `
                <form id="assignClassForm" method="post">
                  <input type="hidden" name="__RequestVerificationToken" value="${csrfToken}" />

 
                    <div class="mb-3">
                        <label class="form-label">Teacher</label>
                        <select name="TeacherId" class="form-select" required>
                            <option value="" hidden="hidden">-- Select Teacher --</option>
                            ${teacherOptions}
                        </select>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Grade Level</label>
                        <select name="GradeLevel" id="" class="form-select">
                            <option value="" hidden="hidden">-- Select Grade --</option>
                        
                            <option value="1">Grade 1</option>
                            <option value="2">Grade 2</option>
                            <option value="3">Grade 3</option>
                            <option value="4">Grade 4</option>
                            <option value="5">Grade 5</option>
                            <option value="6">Grade 6</option>
                        </select>
                        </div>

                    <div class="mb-3">
                        <label class="form-label">Section</label>
                         <select name="SectionId" id="" class="form-select">
                            <option value="" hidden="hidden">-- Select Sectoin --</option>
                            <option value="A">Morning (A)</option>
                            <option value="B">Evening (B)</option>
                      
                        </select>
                    </div>
                </form>
            `;

            $modal.find('.modal-body').html(formHtml);
        },

        onSubmit: function ($modal) {
           
            ModalManager.submitForm('/Class/Create', $modal, {
                onSuccess: function () {
                    ModalManager.showToast(
                        'Success',
                        'Class assigned successfully',
                        'success'
                    );
                }
            });
        }
    });
}





function Toastify(config) {
    return {
        showToast: function(type = 'default') {
            const container = document.getElementById('toastContainer');

            // Create toast
            const toast = document.createElement('div');
            toast.className = `toastify-toast toast-${type}`;

            // Toast content
            toast.innerHTML = `
                        <div class="toast-icon">
                            ${type === 'success' ? '<i class="fas fa-check"></i>' :
                type === 'error' ? '<i class="fas fa-exclamation"></i>' :
                    type === 'info' ? '<i class="fas fa-info"></i>' :
                        '<i class="fas fa-star"></i>'}
                        </div>
                        <div class="toast-content">
                            <div class="toast-title">
                                ${type === 'success' ? 'Success!' :
                type === 'error' ? 'Oops!' :
                    type === 'info' ? 'Info' : 'Notification'}
                            </div>
                            <div class="toast-message">${config.text || 'This is a toast'}</div>
                        </div>
                        <button class="toast-close" onclick="this.parentElement.remove()">
                            <i class="fas fa-times"></i>
                        </button>
                        <div class="toast-progress" style="animation-duration: ${config.duration || 3000}"></div>
                    `;

            // Add to container
            container.appendChild(toast);

            // Remove after duration
            setTimeout(() => {
                if (toast.parentElement) {
                    toast.classList.add('hiding');
                    setTimeout(() => {
                        if (toast.parentElement) {
                            toast.remove();
                        }
                    }, 500);
                }
            }, config.duration || 3000);
        }
    };
}

function showToast(type=[]) {
    // Random toast type for demo
    //const types = ['default', 'success', 'error', 'info'];
    const types = type;
    const randomType = types[Math.floor(Math.random() * types.length)];

    const messages = [
        "Action completed successfully!",
        "File uploaded successfully!",
        "Oops! Something went wrong.",
        "New message received!",
        "System update available",
        "Welcome back! Great to see you again.",
        "Your settings have been saved!"
    ];
    const randomMessage = messages[Math.floor(Math.random() * messages.length)];

    Toastify({
        text: randomMessage,
        duration: 3000
    }).showToast(randomType);
}



$(document).on("click", ".action-btn-delete", function () {
    const id = $(this).data("id");

    confirmAndDelete({
        url: "/Teacher/Delete",
        id: id,
        rowSelector: $(this).closest(".teachers-card")
    });
});

function countNewThisMonth(teachers) {
    const now = new Date();
    const currentMonth = now.getMonth();
    const currentYear = now.getFullYear();

    return teachers.filter(t => {
        if (!t.hireDate) return false;

        const hireDate = new Date(t.hireDate);
        return (
            hireDate.getMonth() === currentMonth &&
            hireDate.getFullYear() === currentYear
        );
    }).length;
}


