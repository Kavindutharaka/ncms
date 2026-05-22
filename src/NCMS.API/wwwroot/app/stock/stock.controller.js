(function () {
    'use strict';
    angular.module('ncmsApp').controller('StockController', ['$scope', 'ApiService', 'Notify', function ($scope, Api, Notify) {
        $scope.stock = [];
        $scope.showLowOnly = false;
        $scope.editingMin = null;
        $scope.newMin = 0;

        $scope.load = function () {
            var path = $scope.showLowOnly ? '/stock/low-stock' : '/stock';
            Api.get(path).then(function (res) { $scope.stock = res.data; });
        };
        $scope.load();

        $scope.stockClass = function (s) {
            if (s.currentStock <= 0) return 'status-cancelled';
            if (s.currentStock <= s.minimumStock) return 'status-pending';
            return 'status-active';
        };

        $scope.startEditMin = function (s) {
            $scope.editingMin = s.productId;
            $scope.newMin = s.minimumStock;
        };
        $scope.cancelEditMin = function () { $scope.editingMin = null; };

        $scope.saveMin = function (s) {
            Api.put('/stock/' + s.productId + '/minimum', { minimum: parseFloat($scope.newMin) || 0 })
                .then(function () { Notify.success('Minimum updated'); $scope.editingMin = null; $scope.load(); })
                .catch(function () { Notify.error('Error updating minimum'); });
        };
    }]);
})();
