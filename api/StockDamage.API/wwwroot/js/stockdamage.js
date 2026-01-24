// Stock Damage Page JavaScript
// Uses jQuery for AJAX calls and DOM manipulation

const API_BASE_URL = '/api';
let tempEntries = [];
let editIndex = -1;

// Data stores
let warehouses = [];
let subItems = [];
let currencies = [];
let employees = [];
let stocks = [];

$(document).ready(function() {
    // Set today's date as default
    setTodayDate();

    // Load all dropdown data
    loadAllDropdownData();

    // Generate voucher number
    generateVoucherNo();

    // Event handlers
    $('#itemName').on('change', onItemNameChange);
    $('#currency').on('change', onCurrencyChange);
    $('#quantity, #rate').on('input', calculateAmounts);
    $('#btnAdd').on('click', addEntry);
    $('#btnSave').on('click', saveEntries);
});

// Set today's date
function setTodayDate() {
    const today = new Date().toISOString().split('T')[0];
    $('#date').val(today);
}

// Load all dropdown data in parallel
function loadAllDropdownData() {
    $.when(
        loadWarehouses(),
        loadSubItems(),
        loadCurrencies(),
        loadEmployees(),
        loadStocks()
    ).done(function() {
        console.log('All dropdown data loaded successfully');
    }).fail(function(error) {
        console.error('Error loading dropdown data:', error);
        showAlert('Error loading data. Please refresh the page.', 'danger');
    });
}

// Load Warehouses (Godowns)
function loadWarehouses() {
    return $.ajax({
        url: `${API_BASE_URL}/godown`,
        method: 'GET',
        success: function(data) {
            warehouses = data;
            const select = $('#warehouseName');
            select.find('option:not(:first)').remove();
            data.forEach(function(item) {
                select.append(`<option value="${item.autoSlNo}" data-name="${item.godownName}">${item.godownName}</option>`);
            });
        }
    });
}

// Load Sub Items
function loadSubItems() {
    return $.ajax({
        url: `${API_BASE_URL}/subitemcode`,
        method: 'GET',
        success: function(data) {
            subItems = data;
            const select = $('#itemName');
            select.find('option:not(:first)').remove();
            data.forEach(function(item) {
                select.append(`<option value="${item.autoSlNo}" data-code="${item.subItemCode}" data-unit="${item.unit}">${item.subItemName}</option>`);
            });
        }
    });
}

// Load Currencies
function loadCurrencies() {
    return $.ajax({
        url: `${API_BASE_URL}/currency`,
        method: 'GET',
        success: function(data) {
            currencies = data;
            const select = $('#currency');
            select.find('option:not(:first)').remove();
            data.forEach(function(item) {
                select.append(`<option value="${item.autoSlNo}" data-rate="${item.conversionRate}">${item.currencyName}</option>`);
            });
        }
    });
}

// Load Employees
function loadEmployees() {
    return $.ajax({
        url: `${API_BASE_URL}/employee`,
        method: 'GET',
        success: function(data) {
            employees = data;
            const select = $('#employeeName');
            select.find('option:not(:first)').remove();
            data.forEach(function(item) {
                select.append(`<option value="${item.autoSlNo}" data-name="${item.employeeName}">${item.employeeName}</option>`);
            });
        }
    });
}

// Load Stocks
function loadStocks() {
    return $.ajax({
        url: `${API_BASE_URL}/stock`,
        method: 'GET',
        success: function(data) {
            stocks = data;
        }
    });
}

// Generate Voucher Number
function generateVoucherNo() {
    $.ajax({
        url: `${API_BASE_URL}/stockdamage/voucher`,
        method: 'GET',
        success: function(data) {
            $('#voucherNo').val(data.voucherNo);
        },
        error: function(error) {
            console.error('Error generating voucher number:', error);
            // Generate a local voucher number as fallback
            const today = new Date();
            const dateStr = today.toISOString().slice(0, 10).replace(/-/g, '');
            $('#voucherNo').val(`SD-${dateStr}-0001`);
        }
    });
}

// On Item Name Change - Auto populate Item Code, Unit, and Stock
function onItemNameChange() {
    const selectedOption = $('#itemName option:selected');
    const itemCode = selectedOption.data('code') || '';
    const unit = selectedOption.data('unit') || '';

    $('#itemCode').val(itemCode);
    $('#unit').val(unit);

    // Get stock for selected item
    if (itemCode) {
        const stockItem = stocks.find(s => s.subItemCode === itemCode);
        $('#stock').val(stockItem ? stockItem.stockQuantity.toFixed(2) : '0.00');
    } else {
        $('#stock').val('');
    }
}

// On Currency Change - Auto populate Exchange Rate
function onCurrencyChange() {
    const selectedOption = $('#currency option:selected');
    const conversionRate = selectedOption.data('rate') || 0;

    $('#exchangeRate').val(conversionRate.toFixed(2));
    calculateAmounts();
}

// Calculate Amounts
function calculateAmounts() {
    const quantity = parseFloat($('#quantity').val()) || 0;
    const rate = parseFloat($('#rate').val()) || 0;
    const exchangeRate = parseFloat($('#exchangeRate').val()) || 1;

    const amountIn = quantity * rate;
    const totalAmount = amountIn * exchangeRate;

    $('#amountIn').val(amountIn.toFixed(2));
    $('#totalAmount').val(totalAmount.toFixed(2));
}

// Validate Form
function validateForm() {
    const requiredFields = [
        { id: 'date', name: 'Date' },
        { id: 'warehouseName', name: 'Warehouse Name' },
        { id: 'itemName', name: 'Item Name' },
        { id: 'currency', name: 'Currency' },
        { id: 'quantity', name: 'Quantity' },
        { id: 'rate', name: 'Rate' },
        { id: 'employeeName', name: 'Employee Name' }
    ];

    for (const field of requiredFields) {
        const value = $(`#${field.id}`).val();
        if (!value || value === '') {
            showAlert(`Please select/enter ${field.name}`, 'warning');
            $(`#${field.id}`).focus();
            return false;
        }
    }

    const quantity = parseFloat($('#quantity').val());
    if (quantity <= 0) {
        showAlert('Quantity must be greater than 0', 'warning');
        $('#quantity').focus();
        return false;
    }

    return true;
}

// Get Form Data as Entry Object
function getFormData() {
    const warehouseSelect = $('#warehouseName option:selected');
    const itemSelect = $('#itemName option:selected');
    const currencySelect = $('#currency option:selected');
    const employeeSelect = $('#employeeName option:selected');

    return {
        voucherNo: $('#voucherNo').val(),
        date: $('#date').val(),
        godownAutoSlNo: parseInt(warehouseSelect.val()),
        warehouseName: warehouseSelect.text(),
        subItemAutoSlNo: parseInt(itemSelect.val()),
        itemName: itemSelect.text(),
        itemCode: $('#itemCode').val(),
        unit: $('#unit').val(),
        stock: parseFloat($('#stock').val()) || 0,
        batchNo: $('#batchNo').val(),
        currencyAutoSlNo: parseInt(currencySelect.val()),
        currencyName: currencySelect.text(),
        quantity: parseFloat($('#quantity').val()) || 0,
        rate: parseFloat($('#rate').val()) || 0,
        amountIn: parseFloat($('#amountIn').val()) || 0,
        exchangeRateInBDT: parseFloat($('#exchangeRate').val()) || 1,
        totalAmount: parseFloat($('#totalAmount').val()) || 0,
        drACHead: 'Stock Damage',
        employeeAutoSlNo: parseInt(employeeSelect.val()),
        employeeName: employeeSelect.text(),
        comments: $('#comments').val()
    };
}

// Add Entry to Temporary Table
function addEntry() {
    if (!validateForm()) return;

    const entry = getFormData();

    if (editIndex >= 0) {
        // Update existing entry
        tempEntries[editIndex] = entry;
        editIndex = -1;
        $('#btnAdd').html('<i class="bi bi-plus-square me-1"></i> Add');
    } else {
        // Add new entry
        tempEntries.push(entry);
    }

    renderTable();
    clearFormFields();
    updateGrandTotal();
}

// Render Table
function renderTable() {
    const tbody = $('#entriesTableBody');
    tbody.empty();

    if (tempEntries.length === 0) {
        tbody.append('<tr id="noRecordsRow"><td colspan="13" class="text-center text-danger">No matching records found</td></tr>');
        return;
    }

    tempEntries.forEach(function(entry, index) {
        const row = `
            <tr>
                <td>${index + 1}</td>
                <td>${entry.warehouseName}</td>
                <td>${entry.itemName}</td>
                <td>${entry.itemCode}</td>
                <td>${entry.batchNo}</td>
                <td>${entry.currencyName}</td>
                <td>${entry.quantity.toFixed(2)}</td>
                <td>${entry.rate.toFixed(2)}</td>
                <td>${entry.amountIn.toFixed(2)}</td>
                <td>${entry.exchangeRateInBDT.toFixed(2)}</td>
                <td>${entry.totalAmount.toFixed(2)}</td>
                <td><button class="btn btn-primary action-btn" onclick="editEntry(${index})"><i class="bi bi-pencil"></i></button></td>
                <td><button class="btn btn-danger action-btn" onclick="deleteEntry(${index})"><i class="bi bi-trash"></i></button></td>
            </tr>
        `;
        tbody.append(row);
    });
}

// Edit Entry
function editEntry(index) {
    const entry = tempEntries[index];
    editIndex = index;

    // Populate form with entry data
    $('#date').val(entry.date);
    $('#voucherNo').val(entry.voucherNo);
    $('#warehouseName').val(entry.godownAutoSlNo);
    $('#itemName').val(entry.subItemAutoSlNo);
    $('#itemCode').val(entry.itemCode);
    $('#unit').val(entry.unit);
    $('#stock').val(entry.stock.toFixed(2));
    $('#batchNo').val(entry.batchNo);
    $('#currency').val(entry.currencyAutoSlNo);
    $('#quantity').val(entry.quantity);
    $('#rate').val(entry.rate);
    $('#amountIn').val(entry.amountIn.toFixed(2));
    $('#exchangeRate').val(entry.exchangeRateInBDT.toFixed(2));
    $('#totalAmount').val(entry.totalAmount.toFixed(2));
    $('#employeeName').val(entry.employeeAutoSlNo);
    $('#comments').val(entry.comments);

    $('#btnAdd').html('<i class="bi bi-pencil-square me-1"></i> Update');

    // Scroll to form
    $('html, body').animate({ scrollTop: 0 }, 'fast');
}

// Delete Entry
function deleteEntry(index) {
    if (confirm('Are you sure you want to delete this entry?')) {
        tempEntries.splice(index, 1);
        renderTable();
        updateGrandTotal();

        if (editIndex === index) {
            editIndex = -1;
            $('#btnAdd').html('<i class="bi bi-plus-square me-1"></i> Add');
            clearFormFields();
        } else if (editIndex > index) {
            editIndex--;
        }
    }
}

// Update Grand Total
function updateGrandTotal() {
    const total = tempEntries.reduce((sum, entry) => sum + entry.totalAmount, 0);
    $('#grandTotal').val(total.toFixed(2));
}

// Clear Form Fields (except date and voucher)
function clearFormFields() {
    $('#warehouseName').val('');
    $('#itemName').val('');
    $('#itemCode').val('');
    $('#unit').val('');
    $('#stock').val('');
    $('#batchNo').val('NA');
    $('#currency').val('');
    $('#quantity').val('');
    $('#rate').val('');
    $('#amountIn').val('');
    $('#exchangeRate').val('0.00');
    $('#totalAmount').val('0.00');
    $('#employeeName').val('');
    $('#comments').val('');
}

// Save All Entries
function saveEntries() {
    if (tempEntries.length === 0) {
        showAlert('Please add at least one entry before saving.', 'warning');
        return;
    }

    const request = {
        entries: tempEntries
    };

    // Disable save button during save
    $('#btnSave').prop('disabled', true).html('<i class="bi bi-hourglass-split me-1"></i> Saving...');

    $.ajax({
        url: `${API_BASE_URL}/stockdamage/save`,
        method: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(request),
        success: function(response) {
            if (response.success) {
                showAlert(response.message, 'success');
                // Clear all entries and reset form
                tempEntries = [];
                renderTable();
                clearFormFields();
                updateGrandTotal();
                // Generate new voucher number
                generateVoucherNo();
            } else {
                showAlert(response.message, 'danger');
            }
        },
        error: function(xhr, status, error) {
            console.error('Error saving entries:', error);
            let errorMsg = 'Error saving entries. Please try again.';
            if (xhr.responseJSON && xhr.responseJSON.message) {
                errorMsg = xhr.responseJSON.message;
            }
            showAlert(errorMsg, 'danger');
        },
        complete: function() {
            $('#btnSave').prop('disabled', false).html('<i class="bi bi-floppy me-1"></i> Save');
        }
    });
}

// Show Alert
function showAlert(message, type) {
    // Remove any existing alerts
    $('.alert-dismissible').remove();

    const alertHtml = `
        <div class="alert alert-${type} alert-dismissible fade show" role="alert" style="position: fixed; top: 20px; right: 20px; z-index: 9999; min-width: 300px;">
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        </div>
    `;

    $('body').append(alertHtml);

    // Auto dismiss after 5 seconds
    setTimeout(function() {
        $('.alert-dismissible').fadeOut('slow', function() {
            $(this).remove();
        });
    }, 5000);
}
