(function () {
    'use strict';
    angular.module('ncmsApp').controller('GarlandController', ['$scope', 'ApiService', 'Notify', function ($scope, Api, Notify) {
        $scope.tab = 'girls';
        $scope.girls = [];
        $scope.products = [];
        $scope.selected = null;
        $scope.items = [];
        $scope.saving = false;
        $scope.loading = false;

        // Use object wrapper so ng-if child scope can mutate these via prototype chain
        $scope.entry = { commissionPct: 50 };

        // Pay modal state
        $scope.payModal = { show: false, girl: null, amount: null, notes: '' };

        // History state
        $scope.historyEntries = [];
        $scope.historySummary = [];
        $scope.historyLoading = false;
        $scope.hFilters = { girlId: '', from: null, to: null };

        // Paid history state
        $scope.payments = [];
        $scope.paymentsLoading = false;
        $scope.pFilters = { girlId: '' };
        $scope.paymentTotal = function () {
            return $scope.payments.reduce(function (s, p) { return s + p.amount; }, 0);
        };

        function fmtDate(d) {
            if (!d) return '';
            var dt = d instanceof Date ? d : new Date(d);
            return dt.toISOString().substr(0, 10);
        }

        function loadGirls() {
            $scope.loading = true;
            Api.get('/garland/girls').then(function (res) {
                $scope.girls = res.data;
                $scope.loading = false;
            });
        }

        Api.get('/products', { activeOnly: true }).then(function (res) {
            $scope.products = res.data;
        });

        loadGirls();

        // Select a girl — use function so parent scope is updated (not child)
        $scope.selectGirl = function (g) {
            $scope.selected = g;
            $scope.entry.commissionPct = 50;
            $scope.items = [{ productId: null, quantity: 1 }];
        };

        // Always close via function — direct assignment inside ng-if creates child scope property
        $scope.closePanel = function () { $scope.selected = null; };

        $scope.addRow = function () { $scope.items.push({ productId: null, quantity: 1 }); };
        $scope.removeRow = function (idx) { $scope.items.splice(idx, 1); };

        function getProductPrice(productId) {
            if (!productId) return 0;
            var p = $scope.products.find(function (x) { return x.id === productId; });
            return p ? p.price : 0;
        }

        $scope.rowValue = function (row) {
            return (row.quantity || 0) * getProductPrice(row.productId);
        };
        $scope.rowCommission = function (row) {
            return $scope.rowValue(row) * ($scope.entry.commissionPct || 0) / 100;
        };
        $scope.grandValue = function () {
            return $scope.items.reduce(function (s, r) { return s + $scope.rowValue(r); }, 0);
        };
        $scope.grandCommission = function () {
            return $scope.grandValue() * ($scope.entry.commissionPct || 0) / 100;
        };

        $scope.save = function () {
            var validItems = $scope.items.filter(function (r) { return r.productId && r.quantity > 0; });
            if (!validItems.length) { Notify.error('Add at least one product'); return; }

            $scope.saving = true;
            var payload = {
                girlId: $scope.selected.id,
                items: validItems.map(function (r) {
                    return { productId: r.productId, quantity: r.quantity, commissionPercent: $scope.entry.commissionPct };
                })
            };

            Api.post('/garland', payload).then(function (res) {
                Notify.success(res.data.count + ' items saved for ' + $scope.selected.name);
                $scope.saving = false;
                $scope.selected = null;
                loadGirls();
            }).catch(function (err) {
                Notify.error(err.data && err.data.message ? err.data.message : 'Error saving');
                $scope.saving = false;
            });
        };

        // Pay Commission modal
        $scope.openPayModal = function (g, $event) {
            $event.stopPropagation(); // don't trigger selectGirl
            $scope.payModal = { show: true, girl: g, amount: g.balance > 0 ? g.balance : null, notes: '' };
        };
        $scope.closePayModal = function () { $scope.payModal.show = false; };

        $scope.payCommission = function () {
            if (!$scope.payModal.amount || $scope.payModal.amount <= 0) {
                Notify.error('Enter a valid amount');
                return;
            }
            Api.post('/garland/pay', {
                girlId: $scope.payModal.girl.id,
                amount: $scope.payModal.amount,
                notes: $scope.payModal.notes
            }).then(function () {
                Notify.success('Commission payment recorded for ' + $scope.payModal.girl.name);
                $scope.payModal.show = false;
                loadGirls();
                // refresh payments tab if open
                if ($scope.tab === 'payments') $scope.loadPayments();
            }).catch(function (err) {
                Notify.error(err.data && err.data.message ? err.data.message : 'Error');
            });
        };

        // Paid history
        $scope.loadPayments = function () {
            $scope.paymentsLoading = true;
            var params = {};
            if ($scope.pFilters.girlId) params.girlId = $scope.pFilters.girlId;
            Api.get('/garland/payments', params).then(function (res) {
                $scope.payments = res.data;
                $scope.paymentsLoading = false;
            }).catch(function () {
                Notify.error('Failed to load payments');
                $scope.paymentsLoading = false;
            });
        };

        $scope.clearPayments = function () {
            $scope.pFilters = { girlId: '' };
            $scope.loadPayments();
        };

        // History
        $scope.loadHistory = function () {
            $scope.historyLoading = true;
            var params = {};
            if ($scope.hFilters.girlId) params.girlId = $scope.hFilters.girlId;
            if ($scope.hFilters.from)   params.from   = fmtDate($scope.hFilters.from);
            if ($scope.hFilters.to)     params.to     = fmtDate($scope.hFilters.to);

            Api.get('/garland', params).then(function (res) {
                $scope.historyEntries = res.data.entries;
                $scope.historySummary = res.data.summary;
                $scope.historyLoading = false;
            }).catch(function () {
                Notify.error('Failed to load history');
                $scope.historyLoading = false;
            });
        };

        $scope.clearHistory = function () {
            $scope.hFilters = { girlId: '', from: null, to: null };
            $scope.loadHistory();
        };

        $scope.deleteEntry = function (e) {
            if (!confirm('Delete this entry for ' + e.girlName + ' (' + e.productName + ')?')) return;
            Api.delete('/garland/' + e.id).then(function () {
                Notify.success('Deleted');
                $scope.loadHistory();
                loadGirls();
            }).catch(function () { Notify.error('Delete failed'); });
        };
    }]);
})();
