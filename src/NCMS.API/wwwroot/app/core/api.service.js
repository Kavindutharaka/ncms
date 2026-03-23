(function () {
    'use strict';
    angular.module('ncmsApp').factory('ApiService', ['$http', 'API_URL', function ($http, API_URL) {
        var override = function (method, path, data) {
            return $http.post(API_URL + path, data || null, {
                headers: { 'X-HTTP-Method-Override': method }
            });
        };
        return {
            get: function (path, params) { return $http.get(API_URL + path, { params: params }); },
            post: function (path, data) { return $http.post(API_URL + path, data); },
            put: function (path, data) { return override('PUT', path, data); },
            delete: function (path) { return override('DELETE', path); }
        };
    }]);
})();
