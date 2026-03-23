(function () {
    'use strict';
    angular.module('ncmsApp').controller('ProductsController', ['$scope', 'ApiService', 'Notify', 'PRODUCT_LOCATIONS', function ($scope, Api, Notify, PRODUCT_LOCATIONS) {
        $scope.products = []; $scope.categories = []; $scope.form = {};
        $scope.editing = false; $scope.showModal = false; $scope.filterCat = null;
        $scope.productLocations = PRODUCT_LOCATIONS;

        $scope.load = function () {
            var params = {};
            if ($scope.filterCat) params.categoryId = $scope.filterCat;
            Api.get('/products', params).then(function (res) { $scope.products = res.data; });
        };
        Api.get('/categories').then(function (res) { $scope.categories = res.data; });
        $scope.load();

        $scope.filterByCategory = function (id) { $scope.filterCat = $scope.filterCat === id ? null : id; $scope.load(); };

        $scope.openNew = function () { $scope.form = { serviceChargePercent: 10, hasServiceCharge: false }; $scope.editing = false; $scope.showModal = true; };
        $scope.openEdit = function (p) { $scope.form = angular.copy(p); $scope.editing = true; $scope.showModal = true; };
        $scope.close = function () { $scope.showModal = false; };

        $scope.save = function () {
            var req = { name: $scope.form.name, categoryId: $scope.form.categoryId, price: $scope.form.price, costPrice: $scope.form.costPrice || 0, hasServiceCharge: $scope.form.hasServiceCharge, serviceChargePercent: $scope.form.serviceChargePercent, imageUrl: $scope.form.imageUrl, location: $scope.form.location };
            var promise = $scope.editing ? Api.put('/products/' + $scope.form.id, req) : Api.post('/products', req);
            promise.then(function () { Notify.success('Product saved'); $scope.close(); $scope.load(); })
                .catch(function (err) { Notify.error(err.data?.message || 'Error'); });
        };

        $scope.remove = function (p) {
            if (confirm('Delete ' + p.name + '?')) {
                Api.delete('/products/' + p.id).then(function () { Notify.success('Deleted'); $scope.load(); });
            }
        };
    }]);
})();
