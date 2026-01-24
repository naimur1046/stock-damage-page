/**
 * Configuration file for Stock Damage Application
 * Contains API endpoints and application settings
 */

const CONFIG = {
    // API Base URL - Change this to your API server URL
    API_BASE_URL: 'https://localhost:65378/api',

    // Alternative URLs for different environments
    // API_BASE_URL: 'http://localhost:65379/api',  // HTTP
    // API_BASE_URL: 'https://your-production-server.com/api',  // Production

    // API Endpoints
    ENDPOINTS: {
        GODOWN: '/godown',
        SUBITEMCODE: '/subitemcode',
        STOCK: '/stock',
        CURRENCY: '/currency',
        EMPLOYEE: '/employee',
        STOCK_DAMAGE: {
            VOUCHER: '/stockdamage/voucher',
            SAVE: '/stockdamage/save'
        }
    },

    // Application Settings
    SETTINGS: {
        // Default values
        DEFAULT_BATCH_NO: 'NA',
        DEFAULT_DR_AC_HEAD: 'Stock Damage',

        // Number formatting
        DECIMAL_PLACES: 2,

        // Toast notification duration (milliseconds)
        TOAST_DURATION: 5000,

        // Auto-save interval (milliseconds) - 0 to disable
        AUTO_SAVE_INTERVAL: 0
    },

    // Validation Messages
    MESSAGES: {
        REQUIRED_DATE: 'Please select a date',
        REQUIRED_WAREHOUSE: 'Please select a warehouse',
        REQUIRED_ITEM: 'Please select an item',
        REQUIRED_CURRENCY: 'Please select a currency',
        REQUIRED_QUANTITY: 'Please enter quantity',
        REQUIRED_RATE: 'Please enter rate',
        REQUIRED_EMPLOYEE: 'Please select an employee',
        INVALID_QUANTITY: 'Quantity must be greater than 0',
        INVALID_RATE: 'Rate must be greater than 0',
        NO_ENTRIES: 'Please add at least one entry before saving',
        SAVE_SUCCESS: 'Stock damage entries saved successfully',
        SAVE_ERROR: 'Error saving entries. Please try again.',
        LOAD_ERROR: 'Error loading data. Please refresh the page.',
        CONFIRM_DELETE: 'Are you sure you want to delete this entry?',
        CONFIRM_CLEAR: 'Are you sure you want to clear all entries?'
    }
};

// Freeze configuration to prevent accidental modifications
Object.freeze(CONFIG);
Object.freeze(CONFIG.ENDPOINTS);
Object.freeze(CONFIG.ENDPOINTS.STOCK_DAMAGE);
Object.freeze(CONFIG.SETTINGS);
Object.freeze(CONFIG.MESSAGES);
