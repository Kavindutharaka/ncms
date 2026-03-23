(function () {
    'use strict';
    angular.module('ncmsApp').controller('DashboardController', ['$scope', 'ApiService', function ($scope, Api) {
        $scope.data = {};
        Api.get('/dashboard/summary').then(function (res) { $scope.data = res.data; });
    }]);
})();
