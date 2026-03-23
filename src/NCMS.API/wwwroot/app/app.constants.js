(function () {
    'use strict';
    angular.module('ncmsApp')
        .constant('API_URL', '/api')
        .constant('ROLES', {
            ADMIN: 'Admin',
            CASHIER: 'Cashier',
            WAITER: 'Waiter',
            KITCHEN: 'Kitchen'
        })
        .constant('PAYMENT_METHODS', ['Cash', 'Card', 'Credit', 'OnlineTransfer', 'ENT'])
        .constant('TABLE_STATUSES', ['Available', 'Occupied', 'Reserved', 'Maintenance'])
        .constant('PRODUCT_LOCATIONS', ['Kitchen', 'Bar', 'Garland']);
})();
