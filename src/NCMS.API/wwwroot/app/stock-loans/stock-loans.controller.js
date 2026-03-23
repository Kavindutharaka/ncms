(function () {
    'use strict';
    angular.module('ncmsApp').controller('StockLoansController', ['$scope', 'ApiService', 'Notify', function ($scope, Api, Notify) {
        $scope.loans = [];
        $scope.categories = [];
        $scope.products = [];
        $scope.stockMap = {};
        $scope.filter = 'all';
        $scope.showModal = false;
        $scope.outForm = {};

        function loadLoans() {
            Api.get('/stock-loans').then(function (res) { $scope.loans = res.data; });
        }

        function loadStock() {
            Api.get('/stock').then(function (res) {
                $scope.stockMap = {};
                res.data.forEach(function (s) { $scope.stockMap[s.productId] = s.currentStock; });
            });
        }

        Api.get('/categories').then(function (res) { $scope.categories = res.data.filter(function(c){ return c.isActive; }); });
        Api.get('/products', { activeOnly: true }).then(function (res) { $scope.products = res.data; });
        loadLoans();
        loadStock();

        $scope.productsForCategory = function (catId) {
            return $scope.products.filter(function (p) { return p.categoryId === catId; });
        };

        $scope.filteredLoans = function () {
            if ($scope.filter === 'all') return $scope.loans;
            return $scope.loans.filter(function (l) { return l.status === $scope.filter; });
        };

        $scope.openOut = function () {
            $scope.outForm = { selectedCategory: null, selectedProduct: null, quantity: null, personName: '', notes: '' };
            $scope.showModal = true;
        };

        $scope.closeModal = function () { $scope.showModal = false; };

        $scope.submitOut = function () {
            if (!$scope.outForm.quantity || $scope.outForm.quantity <= 0) { Notify.error('Enter a valid quantity'); return; }
            if (!$scope.outForm.personName || !$scope.outForm.personName.trim()) { Notify.error('Enter the person name'); return; }
            var req = {
                productId: $scope.outForm.selectedProduct.id,
                quantity: $scope.outForm.quantity,
                personName: $scope.outForm.personName.trim(),
                notes: $scope.outForm.notes || null
            };
            Api.post('/stock-loans', req)
                .then(function () {
                    Notify.success('Stock out recorded');
                    $scope.closeModal();
                    loadLoans();
                    loadStock();
                })
                .catch(function (err) { Notify.error(err.data && err.data.message || 'Error'); });
        };

        $scope.markReturned = function (loan) {
            if (!confirm('Mark "' + loan.productName + '" (qty: ' + loan.quantity + ') as returned from ' + loan.personName + '?')) return;
            Api.put('/stock-loans/' + loan.id + '/return', {})
                .then(function () {
                    Notify.success('Stock returned and added back');
                    loadLoans();
                    loadStock();
                })
                .catch(function (err) { Notify.error(err.data && err.data.message || 'Error'); });
        };
    }]);
})();
