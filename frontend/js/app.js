
(function($) {
    'use strict';
    
    const AppState = {
        tempEntries: [],
        editIndex: -1,
        isLoading: false,
        data: {
            warehouses: [],
            subItems: [],
            currencies: [],
            employees: [],
            stocks: []
        }
    };
    
    const Elements = {
        form: null,
        date: null,
        voucherNo: null,
        warehouseName: null,
        itemName: null,
        itemCode: null,
        unit: null,
        batchNo: null,
        stock: null,
        currency: null,
        quantity: null,
        rate: null,
        amountIn: null,
        exchangeRate: null,
        totalAmount: null,
        drAcHead: null,
        employeeName: null,
        comments: null,
        btnAdd: null,
        btnSave: null,
        entriesTableBody: null,
        grandTotal: null,
        toastContainer: null
    };
    
    function init() {
        cacheElements();
        bindEvents();
        setDefaultDate();
        loadAllData();
    }
    
    function cacheElements() {
        Elements.form = $('#stockDamageForm');
        Elements.date = $('#date');
        Elements.voucherNo = $('#voucherNo');
        Elements.warehouseName = $('#warehouseName');
        Elements.itemName = $('#itemName');
        Elements.itemCode = $('#itemCode');
        Elements.unit = $('#unit');
        Elements.batchNo = $('#batchNo');
        Elements.stock = $('#stock');
        Elements.currency = $('#currency');
        Elements.quantity = $('#quantity');
        Elements.rate = $('#rate');
        Elements.amountIn = $('#amountIn');
        Elements.exchangeRate = $('#exchangeRate');
        Elements.totalAmount = $('#totalAmount');
        Elements.drAcHead = $('#drAcHead');
        Elements.employeeName = $('#employeeName');
        Elements.comments = $('#comments');
        Elements.btnAdd = $('#btnAdd');
        Elements.btnSave = $('#btnSave');
        Elements.entriesTableBody = $('#entriesTableBody');
        Elements.grandTotal = $('#grandTotal');
        Elements.toastContainer = $('#toastContainer');
    }
    
    function bindEvents() {
        Elements.itemName.on('change', handleItemNameChange);
        Elements.currency.on('change', handleCurrencyChange);
        
        Elements.quantity.on('input', calculateAmounts);
        Elements.rate.on('input', calculateAmounts);
        
        Elements.btnAdd.on('click', handleAddEntry);
        Elements.btnSave.on('click', handleSaveEntries);
        
        Elements.form.find('input[required], select[required]').on('blur', function() {
            validateField($(this));
        });
    }
    
    function setDefaultDate() {
        const today = new Date().toISOString().split('T')[0];
        Elements.date.val(today);
    }
    
    function loadAllData() {
        AppState.isLoading = true;
        showLoadingState(true);
        
        $.when(
            loadWarehouses(),
            loadSubItems(),
            loadCurrencies(),
            loadEmployees(),
            loadStocks(),
            generateVoucherNo()
        ).done(function() {
            console.log('All data loaded successfully');
        }).fail(function(error) {
            console.error('Error loading data:', error);
            showToast(CONFIG.MESSAGES.LOAD_ERROR, 'danger');
        }).always(function() {
            AppState.isLoading = false;
            showLoadingState(false);
        });
    }
    
    function loadWarehouses() {
        return $.ajax({
            url: CONFIG.API_BASE_URL + CONFIG.ENDPOINTS.GODOWN,
            method: 'GET',
            dataType: 'json'
        }).done(function(data) {
            AppState.data.warehouses = data;
            populateDropdown(Elements.warehouseName, data, 'autoSlNo', 'godownName');
        });
    }
    
    function loadSubItems() {
        return $.ajax({
            url: CONFIG.API_BASE_URL + CONFIG.ENDPOINTS.SUBITEMCODE,
            method: 'GET',
            dataType: 'json'
        }).done(function(data) {
            AppState.data.subItems = data;
            populateDropdown(Elements.itemName, data, 'autoSlNo', 'subItemName', function(item) {
                return {
                    'data-code': item.subItemCode,
                    'data-unit': item.unit
                };
            });
        });
    }
    
    function loadCurrencies() {
        return $.ajax({
            url: CONFIG.API_BASE_URL + CONFIG.ENDPOINTS.CURRENCY,
            method: 'GET',
            dataType: 'json'
        }).done(function(data) {
            AppState.data.currencies = data;
            populateDropdown(Elements.currency, data, 'autoSlNo', 'currencyName', function(item) {
                return {
                    'data-rate': item.conversionRate
                };
            });
        });
    }

    function loadEmployees() {
        return $.ajax({
            url: CONFIG.API_BASE_URL + CONFIG.ENDPOINTS.EMPLOYEE,
            method: 'GET',
            dataType: 'json'
        }).done(function(data) {
            AppState.data.employees = data;
            populateDropdown(Elements.employeeName, data, 'autoSlNo', 'employeeName');
        });
    }
    
    function loadStocks() {
        return $.ajax({
            url: CONFIG.API_BASE_URL + CONFIG.ENDPOINTS.STOCK,
            method: 'GET',
            dataType: 'json'
        }).done(function(data) {
            AppState.data.stocks = data;
        });
    }
    
    function generateVoucherNo() {
        return $.ajax({
            url: CONFIG.API_BASE_URL + CONFIG.ENDPOINTS.STOCK_DAMAGE.VOUCHER,
            method: 'GET',
            dataType: 'json'
        }).done(function(data) {
            Elements.voucherNo.val(data.voucherNo);
        }).fail(function() {
            // Fallback: Generate local voucher number
            const today = new Date();
            const dateStr = today.toISOString().slice(0, 10).replace(/-/g, '');
            Elements.voucherNo.val('SD-' + dateStr + '-0001');
        });
    }
    
    function populateDropdown($select, data, valueField, textField, extraAttrsFn) {
        const firstOption = $select.find('option:first').clone();
        $select.empty().append(firstOption);

        data.forEach(function(item) {
            const $option = $('<option></option>')
                .val(item[valueField])
                .text(item[textField]);

            if (typeof extraAttrsFn === 'function') {
                const attrs = extraAttrsFn(item);
                Object.keys(attrs).forEach(function(key) {
                    $option.attr(key, attrs[key]);
                });
            }

            $select.append($option);
        });
    }

    /**
     * Handle Item Name change - Auto-populate Item Code, Unit, and Stock
     */
    function handleItemNameChange() {
        const $selected = Elements.itemName.find('option:selected');
        const itemCode = $selected.data('code') || '';
        const unit = $selected.data('unit') || '';

        Elements.itemCode.val(itemCode);
        Elements.unit.val(unit);

        // Get stock for selected item
        if (itemCode) {
            const stockItem = AppState.data.stocks.find(function(s) {
                return s.subItemCode === itemCode;
            });
            Elements.stock.val(stockItem ? formatNumber(stockItem.stockQuantity) : '0.00');
        } else {
            Elements.stock.val('');
        }

        clearValidation(Elements.itemName);
    }

    /**
     * Handle Currency change - Auto-populate Exchange Rate
     */
    function handleCurrencyChange() {
        const $selected = Elements.currency.find('option:selected');
        const conversionRate = parseFloat($selected.data('rate')) || 0;

        Elements.exchangeRate.val(formatNumber(conversionRate));
        calculateAmounts();
        clearValidation(Elements.currency);
    }

    /**
     * Calculate Amount In and Total Amount
     */
    function calculateAmounts() {
        const quantity = parseFloat(Elements.quantity.val()) || 0;
        const rate = parseFloat(Elements.rate.val()) || 0;
        const exchangeRate = parseFloat(Elements.exchangeRate.val()) || 1;

        const amountIn = quantity * rate;
        const totalAmount = amountIn * exchangeRate;

        Elements.amountIn.val(formatNumber(amountIn));
        Elements.totalAmount.val(formatNumber(totalAmount));
    }

    /**
     * Validate a single field
     */
    function validateField($field) {
        const value = $field.val();
        const isRequired = $field.prop('required');

        if (isRequired && (!value || value === '')) {
            $field.addClass('is-invalid').removeClass('is-valid');
            return false;
        }

        $field.addClass('is-valid').removeClass('is-invalid');
        return true;
    }

    /**
     * Clear validation state
     */
    function clearValidation($field) {
        $field.removeClass('is-invalid is-valid');
    }

    /**
     * Validate entire form
     */
    function validateForm() {
        const validations = [
            { element: Elements.date, message: CONFIG.MESSAGES.REQUIRED_DATE },
            { element: Elements.warehouseName, message: CONFIG.MESSAGES.REQUIRED_WAREHOUSE },
            { element: Elements.itemName, message: CONFIG.MESSAGES.REQUIRED_ITEM },
            { element: Elements.currency, message: CONFIG.MESSAGES.REQUIRED_CURRENCY },
            { element: Elements.quantity, message: CONFIG.MESSAGES.REQUIRED_QUANTITY },
            { element: Elements.rate, message: CONFIG.MESSAGES.REQUIRED_RATE },
            { element: Elements.employeeName, message: CONFIG.MESSAGES.REQUIRED_EMPLOYEE }
        ];

        let isValid = true;
        let firstInvalid = null;

        validations.forEach(function(v) {
            const value = v.element.val();
            if (!value || value === '') {
                v.element.addClass('is-invalid');
                isValid = false;
                if (!firstInvalid) {
                    firstInvalid = v.element;
                    showToast(v.message, 'warning');
                }
            } else {
                v.element.removeClass('is-invalid');
            }
        });

        // Validate quantity > 0
        if (isValid) {
            const quantity = parseFloat(Elements.quantity.val());
            if (quantity <= 0) {
                Elements.quantity.addClass('is-invalid');
                showToast(CONFIG.MESSAGES.INVALID_QUANTITY, 'warning');
                Elements.quantity.focus();
                return false;
            }
        }

        // Validate rate > 0
        if (isValid) {
            const rate = parseFloat(Elements.rate.val());
            if (rate <= 0) {
                Elements.rate.addClass('is-invalid');
                showToast(CONFIG.MESSAGES.INVALID_RATE, 'warning');
                Elements.rate.focus();
                return false;
            }
        }

        if (firstInvalid) {
            firstInvalid.focus();
        }

        return isValid;
    }

    /**
     * Get form data as entry object
     */
    function getFormData() {
        const warehouseSelect = Elements.warehouseName.find('option:selected');
        const itemSelect = Elements.itemName.find('option:selected');
        const currencySelect = Elements.currency.find('option:selected');
        const employeeSelect = Elements.employeeName.find('option:selected');

        return {
            voucherNo: Elements.voucherNo.val(),
            date: Elements.date.val(),
            godownAutoSlNo: parseInt(warehouseSelect.val()) || 0,
            warehouseName: warehouseSelect.text(),
            subItemAutoSlNo: parseInt(itemSelect.val()) || 0,
            itemName: itemSelect.text(),
            itemCode: Elements.itemCode.val(),
            unit: Elements.unit.val(),
            stock: parseFloat(Elements.stock.val()) || 0,
            batchNo: Elements.batchNo.val() || CONFIG.SETTINGS.DEFAULT_BATCH_NO,
            currencyAutoSlNo: parseInt(currencySelect.val()) || 0,
            currencyName: currencySelect.text(),
            quantity: parseFloat(Elements.quantity.val()) || 0,
            rate: parseFloat(Elements.rate.val()) || 0,
            amountIn: parseFloat(Elements.amountIn.val()) || 0,
            exchangeRateInBDT: parseFloat(Elements.exchangeRate.val()) || 1,
            totalAmount: parseFloat(Elements.totalAmount.val()) || 0,
            drACHead: CONFIG.SETTINGS.DEFAULT_DR_AC_HEAD,
            employeeAutoSlNo: parseInt(employeeSelect.val()) || 0,
            employeeName: employeeSelect.text(),
            comments: Elements.comments.val()
        };
    }

    /**
     * Handle Add Entry button click
     */
    function handleAddEntry() {
        if (!validateForm()) {
            return;
        }

        const entry = getFormData();

        if (AppState.editIndex >= 0) {
            // Update existing entry
            AppState.tempEntries[AppState.editIndex] = entry;
            AppState.editIndex = -1;
            Elements.btnAdd.html('<i class="bi bi-plus-square me-1"></i> Add');
            Elements.form.removeClass('edit-mode');
            showToast('Entry updated successfully', 'success');
        } else {
            // Add new entry
            AppState.tempEntries.push(entry);
            showToast('Entry added to list', 'success');
        }

        renderTable();
        clearFormFields();
        updateGrandTotal();
    }

    /**
     * Render entries table
     */
    function renderTable() {
        Elements.entriesTableBody.empty();

        if (AppState.tempEntries.length === 0) {
            Elements.entriesTableBody.append(
                '<tr id="noRecordsRow">' +
                '<td colspan="13" class="text-center text-danger py-3 fst-italic">No matching records found</td>' +
                '</tr>'
            );
            return;
        }

        AppState.tempEntries.forEach(function(entry, index) {
            const row = '<tr class="highlight-new align-middle">' +
                '<td class="text-center">' + (index + 1) + '</td>' +
                '<td>' + escapeHtml(entry.warehouseName) + '</td>' +
                '<td>' + escapeHtml(entry.itemName) + '</td>' +
                '<td>' + escapeHtml(entry.itemCode) + '</td>' +
                '<td>' + escapeHtml(entry.batchNo) + '</td>' +
                '<td>' + escapeHtml(entry.currencyName) + '</td>' +
                '<td class="text-end">' + formatNumber(entry.quantity) + '</td>' +
                '<td class="text-end">' + formatNumber(entry.rate) + '</td>' +
                '<td class="text-end">' + formatNumber(entry.amountIn) + '</td>' +
                '<td class="text-end">' + formatNumber(entry.exchangeRateInBDT) + '</td>' +
                '<td class="text-end fw-semibold">' + formatNumber(entry.totalAmount) + '</td>' +
                '<td class="text-center d-print-none">' +
                '<button class="btn btn-primary btn-sm px-2 py-1" onclick="StockDamageApp.editEntry(' + index + ')" title="Edit">' +
                '<i class="bi bi-pencil"></i>' +
                '</button>' +
                '</td>' +
                '<td class="text-center d-print-none">' +
                '<button class="btn btn-danger btn-sm px-2 py-1" onclick="StockDamageApp.deleteEntry(' + index + ')" title="Delete">' +
                '<i class="bi bi-trash"></i>' +
                '</button>' +
                '</td>' +
                '</tr>';

            Elements.entriesTableBody.append(row);
        });
    }

    /**
     * Edit entry - populate form with entry data
     */
    function editEntry(index) {
        const entry = AppState.tempEntries[index];
        AppState.editIndex = index;

        // Populate form fields
        Elements.date.val(entry.date);
        Elements.voucherNo.val(entry.voucherNo);
        Elements.warehouseName.val(entry.godownAutoSlNo);
        Elements.itemName.val(entry.subItemAutoSlNo);
        Elements.itemCode.val(entry.itemCode);
        Elements.unit.val(entry.unit);
        Elements.stock.val(formatNumber(entry.stock));
        Elements.batchNo.val(entry.batchNo);
        Elements.currency.val(entry.currencyAutoSlNo);
        Elements.quantity.val(entry.quantity);
        Elements.rate.val(entry.rate);
        Elements.amountIn.val(formatNumber(entry.amountIn));
        Elements.exchangeRate.val(formatNumber(entry.exchangeRateInBDT));
        Elements.totalAmount.val(formatNumber(entry.totalAmount));
        Elements.employeeName.val(entry.employeeAutoSlNo);
        Elements.comments.val(entry.comments);

        // Update button and form state
        Elements.btnAdd.html('<i class="bi bi-pencil-square me-1"></i> Update');
        Elements.form.addClass('edit-mode');

        // Scroll to form
        $('html, body').animate({ scrollTop: 0 }, 'fast');

        showToast('Editing entry #' + (index + 1), 'info');
    }

    /**
     * Delete entry
     */
    function deleteEntry(index) {
        if (confirm(CONFIG.MESSAGES.CONFIRM_DELETE)) {
            AppState.tempEntries.splice(index, 1);
            renderTable();
            updateGrandTotal();

            // Reset edit mode if deleting the entry being edited
            if (AppState.editIndex === index) {
                AppState.editIndex = -1;
                Elements.btnAdd.html('<i class="bi bi-plus-square me-1"></i> Add');
                Elements.form.removeClass('edit-mode');
                clearFormFields();
            } else if (AppState.editIndex > index) {
                AppState.editIndex--;
            }

            showToast('Entry deleted', 'success');
        }
    }

    /**
     * Update grand total
     */
    function updateGrandTotal() {
        const total = AppState.tempEntries.reduce(function(sum, entry) {
            return sum + entry.totalAmount;
        }, 0);
        Elements.grandTotal.val(formatNumber(total));
    }

    /**
     * Clear form fields (except date and voucher)
     */
    function clearFormFields() {
        Elements.warehouseName.val('');
        Elements.itemName.val('');
        Elements.itemCode.val('');
        Elements.unit.val('');
        Elements.stock.val('');
        Elements.batchNo.val(CONFIG.SETTINGS.DEFAULT_BATCH_NO);
        Elements.currency.val('');
        Elements.quantity.val('');
        Elements.rate.val('');
        Elements.amountIn.val('');
        Elements.exchangeRate.val('0.00');
        Elements.totalAmount.val('0.00');
        Elements.employeeName.val('');
        Elements.comments.val('');

        // Clear validation states
        Elements.form.find('.is-invalid, .is-valid').removeClass('is-invalid is-valid');
    }

    /**
     * Handle Save button click
     */
    function handleSaveEntries() {
        if (AppState.tempEntries.length === 0) {
            showToast(CONFIG.MESSAGES.NO_ENTRIES, 'warning');
            return;
        }

        const request = {
            entries: AppState.tempEntries
        };

        // Disable save button
        Elements.btnSave.prop('disabled', true)
            .html('<span class="spinner-border spinner-border-sm me-1"></span> Saving...');

        $.ajax({
            url: CONFIG.API_BASE_URL + CONFIG.ENDPOINTS.STOCK_DAMAGE.SAVE,
            method: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(request),
            dataType: 'json'
        }).done(function(response) {
            if (response.success) {
                showToast(response.message || CONFIG.MESSAGES.SAVE_SUCCESS, 'success');

                // Clear all entries and reset
                AppState.tempEntries = [];
                AppState.editIndex = -1;
                renderTable();
                clearFormFields();
                updateGrandTotal();

                // Generate new voucher number
                generateVoucherNo();

                Elements.btnAdd.html('<i class="bi bi-plus-square me-1"></i> Add');
                Elements.form.removeClass('edit-mode');
            } else {
                showToast(response.message || CONFIG.MESSAGES.SAVE_ERROR, 'danger');
            }
        }).fail(function(xhr) {
            let errorMsg = CONFIG.MESSAGES.SAVE_ERROR;
            if (xhr.responseJSON && xhr.responseJSON.message) {
                errorMsg = xhr.responseJSON.message;
            }
            showToast(errorMsg, 'danger');
        }).always(function() {
            Elements.btnSave.prop('disabled', false)
                .html('<i class="bi bi-floppy me-1"></i> Save');
        });
    }

    /**
     * Show/hide loading state
     */
    function showLoadingState(isLoading) {
        if (isLoading) {
            Elements.form.find('select').prop('disabled', true);
            Elements.btnAdd.prop('disabled', true);
            Elements.btnSave.prop('disabled', true);
        } else {
            Elements.form.find('select:not(#drAcHead)').prop('disabled', false);
            Elements.btnAdd.prop('disabled', false);
            Elements.btnSave.prop('disabled', false);
        }
    }

    /**
     * Show toast notification
     */
    function showToast(message, type) {
        type = type || 'info';

        const iconMap = {
            success: 'bi-check-circle-fill',
            danger: 'bi-exclamation-triangle-fill',
            warning: 'bi-exclamation-circle-fill',
            info: 'bi-info-circle-fill'
        };

        const bgMap = {
            success: 'bg-success',
            danger: 'bg-danger',
            warning: 'bg-warning',
            info: 'bg-primary'
        };

        const toastId = 'toast-' + Date.now();
        const toastHtml =
            '<div id="' + toastId + '" class="toast align-items-center text-white ' + bgMap[type] + ' border-0" role="alert" aria-live="assertive" aria-atomic="true">' +
            '<div class="d-flex">' +
            '<div class="toast-body">' +
            '<i class="bi ' + iconMap[type] + ' me-2"></i>' +
            escapeHtml(message) +
            '</div>' +
            '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>' +
            '</div>' +
            '</div>';

        Elements.toastContainer.append(toastHtml);

        const toastElement = document.getElementById(toastId);
        const toast = new bootstrap.Toast(toastElement, {
            autohide: true,
            delay: CONFIG.SETTINGS.TOAST_DURATION
        });

        toast.show();

        // Remove toast element after it's hidden
        $(toastElement).on('hidden.bs.toast', function() {
            $(this).remove();
        });
    }

    /**
     * Format number to specified decimal places
     */
    function formatNumber(value) {
        return parseFloat(value || 0).toFixed(CONFIG.SETTINGS.DECIMAL_PLACES);
    }

    /**
     * Escape HTML to prevent XSS
     */
    function escapeHtml(text) {
        if (!text) return '';
        const div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    // Initialize on document ready
    $(document).ready(init);

    // Expose public methods for table button handlers
    window.StockDamageApp = {
        editEntry: editEntry,
        deleteEntry: deleteEntry
    };

})(jQuery);
