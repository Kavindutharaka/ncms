(function () {
    'use strict';
    angular.module('ncmsApp').controller('DayEndController', ['$scope', '$location', 'ApiService', 'Notify', function ($scope, $location, Api, Notify) {
        $scope.loading = false;
        $scope.data = null;
        $scope.selectedDate = new Date();

        function fmtDate(d) { return (d instanceof Date ? d : new Date(d)).toISOString().substr(0, 10); }

        $scope.load = function () {
            $scope.loading = true;
            $scope.data = null;
            Api.get('/day-end', { date: fmtDate($scope.selectedDate) })
                .then(function (res) { $scope.data = res.data; })
                .catch(function () { Notify.error('Error loading day end summary'); })
                .finally(function () { $scope.loading = false; });
        };
        $scope.load();

        $scope.goToBill = function (b) { $location.path(b.path); };

        $scope.grandTotal = function () {
            if (!$scope.data) return 0;
            return $scope.data.summary.reduce(function (s, r) { return s + r.total; }, 0);
        };
        $scope.grandBalance = function () {
            if (!$scope.data) return 0;
            return $scope.data.summary.reduce(function (s, r) { return s + r.balance; }, 0);
        };

        $scope.typeClass = function (type) {
            return { 'Bills': 'status-active', 'Quick Bills': 'status-open', 'Staff Bills': 'status-pending', 'Girl Bills': 'status-reserved' }[type] || '';
        };
    }]);
})();
