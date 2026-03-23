(function () {
    'use strict';
    angular.module('ncmsApp').controller('KotController', ['$scope', '$interval', 'ApiService', 'Notify', function ($scope, $interval, Api, Notify) {
        $scope.kots = [];
        var poll;

        $scope.load = function () {
            Api.get('/kot/pending').then(function (res) { $scope.kots = res.data; });
        };
        $scope.load();

        // Auto-refresh every 15 seconds
        poll = $interval($scope.load, 15000);
        $scope.$on('$destroy', function () { $interval.cancel(poll); });

        $scope.updateStatus = function (kot, status) {
            Api.put('/kot/' + kot.id + '/status', JSON.stringify(status))
                .then(function () {
                    Notify.success('KOT ' + kot.kotNumber + ' - ' + status);
                    $scope.load();
                }).catch(function () { Notify.error('Error updating status'); });
        };

        $scope.urgencyClass = function (minutes) {
            if (minutes >= 20) return 'kot-urgent';
            if (minutes >= 10) return 'kot-warning';
            return '';
        };

        $scope.statusClass = function (s) {
            return { 'Pending': 'status-pending', 'Preparing': 'status-open', 'Ready': 'status-active' }[s] || '';
        };
    }]);
})();
