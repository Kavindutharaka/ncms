(function () {
    'use strict';
    angular.module('ncmsApp', ['ngRoute', 'ngAnimate'])
        .controller('MainController', ['$scope', 'AuthService', function ($scope, AuthService) {
            $scope.isLoggedIn = AuthService.isLoggedIn();
            $scope.$on('auth:login', function () { $scope.isLoggedIn = true; });
            $scope.$on('auth:logout', function () { $scope.isLoggedIn = false; });
            // Template path variables (used by ng-include in index.html)
            $scope.tpl = {
                login:   'app/login/login.html',
                sidebar: 'app/layout/sidebar/sidebar.html',
                navbar:  'app/layout/navbar/navbar.html'
            };
        }]);
})();
