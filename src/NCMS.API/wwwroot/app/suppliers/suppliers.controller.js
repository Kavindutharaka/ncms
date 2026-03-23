(function () {
    'use strict';
    angular.module('ncmsApp').controller('SuppliersController', ['$scope', 'ApiService', 'Notify', function ($scope, Api, Notify) {
        $scope.suppliers = []; $scope.form = {}; $scope.editing = false; $scope.showModal = false;

        $scope.load = function () { Api.get('/suppliers').then(function (res) { $scope.suppliers = res.data; }); };
        $scope.load();

        $scope.openNew = function () { $scope.form = {}; $scope.editing = false; $scope.showModal = true; };
        $scope.openEdit = function (s) { $scope.form = angular.copy(s); $scope.editing = true; $scope.showModal = true; };
        $scope.close = function () { $scope.showModal = false; };

        $scope.save = function () {
            var req = { name: $scope.form.name, contactPerson: $scope.form.contactPerson, phone: $scope.form.phone, email: $scope.form.email, address: $scope.form.address };
            var promise = $scope.editing ? Api.put('/suppliers/' + $scope.form.id, req) : Api.post('/suppliers', req);
            promise.then(function () { Notify.success('Supplier saved'); $scope.close(); $scope.load(); })
                .catch(function (err) { Notify.error(err.data?.message || 'Error'); });
        };

        $scope.remove = function (s) {
            if (confirm('Delete ' + s.name + '?')) {
                Api.delete('/suppliers/' + s.id).then(function () { Notify.success('Deleted'); $scope.load(); });
            }
        };
    }]);
})();
