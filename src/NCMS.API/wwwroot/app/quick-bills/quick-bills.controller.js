(function () {
    'use strict';

    // Quick Bills List
    angular.module('ncmsApp').controller('QuickBillsController', ['$scope', '$location', 'ApiService', 'Notify', function ($scope, $location, Api, Notify) {
        $scope.bills = [];
        $scope.load = function () {
            Api.get('/quick-bills').then(function (res) { $scope.bills = res.data; });
        };
        $scope.load();
        $scope.openNew = function () { $location.path('/quick-bills/new'); };
        $scope.open = function (b) { $location.path('/quick-bills/' + b.id); };
        $scope.statusClass = function (s) {
            return { 'Open': 'status-open', 'Paid': 'status-active' }[s] || '';
        };
    }]);

    // Quick Bill Detail
    angular.module('ncmsApp').controller('QuickBillDetailController', ['$scope', '$routeParams', '$location', 'ApiService', 'Notify', 'PAYMENT_METHODS', function ($scope, $routeParams, $location, Api, Notify, PAYMENT_METHODS) {
        var billId = $routeParams.id;
        $scope.isNew = (billId === 'new');
        $scope.bill = null;
        $scope.categories = [];
        $scope.allProducts = [];
        $scope.paymentMethods = PAYMENT_METHODS;
        $scope.restaurantSettings = {};

        $scope.showAddItem = false;
        $scope.addStep = 1;
        $scope.selectedCategory = null;
        $scope.selectedProduct = null;
        $scope.itemForm = { quantity: 1, discountPercent: 0, notes: '' };
        $scope.showPaymentModal = false;
        $scope.paymentForm = { paymentMethod: 'Cash', amount: 0, reference: '', creditCustomerId: null };
        $scope.scForm = { amount: 0 };
        $scope.showScEdit = false;
        $scope.customers = [];

        // Package modal state
        $scope.packages = [];
        $scope.pkgModal = { show: false, selected: null, selectedOptional: {}, selectedGroup: {} };

        Api.get('/settings').then(function (res) { $scope.restaurantSettings = res.data; });
        Api.get('/categories').then(function (res) { $scope.categories = res.data; });
        Api.get('/products').then(function (res) { $scope.allProducts = res.data; });
        Api.get('/packages', { activeOnly: true }).then(function (res) { $scope.packages = res.data; });
        Api.get('/customers').then(function (res) { $scope.customers = res.data; });

        if (!$scope.isNew) {
            Api.get('/quick-bills/' + billId)
                .then(function (res) { $scope.bill = res.data; $scope.scForm.amount = res.data.serviceChargeAmount; })
                .catch(function () { Notify.error('Bill not found'); $location.path('/quick-bills'); });
        } else {
            // Auto-create bill immediately
            Api.post('/quick-bills', {}).then(function (res) {
                $scope.bill = res.data;
                $scope.isNew = false;
                $location.path('/quick-bills/' + res.data.id);
                Notify.success('Bill created');
            }).catch(function () { Notify.error('Error creating bill'); });
        }

        // Add item flow
        $scope.openAddItem = function () { $scope.showAddItem = true; $scope.addStep = 1; $scope.selectedCategory = null; $scope.selectedProduct = null; $scope.itemForm = { quantity: 1, discountPercent: 0, notes: '' }; };
        $scope.closeAddItem = function () { $scope.showAddItem = false; };
        $scope.selectCategory = function (c) { $scope.selectedCategory = c; $scope.addStep = 2; };
        $scope.backToCategories = function () { $scope.addStep = 1; $scope.selectedCategory = null; };
        $scope.selectProduct = function (p) { $scope.selectedProduct = p; $scope.addStep = 3; };
        $scope.backToProducts = function () { $scope.addStep = 2; $scope.selectedProduct = null; };
        $scope.productsForCategory = function () {
            if (!$scope.selectedCategory) return [];
            return $scope.allProducts.filter(function (p) { return p.categoryId == $scope.selectedCategory.id && p.isActive; });
        };

        $scope.addItem = function () {
            if (!$scope.selectedProduct) return;
            Api.post('/quick-bills/' + $scope.bill.id + '/items', {
                productId: $scope.selectedProduct.id,
                quantity: parseFloat($scope.itemForm.quantity) || 1,
                discountPercent: parseFloat($scope.itemForm.discountPercent) || 0,
                notes: $scope.itemForm.notes || null
            }).then(function (res) {
                $scope.bill = res.data;
                $scope.closeAddItem();
                Notify.success('Item added');
            }).catch(function (err) { Notify.error(err.data && err.data.message || 'Error adding item'); });
        };

        $scope.removeItem = function (item) {
            Api.delete('/quick-bills/' + $scope.bill.id + '/items/' + item.id)
                .then(function (res) { $scope.bill = res.data; Notify.success('Item removed'); })
                .catch(function () { Notify.error('Error removing item'); });
        };

        // Service Charge edit
        $scope.openScEdit = function () { $scope.scForm.amount = $scope.bill.serviceChargeAmount || 0; $scope.showScEdit = true; };
        $scope.closeScEdit = function () { $scope.showScEdit = false; };
        $scope.saveScAmount = function () {
            Api.put('/quick-bills/' + $scope.bill.id + '/sc', { serviceChargeAmount: parseFloat($scope.scForm.amount) || 0 })
                .then(function (res) { $scope.bill = res.data; $scope.closeScEdit(); Notify.success('Service charge updated'); })
                .catch(function () { Notify.error('Error updating service charge'); });
        };

        // Payment
        $scope.openPayment = function () {
            $scope.paymentForm = { paymentMethod: 'Cash', amount: $scope.bill.balanceDue, reference: '', creditCustomerId: null };
            $scope.showPaymentModal = true;
        };
        $scope.closePayment = function () { $scope.showPaymentModal = false; };
        $scope.addPayment = function () {
            if ($scope.paymentForm.paymentMethod === 'Credit' && !$scope.paymentForm.creditCustomerId)
                return Notify.error('Select a customer for credit payment');
            Api.post('/quick-bills/' + $scope.bill.id + '/payments', {
                paymentMethod: $scope.paymentForm.paymentMethod,
                amount: parseFloat($scope.paymentForm.amount),
                reference: $scope.paymentForm.reference || null,
                creditCustomerId: $scope.paymentForm.paymentMethod === 'Credit' ? parseInt($scope.paymentForm.creditCustomerId) : null
            }).then(function (res) {
                $scope.bill = res.data;
                $scope.closePayment();
                Notify.success('Payment recorded');
            }).catch(function (err) { Notify.error(err.data && err.data.message || 'Error adding payment'); });
        };

        // Package flow
        $scope.getSelectionGroups = function (pkg) {
            if (!pkg) return [];
            var groups = [];
            pkg.items.forEach(function (i) {
                if (i.selectionGroup && groups.indexOf(i.selectionGroup) === -1) groups.push(i.selectionGroup);
            });
            return groups;
        };

        $scope.openPackageModal = function () {
            $scope.pkgModal = { show: true, selected: null, selectedOptional: {}, selectedGroup: {} };
            $scope.closeAddItem();
        };
        $scope.closePkgModal = function () { $scope.pkgModal.show = false; };
        $scope.selectPkgToAdd = function (pkg) {
            $scope.pkgModal.selected = pkg;
            $scope.pkgModal.selectedOptional = {};
            $scope.pkgModal.selectedGroup = {};
        };
        $scope.backToPkgList = function () { $scope.pkgModal.selected = null; $scope.pkgModal.selectedOptional = {}; $scope.pkgModal.selectedGroup = {}; };
        $scope.confirmAddPackage = function () {
            var pkg = $scope.pkgModal.selected;
            if (!pkg) return;
            // plain optional checkboxes
            var optIds = pkg.items
                .filter(function (i) { return i.isOptional && !i.selectionGroup && $scope.pkgModal.selectedOptional[i.id]; })
                .map(function (i) { return i.id; });
            // radio group selections — one per group
            var grpIds = Object.values($scope.pkgModal.selectedGroup).filter(function (id) { return !!id; });
            var allIds = optIds.concat(grpIds);
            Api.post('/quick-bills/' + $scope.bill.id + '/add-package', {
                packageId: pkg.id,
                selectedOptionalItemIds: allIds
            }).then(function (res) {
                $scope.bill = res.data;
                $scope.closePkgModal();
                Notify.success(pkg.name + ' added');
            }).catch(function (err) { Notify.error(err.data && err.data.message || 'Error adding package'); });
        };

        $scope.goBack = function () { $location.path('/quick-bills'); };

        $scope.printBill = function () {
            if (!$scope.bill) return;
            var s = $scope.restaurantSettings || {};
            var items = ($scope.bill.items || []).map(function (i) {
                var disc = i.discountPercent > 0 ? ' (-' + i.discountPercent + '%)' : '';
                return '<tr><td style="padding:2px 4px;">' + i.productName + disc + '</td>'
                    + '<td style="text-align:center;padding:2px 4px;">' + i.quantity + '</td>'
                    + '<td style="text-align:right;padding:2px 4px;">Rs.' + Number(i.finalAmount || 0).toFixed(2) + '</td></tr>';
            }).join('');
            var pmts = ($scope.bill.payments || []).map(function (p) {
                return '<tr><td>' + p.paymentMethod + '</td><td>' + (p.reference || '') + '</td><td style="text-align:right;">Rs.' + Number(p.amount || 0).toFixed(2) + '</td></tr>';
            }).join('');
            var d = new Date($scope.bill.createdAt);
            var dateStr = d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' }) + ' ' + d.toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' });
            var h = '<html><head><title>' + $scope.bill.billNumber + '</title>'
                + '<style>body{font-family:monospace;font-size:20px;margin:0;padding:12px;width:80mm}h2,h3,p{text-align:center;margin:3px 0}table{width:100%;border-collapse:collapse}td,th{font-size:19px}hr{border:none;border-top:1px dashed #555;margin:5px 0}</style></head><body>'
                + '<h2>' + (s.restaurantName || 'Restaurant') + '</h2>'
                + (s.address ? '<p>' + s.address + '</p>' : '')
                + (s.contactNumber ? '<p>Tel: ' + s.contactNumber + '</p>' : '')
                + '<hr><h3>' + $scope.bill.billNumber + '</h3>'
                + '<p style="font-size:19px;color:#555;">' + dateStr + '</p>'
                + ($scope.bill.notes ? '<p style="font-size:19px;">' + $scope.bill.notes + '</p>' : '')
                + '<hr><table><thead><tr><th style="text-align:left;">Item</th><th>Qty</th><th style="text-align:right;">Total</th></tr></thead><tbody>' + items + '</tbody></table>'
                + '<hr><table>'
                + '<tr><td>Sub Total</td><td style="text-align:right;">Rs.' + Number($scope.bill.subTotal || 0).toFixed(2) + '</td></tr>'
                + ($scope.bill.totalDiscount > 0 ? '<tr><td>Discount</td><td style="text-align:right;color:#c00;">- Rs.' + Number($scope.bill.totalDiscount || 0).toFixed(2) + '</td></tr>' : '')
                + ($scope.bill.serviceChargeAmount > 0 ? '<tr><td>Service Charge</td><td style="text-align:right;">Rs.' + Number($scope.bill.serviceChargeAmount || 0).toFixed(2) + '</td></tr>' : '')
                + '<tr style="font-weight:bold;border-top:1px solid #333;"><td>Total</td><td style="text-align:right;">Rs.' + Number($scope.bill.total || 0).toFixed(2) + '</td></tr>'
                + ($scope.bill.balanceDue > 0 ? '<tr><td><b>Balance Due</b></td><td style="text-align:right;color:#c00;"><b>Rs.' + Number($scope.bill.balanceDue || 0).toFixed(2) + '</b></td></tr>' : '')
                + '</table>'
                + (pmts ? '<hr><table><thead><tr><th>Method</th><th>Ref</th><th style="text-align:right;">Amt</th></tr></thead><tbody>' + pmts + '</tbody></table>' : '')
                + '<hr><p style="font-size:18px;">Thank you!</p></body></html>';
            var w = window.open('', '_blank', 'width=500,height=800');
            w.document.write(h); w.document.close(); w.focus(); w.print();
        };
    }]);

})();
