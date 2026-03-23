(function () {
    'use strict';
    angular.module('ncmsApp').controller('UsersController', ['$scope', 'ApiService', 'Notify', 'ROLES', function ($scope, Api, Notify, ROLES) {
        $scope.users = [];
        $scope.form = {};
        $scope.editing = false;
        $scope.showModal = false;
        $scope.roles = [ROLES.ADMIN, ROLES.CASHIER, ROLES.WAITER, ROLES.KITCHEN];

        $scope.load = function () {
            Api.get('/users').then(function (res) { $scope.users = res.data; });
        };
        $scope.load();

        $scope.openNew = function () { $scope.form = { role: 'Waiter' }; $scope.editing = false; $scope.showModal = true; };
        $scope.openEdit = function (u) { $scope.form = angular.copy(u); $scope.form.password = ''; $scope.editing = true; $scope.showModal = true; };
        $scope.close = function () { $scope.showModal = false; };

        $scope.save = function () {
            var req = { username: $scope.form.username, password: $scope.form.password || undefined, fullName: $scope.form.fullName, role: $scope.form.role };
            var promise = $scope.editing ? Api.put('/users/' + $scope.form.id, req) : Api.post('/users', req);
            promise.then(function () { Notify.success('User saved'); $scope.close(); $scope.load(); })
                .catch(function (err) { Notify.error(err.data && err.data.message || 'Error saving'); });
        };

        $scope.remove = function (u) {
            if (confirm('Delete user ' + u.username + '?')) {
                Api.delete('/users/' + u.id).then(function () { Notify.success('Deleted'); $scope.load(); })
                    .catch(function () { Notify.error('Cannot delete user'); });
            }
        };

        $scope.roleClass = function (r) {
            return { 'Admin': 'status-cancelled', 'Cashier': 'status-pending', 'Waiter': 'status-open', 'Kitchen': 'status-active' }[r] || '';
        };
    }]);
})();
