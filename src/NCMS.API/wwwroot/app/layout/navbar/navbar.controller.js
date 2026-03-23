(function () {
    'use strict';
    angular.module('ncmsApp').controller('NavbarController', ['$scope', 'AuthService', 'ApiService', function ($scope, AuthService, Api) {
        $scope.user = AuthService.getUser();
        $scope.restaurantName = 'Restaurant & Nightclub Management System';
        Api.get('/settings').then(function (res) {
            if (res.data && res.data.restaurantName) $scope.restaurantName = res.data.restaurantName;
        });
        $scope.logout = function () { AuthService.logout(); };
    }]);
})();
