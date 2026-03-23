(function () {
    'use strict';
    angular.module('ncmsApp').controller('TableReportController', ['$scope', 'ApiService', 'Notify', function ($scope, Api, Notify) {
        $scope.logs = [];
        $scope.tables = [];
        $scope.loading = false;
        $scope.filters = { from: new Date(), to: new Date(), table: '' };

        function fmtDate(d) {
            if (!d) return '';
            var dt = d instanceof Date ? d : new Date(d);
            return dt.toISOString().substr(0, 10);
        }

        $scope.load = function () {
            $scope.loading = true;
            var params = {};
            if ($scope.filters.from) params.from = fmtDate($scope.filters.from);
            if ($scope.filters.to)   params.to   = fmtDate($scope.filters.to);
            if ($scope.filters.table) params.table = $scope.filters.table;

            Api.get('/table-report', params).then(function (res) {
                $scope.logs   = res.data.logs;
                $scope.tables = res.data.tables;
                $scope.loading = false;
            }).catch(function (err) {
                Notify.error(err.data?.message || 'Failed to load report');
                $scope.loading = false;
            });
        };

        $scope.clearFilters = function () {
            $scope.filters = { from: null, to: null, table: '' };
            $scope.load();
        };

        $scope.totalQty = function () {
            return $scope.logs.reduce(function (s, l) { return s + l.quantity; }, 0);
        };

        $scope.load();
    }]);
})();
