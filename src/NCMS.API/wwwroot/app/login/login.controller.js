(function () {
    'use strict';
    angular.module('ncmsApp').controller('LoginController', ['$scope', 'AuthService', 'Notify', function ($scope, AuthService, Notify) {
        $scope.credentials = {};
        $scope.loading = false;
        $scope.login = function () {
            $scope.loading = true;
            AuthService.login($scope.credentials.username, $scope.credentials.password)
                .then(function () { $scope.loading = false; })
                .catch(function () {
                    $scope.loading = false;
                    Notify.error('Invalid username or password');
                });
        };
    }]);
})();
