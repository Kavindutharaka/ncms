(function () {
    'use strict';
    angular.module('ncmsApp').controller('SettingsController', ['$scope', 'ApiService', 'Notify', function ($scope, Api, Notify) {
        $scope.form = { restaurantName: '', address: '', contactNumber: '' };
        $scope.saving = false;

        Api.get('/settings').then(function (res) {
            $scope.form = { restaurantName: res.data.restaurantName, address: res.data.address, contactNumber: res.data.contactNumber };
        });

        $scope.save = function () {
            $scope.saving = true;
            Api.put('/settings', $scope.form)
                .then(function (res) {
                    $scope.form = { restaurantName: res.data.restaurantName, address: res.data.address, contactNumber: res.data.contactNumber };
                    Notify.success('Settings saved');
                })
                .catch(function () { Notify.error('Error saving settings'); })
                .finally(function () { $scope.saving = false; });
        };
    }]);
})();
