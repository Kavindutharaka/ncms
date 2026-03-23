(function () {
    'use strict';
    angular.module('ncmsApp').controller('PackagesController', ['$scope', 'ApiService', 'Notify', function ($scope, Api, Notify) {
        $scope.packages = [];
        $scope.products = [];
        $scope.loading = false;

        // Package modal
        $scope.pkgModal = { show: false, editing: false, form: {} };

        // Selected package for item management
        $scope.selected = null;
        $scope.addItemForm = { productId: null, quantity: 1, isOptional: false };

        function load() {
            $scope.loading = true;
            Api.get('/packages').then(function (res) {
                $scope.packages = res.data;
                $scope.loading = false;
                // Refresh selected if open
                if ($scope.selected) {
                    $scope.selected = $scope.packages.find(function (p) { return p.id === $scope.selected.id; }) || null;
                }
            }).catch(function () {
                Notify.error('Failed to load packages');
                $scope.loading = false;
            });
        }

        Api.get('/products', { activeOnly: true }).then(function (res) {
            $scope.products = res.data;
        });

        load();

        // Package CRUD
        $scope.openNew = function () {
            $scope.pkgModal = { show: true, editing: false, form: { name: '', price: 0 } };
        };

        $scope.openEdit = function (pkg, $event) {
            if ($event) $event.stopPropagation();
            $scope.pkgModal = { show: true, editing: true, form: { id: pkg.id, name: pkg.name, price: pkg.price, isActive: pkg.isActive } };
        };

        $scope.closePkgModal = function () { $scope.pkgModal.show = false; };

        $scope.savePkg = function () {
            var f = $scope.pkgModal.form;
            var promise = $scope.pkgModal.editing
                ? Api.put('/packages/' + f.id, { name: f.name, price: f.price, isActive: f.isActive })
                : Api.post('/packages', { name: f.name, price: f.price });
            promise.then(function () {
                Notify.success('Package saved');
                $scope.closePkgModal();
                load();
            }).catch(function (err) {
                Notify.error(err.data && err.data.message ? err.data.message : 'Error saving package');
            });
        };

        $scope.toggleActive = function (pkg, $event) {
            $event.stopPropagation();
            Api.put('/packages/' + pkg.id, { name: pkg.name, price: pkg.price, isActive: !pkg.isActive })
                .then(function () { load(); })
                .catch(function () { Notify.error('Failed to update'); });
        };

        // Select package to manage items
        $scope.selectPackage = function (pkg) {
            $scope.selected = pkg;
            $scope.addItemForm = { productId: null, quantity: 1, isOptional: false, selectionGroup: '' };
        };

        $scope.closePanel = function () { $scope.selected = null; };

        // Item management
        $scope.addItem = function () {
            if (!$scope.addItemForm.productId) { Notify.error('Select a product'); return; }
            var isOpt = $scope.addItemForm.isOptional === true || $scope.addItemForm.isOptional === 'true';
            Api.post('/packages/' + $scope.selected.id + '/items', {
                productId: parseInt($scope.addItemForm.productId),
                quantity: parseFloat($scope.addItemForm.quantity) || 1,
                isOptional: isOpt,
                selectionGroup: isOpt && $scope.addItemForm.selectionGroup ? $scope.addItemForm.selectionGroup : null
            }).then(function (res) {
                Notify.success('Item added');
                $scope.addItemForm = { productId: null, quantity: 1, isOptional: false, selectionGroup: '' };
                load();
            }).catch(function (err) {
                Notify.error(err.data && err.data.message ? err.data.message : 'Error adding item');
            });
        };

        $scope.removeItem = function (item) {
            if (!confirm('Remove ' + item.productName + ' from this package?')) return;
            Api.delete('/packages/' + $scope.selected.id + '/items/' + item.id).then(function () {
                Notify.success('Item removed');
                load();
            }).catch(function () { Notify.error('Failed to remove item'); });
        };

        $scope.getProductPrice = function (productId) {
            if (!productId) return 0;
            var p = $scope.products.find(function (x) { return x.id === productId; });
            return p ? p.price : 0;
        };
    }]);
})();
