(function () {
    'use strict';
    angular.module('ncmsApp').controller('CategoriesController', ['$scope', 'ApiService', 'Notify', function ($scope, Api, Notify) {
        $scope.categories = [];
        $scope.form = {};
        $scope.editing = false;
        $scope.showModal = false;

        $scope.load = function () {
            Api.get('/categories').then(function (res) { $scope.categories = res.data; });
        };
        $scope.load();

        $scope.openNew = function () { $scope.form = { sortOrder: 0 }; $scope.editing = false; $scope.showModal = true; };
        $scope.openEdit = function (c) { $scope.form = angular.copy(c); $scope.editing = true; $scope.showModal = true; };
        $scope.close = function () { $scope.showModal = false; };

        $scope.save = function () {
            var req = { name: $scope.form.name, description: $scope.form.description, sortOrder: $scope.form.sortOrder };
            var promise = $scope.editing ? Api.put('/categories/' + $scope.form.id, req) : Api.post('/categories', req);
            promise.then(function () { Notify.success('Category saved'); $scope.close(); $scope.load(); })
                .catch(function (err) { Notify.error(err.data?.message || 'Error saving'); });
        };

        $scope.remove = function (c) {
            if (confirm('Delete ' + c.name + '?')) {
                Api.delete('/categories/' + c.id).then(function () { Notify.success('Deleted'); $scope.load(); });
            }
        };
    }]);
})();
