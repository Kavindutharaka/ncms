(function () {
    'use strict';

    angular.module('ncmsApp').controller('CustomersController', ['$scope', '$location', 'ApiService', 'Notify', 'AuthService', function ($scope, $location, Api, Notify, Auth) {
        $scope.customers = [];
        $scope.user = Auth.getUser();
        $scope.showAdd = false;
        $scope.form = {};

        $scope.load = function () {
            Api.get('/customers').then(function (res) { $scope.customers = res.data; });
        };
        $scope.load();

        $scope.openAdd = function () { $scope.showAdd = true; $scope.form = {}; };
        $scope.cancelAdd = function () { $scope.showAdd = false; };

        $scope.save = function () {
            if (!$scope.form.name) return Notify.error('Name is required');
            Api.post('/customers', $scope.form)
                .then(function () { Notify.success('Customer added'); $scope.showAdd = false; $scope.load(); })
                .catch(function () { Notify.error('Error saving customer'); });
        };

        $scope.viewBalance = function (c) { $location.path('/customers/' + c.id); };
    }]);

    angular.module('ncmsApp').controller('CustomerBalanceController', ['$scope', '$routeParams', '$location', 'ApiService', 'Notify', function ($scope, $routeParams, $location, Api, Notify) {
        $scope.sheet = null;
        $scope.showSettle = false;
        $scope.settleForm = { amount: 0, notes: '' };

        $scope.load = function () {
            Api.get('/customers/' + $routeParams.id + '/balance-sheet')
                .then(function (res) { $scope.sheet = res.data; })
                .catch(function () { Notify.error('Customer not found'); $location.path('/customers'); });
        };
        $scope.load();

        $scope.openSettle = function () {
            $scope.settleForm = { amount: $scope.sheet.customer.balance, notes: '' };
            $scope.showSettle = true;
        };
        $scope.closeSettle = function () { $scope.showSettle = false; };

        $scope.settle = function () {
            if (!$scope.settleForm.amount || $scope.settleForm.amount <= 0) return Notify.error('Enter a valid amount');
            Api.post('/customers/settle', { customerId: parseInt($routeParams.id), amount: parseFloat($scope.settleForm.amount), notes: $scope.settleForm.notes || null })
                .then(function (res) {
                    $scope.sheet = res.data;
                    Notify.success('Credit settled');
                    $scope.closeSettle();
                }).catch(function () { Notify.error('Error settling credit'); });
        };

        $scope.goBack = function () { $location.path('/customers'); };
    }]);

})();
