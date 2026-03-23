(function () {
    'use strict';

    // Orders list
    angular.module('ncmsApp').controller('OrdersController', ['$scope', '$location', 'ApiService', 'Notify', function ($scope, $location, Api, Notify) {
        $scope.orders = [];
        $scope.filterStatus = '';

        $scope.load = function () {
            var params = {};
            if ($scope.filterStatus) params.status = $scope.filterStatus;
            Api.get('/orders', params).then(function (res) { $scope.orders = res.data; });
        };
        $scope.load();

        $scope.statusClass = function (s) {
            return { 'Open': 'status-open', 'Billed': 'status-pending', 'Paid': 'status-active', 'Cancelled': 'status-cancelled' }[s] || '';
        };

        $scope.openOrder = function (o) { $location.path('/orders/' + o.id); };
    }]);

    // Order detail
    angular.module('ncmsApp').controller('OrderDetailController', ['$scope', '$routeParams', '$location', 'ApiService', 'Notify', 'AuthService', function ($scope, $routeParams, $location, Api, Notify, Auth) {
        $scope.order = null;
        $scope.products = [];
        $scope.categories = [];
        $scope.selectedCategory = null;
        $scope.selectedProduct = null;
        $scope.itemForm = { quantity: 1, notes: '' };
        $scope.showAddItem = false;
        $scope.showDetails = false;
        $scope.user = Auth.getUser();

        $scope.openAddItem = function () {
            $scope.showAddItem = true;
            $scope.selectedCategory = null;
            $scope.selectedProduct = null;
            $scope.itemForm = { quantity: 1, notes: '' };
        };
        $scope.closeAddItem = function () {
            $scope.showAddItem = false;
            $scope.selectedCategory = null;
            $scope.selectedProduct = null;
        };
        $scope.selectCategory = function (c) {
            $scope.selectedCategory = c;
            $scope.selectedProduct = null;
        };
        $scope.backToCategories = function () {
            $scope.selectedCategory = null;
            $scope.selectedProduct = null;
        };
        $scope.selectProduct = function (p) {
            $scope.selectedProduct = p;
            $scope.itemForm = { quantity: 1, notes: '' };
        };
        $scope.backToProducts = function () {
            $scope.selectedProduct = null;
        };
        $scope.productsForCategory = function () {
            if (!$scope.selectedCategory) return [];
            return $scope.products.filter(function (p) { return p.categoryId == $scope.selectedCategory.id; });
        };

        // Package modal state
        $scope.packages = [];
        $scope.pkgModal = { show: false, selected: null, selectedOptional: {}, selectedGroup: {} };

        $scope.load = function () {
            Api.get('/orders/' + $routeParams.id).then(function (res) { $scope.order = res.data; });
        };
        $scope.load();

        Api.get('/products', { activeOnly: true }).then(function (res) { $scope.products = res.data; });
        Api.get('/categories').then(function (res) { $scope.categories = res.data; });
        Api.get('/packages', { activeOnly: true }).then(function (res) { $scope.packages = res.data; });

        $scope.filteredProducts = function () {
            if (!$scope.filterCat) return $scope.products;
            return $scope.products.filter(function (p) { return p.categoryId == $scope.filterCat; });
        };

        $scope.addItem = function () {
            if (!$scope.selectedProduct) return;
            Api.post('/orders/' + $scope.order.id + '/items', { productId: $scope.selectedProduct.id, quantity: $scope.itemForm.quantity, notes: $scope.itemForm.notes || null })
                .then(function () {
                    Notify.success('Item added');
                    $scope.closeAddItem();
                    $scope.load();
                }).catch(function (err) { Notify.error(err.data && err.data.message || 'Cannot add item'); });
        };

        $scope.removeItem = function (item) {
            if (!confirm('Remove ' + item.productName + '?')) return;
            Api.delete('/orders/' + $scope.order.id + '/items/' + item.id)
                .then(function () { Notify.success('Item removed'); $scope.load(); })
                .catch(function (err) { Notify.error(err.data && err.data.message || 'Cannot remove item'); });
        };

        $scope.removePackage = function (item) {
            if (!confirm('Remove package "' + item.productName + '" and all its items?')) return;
            Api.delete('/orders/' + $scope.order.id + '/remove-package/' + item.packageId)
                .then(function (res) { $scope.order = res.data; Notify.success('Package removed'); })
                .catch(function (err) { Notify.error(err.data && err.data.message || 'Cannot remove package'); });
        };

        $scope.sendToKitchen = function () {
            Api.post('/orders/' + $scope.order.id + '/send-to-kitchen', {})
                .then(function () { Notify.success('Sent to kitchen'); $scope.load(); })
                .catch(function (err) { Notify.error(err.data && err.data.message || 'No pending items to send'); });
        };

        // Package flow
        $scope.getSelectionGroups = function (pkg) {
            if (!pkg) return [];
            var groups = [];
            pkg.items.forEach(function (i) {
                if (i.selectionGroup && groups.indexOf(i.selectionGroup) === -1) groups.push(i.selectionGroup);
            });
            return groups;
        };
        $scope.openPackageModal = function () {
            $scope.pkgModal = { show: true, selected: null, selectedOptional: {}, selectedGroup: {} };
            $scope.closeAddItem();
        };
        $scope.closePkgModal = function () { $scope.pkgModal.show = false; };
        $scope.selectPkgToAdd = function (pkg) { $scope.pkgModal.selected = pkg; $scope.pkgModal.selectedOptional = {}; $scope.pkgModal.selectedGroup = {}; };
        $scope.backToPkgList = function () { $scope.pkgModal.selected = null; };
        $scope.confirmAddPackage = function () {
            var pkg = $scope.pkgModal.selected;
            if (!pkg) return;
            var optIds = pkg.items.filter(function (i) { return i.isOptional && !i.selectionGroup && $scope.pkgModal.selectedOptional[i.id]; }).map(function (i) { return i.id; });
            var grpIds = Object.values($scope.pkgModal.selectedGroup).filter(function (id) { return !!id; });
            Api.post('/orders/' + $scope.order.id + '/add-package', {
                packageId: pkg.id,
                selectedOptionalItemIds: optIds.concat(grpIds)
            }).then(function () {
                Notify.success(pkg.name + ' added');
                $scope.closePkgModal();
                $scope.load();
            }).catch(function (err) { Notify.error(err.data && err.data.message || 'Error adding package'); });
        };

        $scope.goToBilling = function () { $location.path('/billing/' + $scope.order.id); };
        $scope.goBack = function () { $location.path('/orders'); };

        $scope.kotStatusClass = function (s) {
            return { 'Pending': 'status-pending', 'Preparing': 'status-open', 'Ready': 'status-active' }[s] || '';
        };
    }]);

})();
