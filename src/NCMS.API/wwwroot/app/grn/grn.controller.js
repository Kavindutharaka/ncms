(function () {
    'use strict';
    angular.module('ncmsApp').controller('GrnController', ['$scope', 'ApiService', 'Notify', function ($scope, Api, Notify) {
        $scope.grns = []; $scope.suppliers = []; $scope.products = [];
        $scope.showModal = false; $scope.form = { items: [], receivedDate: new Date() };

        $scope.expandedId = null;

        $scope.load = function () { Api.get('/grn').then(function (res) { $scope.grns = res.data; }); };
        Api.get('/suppliers', { activeOnly: true }).then(function (res) { $scope.suppliers = res.data; });
        Api.get('/products', { activeOnly: true }).then(function (res) { $scope.products = res.data; });
        $scope.load();

        $scope.toggleExpand = function (g) {
            $scope.expandedId = ($scope.expandedId === g.id) ? null : g.id;
        };
        $scope.isExpanded = function (g) { return $scope.expandedId === g.id; };

        $scope.openNew = function () {
            $scope.form = { items: [{ productId: null, quantity: 0, unitCost: 0 }], receivedDate: new Date() };
            $scope.showModal = true;
        };
        $scope.close = function () { $scope.showModal = false; };

        $scope.addItem = function () { $scope.form.items.push({ productId: null, quantity: 0, unitCost: 0 }); };
        $scope.removeItem = function (i) { $scope.form.items.splice(i, 1); };

        $scope.getTotal = function () {
            return $scope.form.items.reduce(function (sum, i) { return sum + (i.quantity * i.unitCost); }, 0);
        };

        $scope.save = function () {
            var req = { supplierId: $scope.form.supplierId, receivedDate: $scope.form.receivedDate, notes: $scope.form.notes, items: $scope.form.items };
            Api.post('/grn', req).then(function () { Notify.success('GRN created & stock updated'); $scope.close(); $scope.load(); })
                .catch(function (err) { Notify.error(err.data?.message || 'Error'); });
        };
    }]);
})();
