(function () {
    'use strict';
    angular.module('ncmsApp').factory('AuthService', ['$http', '$rootScope', 'API_URL', function ($http, $rootScope, API_URL) {
        var service = {};
        service.login = function (username, password) {
            return $http.post(API_URL + '/auth/login', { username: username, password: password })
                .then(function (res) {
                    localStorage.setItem('token', res.data.token);
                    localStorage.setItem('user', JSON.stringify(res.data));
                    $rootScope.$broadcast('auth:login');
                    return res.data;
                });
        };
        service.logout = function () {
            localStorage.removeItem('token');
            localStorage.removeItem('user');
            $rootScope.$broadcast('auth:logout');
        };
        service.getToken = function () { return localStorage.getItem('token'); };
        service.isLoggedIn = function () { return !!localStorage.getItem('token'); };
        service.getUser = function () {
            var u = localStorage.getItem('user');
            return u ? JSON.parse(u) : null;
        };
        service.hasRole = function (role) {
            var u = service.getUser();
            return u && u.role === role;
        };
        return service;
    }]);
})();
