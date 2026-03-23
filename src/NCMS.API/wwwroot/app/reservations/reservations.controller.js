(function () {
    'use strict';
    angular.module('ncmsApp').controller('ReservationsController', ['$scope', 'ApiService', 'Notify', function ($scope, Api, Notify) {
        $scope.reservations = [];
        $scope.tables = [];
        $scope.form = {};
        $scope.showModal = false;
        $scope.filterDate = null;
        $scope.filterStatus = '';

        $scope.load = function () {
            var params = {};
            if ($scope.filterDate) params.date = $scope.filterDate;
            if ($scope.filterStatus) params.status = $scope.filterStatus;
            Api.get('/reservations', params).then(function (res) { $scope.reservations = res.data; });
        };

        Api.get('/tables').then(function (res) { $scope.tables = res.data.filter(function (t) { return t.isActive; }); });
        $scope.load();

        $scope.statusClass = function (s) {
            return { 'Confirmed': 'status-active', 'Pending': 'status-pending', 'Cancelled': 'status-cancelled', 'Completed': 'status-open' }[s] || '';
        };

        $scope.openNew = function () {
            var now = new Date();
            $scope.form = { reservedFrom: new Date(now.getTime() + 3600000), reservedUntil: new Date(now.getTime() + 7200000), partySize: 2 };
            $scope.showModal = true;
        };
        $scope.close = function () { $scope.showModal = false; };

        $scope.save = function () {
            var req = {
                tableId: parseInt($scope.form.tableId),
                customerName: $scope.form.customerName,
                customerPhone: $scope.form.customerPhone,
                reservedFrom: $scope.form.reservedFrom,
                reservedUntil: $scope.form.reservedUntil,
                partySize: $scope.form.partySize,
                notes: $scope.form.notes
            };
            Api.post('/reservations', req)
                .then(function () { Notify.success('Reservation created'); $scope.close(); $scope.load(); })
                .catch(function (err) { Notify.error(err.data && err.data.message || 'Error'); });
        };

        $scope.updateStatus = function (r, status) {
            Api.put('/reservations/' + r.id + '/status', JSON.stringify(status))
                .then(function () { Notify.success('Status updated'); $scope.load(); })
                .catch(function () { Notify.error('Error updating status'); });
        };
    }]);
})();
