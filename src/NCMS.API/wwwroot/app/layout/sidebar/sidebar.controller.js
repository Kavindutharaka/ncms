(function () {
    'use strict';
    angular.module('ncmsApp').controller('SidebarController', ['$scope', '$rootScope', '$location', 'AuthService', function ($scope, $rootScope, $location, AuthService) {
        $scope.user = AuthService.getUser();
        $scope.isActive = function (path) {
            var current = $location.path();
            if (path === '/quick-bills/new') return current === '/quick-bills/new' || (current.indexOf('/quick-bills/') === 0);
            if (path === '/girl-bills/new') return current === '/girl-bills/new';
            if (path === '/girl-bills') return current === '/girl-bills' || (current.indexOf('/girl-bills/') === 0 && current !== '/girl-bills/new');
            return current === path;
        };

        // Sidebar collapse toggle
        if ($rootScope.sidebarCollapsed === undefined) $rootScope.sidebarCollapsed = false;
        $scope.toggleSidebar = function () { $rootScope.sidebarCollapsed = !$rootScope.sidebarCollapsed; };

        // Collapsible groups — true = open
        $scope.openGroups = { master: false, other: false };
        $scope.toggleGroup = function (g) { $scope.openGroups[g] = !$scope.openGroups[g]; };
        $scope.isGroupVisible = function (item) {
            // header items always visible; only sub-items get hidden
            if (item.header || item.divider || !item.group) return true;
            return $scope.openGroups[item.group];
        };

        $scope.menuItems = [];
        var role = $scope.user ? $scope.user.role : '';

        if (role === 'Kitchen') {
            $scope.menuItems = [
                { path: '/kot', icon: 'fa-fire', label: 'Kitchen Display' }
            ];
        } else if (role === 'Waiter') {
            $scope.menuItems = [
                { path: '/dashboard', icon: 'fa-tachometer', label: 'Dashboard' },
                { path: '/tables', icon: 'fa-th-large', label: 'Tables' },
                { path: '/orders', icon: 'fa-shopping-cart', label: 'Orders' },
                { path: '/reservations', icon: 'fa-calendar', label: 'Reservations' }
            ];
        } else if (role === 'Cashier') {
            $scope.menuItems = [
                { path: '/dashboard', icon: 'fa-tachometer', label: 'Dashboard' },
                { path: '/tables', icon: 'fa-th-large', label: 'Tables' },
                { path: '/staff-bills', icon: 'fa-id-card', label: 'Staff Bills' },
                { path: '/quick-bills/new', icon: 'fa-file-text', label: 'New Bill' },
                { path: '/girl-bills/new', icon: 'fa-plus-circle', label: 'New Girl Bill' },
                { path: '/orders', icon: 'fa-shopping-cart', label: 'Orders' },
                { path: '/billing', icon: 'fa-money', label: 'Billing' },
                { path: '/girls', icon: 'fa-female', label: 'Girls' },
                { path: '/girl-bills', icon: 'fa-file-text-o', label: 'Girl Bills', sub: true },
                { path: '/customers', icon: 'fa-address-book', label: 'Customers' },
                { path: '/reservations', icon: 'fa-calendar', label: 'Reservations' }
            ];
        } else {
            // Admin - all items
            $scope.menuItems = [
                { path: '/dashboard', icon: 'fa-tachometer', label: 'Dashboard' },
                { path: '/tables', icon: 'fa-th-large', label: 'Tables' },
                { path: '/staff-bills', icon: 'fa-id-card', label: 'Staff Bills' },
                { path: '/quick-bills/new', icon: 'fa-file-text', label: 'New Bill' },
                { path: '/girl-bills/new', icon: 'fa-plus-circle', label: 'New Girl Bill' },
                { divider: true },
                { header: 'Other', icon: 'fa-ellipsis-h', group: 'other' },
                { path: '/orders', icon: 'fa-shopping-cart', label: 'Orders', sub: true, group: 'other' },
                { path: '/kot', icon: 'fa-fire', label: 'Kitchen Display', sub: true, group: 'other' },
                { path: '/billing', icon: 'fa-money', label: 'Billing', sub: true, group: 'other' },
                { path: '/customers', icon: 'fa-address-book', label: 'Customers', sub: true, group: 'other' },
                { path: '/reservations', icon: 'fa-calendar', label: 'Reservations', sub: true, group: 'other' },
                { path: '/reports/table', icon: 'fa-history', label: 'Report', sub: true, group: 'other' },
                { divider: true },
                { header: 'Master', icon: 'fa-folder', group: 'master' },
                { path: '/products', icon: 'fa-cube', label: 'Products', sub: true, group: 'master' },
                { path: '/categories', icon: 'fa-tags', label: 'Categories', sub: true, group: 'master' },
                { path: '/girls', icon: 'fa-female', label: 'Girls', sub: true, group: 'master' },
                { path: '/garland', icon: 'fa-diamond', label: 'Garland & Crown', sub: true, group: 'master' },
                { path: '/packages', icon: 'fa-gift', label: 'Packages', sub: true, group: 'master' },
                { path: '/girl-bills', icon: 'fa-file-text-o', label: 'Girl Bills', sub: true, group: 'master' },
                { path: '/suppliers', icon: 'fa-truck', label: 'Suppliers', sub: true, group: 'master' },
                { path: '/grn', icon: 'fa-inbox', label: 'GRN', sub: true, group: 'master' },
                { path: '/stock', icon: 'fa-database', label: 'Stock', sub: true, group: 'master' },
                { path: '/stock-loans', icon: 'fa-exchange', label: 'In / Out', sub: true, group: 'master' },
                { divider: true },
                { path: '/users', icon: 'fa-users', label: 'Users' },
                { path: '/settings', icon: 'fa-cog', label: 'Settings' },
                { path: '/sessions', icon: 'fa-clock-o', label: 'Sessions' }
            ];
        }
    }]);
})();

