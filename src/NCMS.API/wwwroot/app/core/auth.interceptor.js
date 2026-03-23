(function () {
    'use strict';
    angular.module('ncmsApp')
        .factory('AuthInterceptor', ['$q', '$injector', function ($q, $injector) {
            return {
                request: function (config) {
                    var token = localStorage.getItem('token');
                    if (token) config.headers.Authorization = 'Bearer ' + token;
                    return config;
                },
                responseError: function (response) {
                    if (response.status === 401) {
                        var AuthService = $injector.get('AuthService');
                        AuthService.logout();
                    }
                    return $q.reject(response);
                }
            };
        }])
        .config(['$httpProvider', function ($httpProvider) {
            $httpProvider.interceptors.push('AuthInterceptor');
        }]);
})();
