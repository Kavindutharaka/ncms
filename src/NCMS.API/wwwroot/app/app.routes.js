(function () {
    'use strict';
    angular.module('ncmsApp').config(['$routeProvider', '$locationProvider', function ($routeProvider, $locationProvider) {
        $routeProvider
            .when('/dashboard', { templateUrl: 'app/dashboard/dashboard.html', controller: 'DashboardController' })
            .when('/categories', { templateUrl: 'app/categories/categories.html', controller: 'CategoriesController' })
            .when('/products', { templateUrl: 'app/products/products.html', controller: 'ProductsController' })
            .when('/suppliers', { templateUrl: 'app/suppliers/suppliers.html', controller: 'SuppliersController' })
            .when('/grn', { templateUrl: 'app/grn/grn.html', controller: 'GrnController' })
            .when('/stock', { templateUrl: 'app/stock/stock.html', controller: 'StockController' })
            .when('/tables', { templateUrl: 'app/tables/tables.html', controller: 'TablesController' })
            .when('/reservations', { templateUrl: 'app/reservations/reservations.html', controller: 'ReservationsController' })
            .when('/orders', { templateUrl: 'app/orders/orders.html', controller: 'OrdersController' })
            .when('/orders/:id', { templateUrl: 'app/orders/order-detail.html', controller: 'OrderDetailController' })
            .when('/kot', { templateUrl: 'app/kot/kot.html', controller: 'KotController' })
            .when('/billing', { templateUrl: 'app/billing/billing.html', controller: 'BillingController' })
            .when('/billing/:orderId', { templateUrl: 'app/billing/billing-detail.html', controller: 'BillingDetailController' })
            .when('/users', { templateUrl: 'app/users/users.html', controller: 'UsersController' })
            .when('/customers', { templateUrl: 'app/customers/customers.html', controller: 'CustomersController' })
            .when('/customers/:id', { templateUrl: 'app/customers/customer-balance.html', controller: 'CustomerBalanceController' })
            .when('/settings', { templateUrl: 'app/settings/settings.html', controller: 'SettingsController' })
            .when('/staff-bills', { templateUrl: 'app/staff-bills/staff-bills.html', controller: 'StaffBillsController' })
            .when('/staff-bills/:id', { templateUrl: 'app/staff-bills/staff-bill-detail.html', controller: 'StaffBillDetailController' })
            .when('/girls', { templateUrl: 'app/girls/girls.html', controller: 'GirlsController' })
            .when('/girl-bills', { templateUrl: 'app/girls/girl-bills.html', controller: 'GirlBillsController' })
            .when('/girl-bills/:id', { templateUrl: 'app/girls/girl-bill-detail.html', controller: 'GirlBillDetailController' })
            .when('/girls/:id/balance', { templateUrl: 'app/girls/girl-balance.html', controller: 'GirlBalanceController' })
            .when('/quick-bills', { templateUrl: 'app/quick-bills/quick-bills.html', controller: 'QuickBillsController' })
            .when('/quick-bills/:id', { templateUrl: 'app/quick-bills/quick-bill-detail.html', controller: 'QuickBillDetailController' })
            .when('/day-end', { templateUrl: 'app/day-end/day-end.html', controller: 'DayEndController' })
            .when('/sessions', { templateUrl: 'app/sessions/sessions.html', controller: 'SessionsController' })
            .when('/sessions/:id', { templateUrl: 'app/sessions/session-detail.html', controller: 'SessionDetailController' })
            .when('/garland', { templateUrl: 'app/garland/garland.html', controller: 'GarlandController' })
            .when('/packages', { templateUrl: 'app/packages/packages.html', controller: 'PackagesController' })
            .when('/stock-loans', { templateUrl: 'app/stock-loans/stock-loans.html', controller: 'StockLoansController' })
            .when('/reports/table', { templateUrl: 'app/reports/table-report.html', controller: 'TableReportController' })
            .otherwise({ redirectTo: '/dashboard' });
    }]);
})();

