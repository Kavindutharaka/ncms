(function () {
    'use strict';
    angular.module('ncmsApp').factory('ApiService', ['$http', 'API_URL', function ($http, API_URL) {
        return {
            get: function (path, params) { return $http.get(API_URL + path, { params: params }); },
            post: function (path, data) { return $http.post(API_URL + path, data); },
            put: function (path, data) { return $http.put(API_URL + path, data); },
            delete: function (path) { return $http.delete(API_URL + path); }
        };
    }]);
})();
