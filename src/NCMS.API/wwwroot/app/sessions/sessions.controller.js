(function () {
    'use strict';

    // ── Sessions List ─────────────────────────────────────────────────────
    angular.module('ncmsApp').controller('SessionsController', ['$scope', '$location', 'ApiService', 'Notify',
        function ($scope, $location, Api, Notify) {
            $scope.sessions = [];
            $scope.loading = false;
            $scope.starting = false;
            $scope.selectedDate = new Date();

            function fmtDate(d) { return (d instanceof Date ? d : new Date(d)).toISOString().substr(0, 10); }

            $scope.load = function () {
                $scope.loading = true;
                Api.get('/sessions', { date: fmtDate($scope.selectedDate) })
                    .then(function (res) { $scope.sessions = res.data; })
                    .catch(function () { Notify.error('Error loading sessions'); })
                    .finally(function () { $scope.loading = false; });
            };
            $scope.load();

            $scope.startSession = function () {
                $scope.starting = true;
                Api.post('/sessions', {})
                    .then(function (res) {
                        Notify.success('Session started: ' + res.data.sessionNumber);
                        $location.path('/sessions/' + res.data.id);
                    })
                    .catch(function (err) {
                        Notify.error((err.data && err.data.message) || 'Error starting session');
                    })
                    .finally(function () { $scope.starting = false; });
            };

            $scope.open = function (s) { $location.path('/sessions/' + s.id); };

            $scope.statusClass = function (s) {
                return s === 'Open' ? 'status-open' : 'status-paid';
            };
        }]);

    // ── Session Detail ────────────────────────────────────────────────────
    angular.module('ncmsApp').controller('SessionDetailController', ['$scope', '$routeParams', '$location', 'ApiService', 'Notify',
        function ($scope, $routeParams, $location, Api, Notify) {
            $scope.loading = true;
            $scope.data = null;
            $scope.ending = false;
            $scope.tab = 'summary';

            $scope.load = function () {
                $scope.loading = true;
                Api.get('/sessions/' + $routeParams.id)
                    .then(function (res) { $scope.data = res.data; })
                    .catch(function () { Notify.error('Error loading session'); })
                    .finally(function () { $scope.loading = false; });
            };
            $scope.load();

            $scope.endSession = function () {
                if (!confirm('End session ' + ($scope.data && $scope.data.session.sessionNumber) + '?')) return;
                $scope.ending = true;
                Api.put('/sessions/' + $routeParams.id + '/end', {})
                    .then(function () { Notify.success('Session ended'); $scope.load(); })
                    .catch(function (err) { Notify.error((err.data && err.data.message) || 'Error ending session'); })
                    .finally(function () { $scope.ending = false; });
            };

            $scope.goBack = function () { $location.path('/sessions'); };
            $scope.goToBill = function (b) { $location.path(b.path); };

            $scope.grandTotal = function () {
                if (!$scope.data) return 0;
                return $scope.data.summary.reduce(function (s, r) { return s + r.total; }, 0);
            };
            $scope.grandBalance = function () {
                if (!$scope.data) return 0;
                return $scope.data.summary.reduce(function (s, r) { return s + r.balance; }, 0);
            };
            $scope.typeClass = function (type) {
                return { 'Bills': 'status-active', 'Quick Bills': 'status-open', 'Staff Bills': 'status-pending', 'Girl Bills': 'status-reserved' }[type] || '';
            };
            $scope.totalSold = function () {
                if (!$scope.data || !$scope.data.soldProducts) return 0;
                return $scope.data.soldProducts.reduce(function (s, p) { return s + p.qty; }, 0);
            };
        }]);
})();
