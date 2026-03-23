(function () {
    'use strict';
    angular.module('ncmsApp').controller('TablesController', ['$scope', '$location', 'ApiService', 'Notify', 'AuthService', function ($scope, $location, Api, Notify, AuthService) {
        $scope.tables = [];
        $scope.form = {};
        $scope.editing = false;
        $scope.showModal = false;
        $scope.user = AuthService.getUser();

        $scope.load = function () {
            Api.get('/tables').then(function (res) { $scope.tables = res.data; });
        };
        $scope.load();

        $scope.statusClass = function (s) {
            return { 'Available': 'status-active', 'Occupied': 'status-open', 'Reserved': 'status-pending', 'Maintenance': 'status-cancelled' }[s] || '';
        };

        $scope.openNew = function () { $scope.form = { capacity: 4 }; $scope.editing = false; $scope.showModal = true; };
        $scope.openEdit = function (t) { $scope.form = angular.copy(t); $scope.editing = true; $scope.showModal = true; };
        $scope.close = function () { $scope.showModal = false; };

        $scope.save = function () {
            var req = { tableNumber: $scope.form.tableNumber, capacity: $scope.form.capacity, locationX: $scope.form.locationX || 0, locationY: $scope.form.locationY || 0 };
            var promise = $scope.editing ? Api.put('/tables/' + $scope.form.id, req) : Api.post('/tables', req);
            promise.then(function () { Notify.success('Table saved'); $scope.close(); $scope.load(); })
                .catch(function (err) { Notify.error(err.data && err.data.message || 'Error saving'); });
        };

        $scope.remove = function (t) {
            if (confirm('Delete Table ' + t.tableNumber + '?')) {
                Api.delete('/tables/' + t.id).then(function () { Notify.success('Deleted'); $scope.load(); })
                    .catch(function () { Notify.error('Cannot delete table'); });
            }
        };

        $scope.openOrder = function (t) {
            if (t.currentOrderId) {
                if (t.currentOrderStatus === 'Billed') {
                    $location.path('/billing/' + t.currentOrderId);
                } else {
                    $location.path('/orders/' + t.currentOrderId);
                }
            } else {
                Api.get('/users/waiters').then(function (res) {
                    $scope.waiters = res.data;
                    $scope.newOrder = { tableId: t.id, tableName: t.tableNumber };
                    $scope.showOrderModal = true;
                });
            }
        };

        $scope.closeOrderModal = function () { $scope.showOrderModal = false; };

        $scope.createOrder = function () {
            Api.post('/orders', { tableId: $scope.newOrder.tableId, waiterId: $scope.newOrder.waiterId })
                .then(function (res) {
                    Notify.success('Order created');
                    $scope.closeOrderModal();
                    $location.path('/orders/' + res.data.id);
                }).catch(function (err) { Notify.error(err.data && err.data.message || 'Error'); });
        };
    }]);
})();
