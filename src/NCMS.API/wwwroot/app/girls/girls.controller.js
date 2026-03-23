(function () {
    'use strict';

    // Girls List / Management
    angular.module('ncmsApp').controller('GirlsController', ['$scope', '$location', 'ApiService', 'Notify', function ($scope, $location, Api, Notify) {
        $scope.girls = [];
        $scope.showForm = false;
        $scope.editGirl = null;
        $scope.form = { name: '', contactNumber: '', commissionPercent: 0 };

        $scope.load = function () {
            Api.get('/girls').then(function (res) { $scope.girls = res.data; });
        };
        $scope.load();

        $scope.openAdd = function () {
            $scope.editGirl = null;
            $scope.form = { name: '', contactNumber: '', commissionPercent: 0 };
            $scope.showForm = true;
        };

        $scope.openEdit = function (g) {
            $scope.editGirl = g;
            $scope.form = { name: g.name, contactNumber: g.contactNumber || '', commissionPercent: g.commissionPercent, isActive: g.isActive };
            $scope.showForm = true;
        };

        $scope.cancelForm = function () { $scope.showForm = false; };

        $scope.save = function () {
            if (!$scope.form.name) return Notify.error('Enter girl name');
            if ($scope.editGirl) {
                Api.put('/girls/' + $scope.editGirl.id, $scope.form)
                    .then(function () { Notify.success('Updated'); $scope.showForm = false; $scope.load(); })
                    .catch(function () { Notify.error('Error saving'); });
            } else {
                Api.post('/girls', $scope.form)
                    .then(function () { Notify.success('Girl added'); $scope.showForm = false; $scope.load(); })
                    .catch(function () { Notify.error('Error adding girl'); });
            }
        };

        $scope.openNewBill = function () { $location.path('/girl-bills/new'); };
        $scope.openAllBills = function () { $location.path('/girl-bills'); };
        $scope.openBalance = function (g) { $location.path('/girls/' + g.id + '/balance'); };
    }]);

    // Girl Bills List
    angular.module('ncmsApp').controller('GirlBillsController', ['$scope', '$location', 'ApiService', 'Notify', function ($scope, $location, Api, Notify) {
        $scope.bills = [];
        $scope.load = function () {
            Api.get('/girl-bills').then(function (res) { $scope.bills = res.data; });
        };
        $scope.load();
        $scope.openNew = function () { $location.path('/girl-bills/new'); };
        $scope.open = function (b) { $location.path('/girl-bills/' + b.id); };
        $scope.statusClass = function (s) {
            return { 'Open': 'status-open', 'Paid': 'status-active' }[s] || '';
        };
        $scope.girlNames = function (bill) {
            return (bill.girls || []).map(function (g) { return g.girlName; }).join(', ');
        };
    }]);

    // Girl Bill Detail
    angular.module('ncmsApp').controller('GirlBillDetailController', ['$scope', '$routeParams', '$location', 'ApiService', 'Notify', 'PAYMENT_METHODS', function ($scope, $routeParams, $location, Api, Notify, PAYMENT_METHODS) {
        var billId = $routeParams.id;
        $scope.isNew = (billId === 'new');
        $scope.bill = null;
        $scope.allGirls = [];
        $scope.categories = [];
        $scope.allProducts = [];
        $scope.paymentMethods = PAYMENT_METHODS;
        $scope.restaurantSettings = {};

        $scope.newBillForm = { selectedGirlIds: [] };
        $scope.showAddItem = false;
        $scope.addStep = 1;
        $scope.selectedCategory = null;
        $scope.selectedProduct = null;
        $scope.itemForm = { quantity: 1, discountPercent: 0, notes: '' };
        $scope.showPaymentModal = false;
        $scope.paymentForm = { paymentMethod: 'Cash', amount: 0, reference: '', creditCustomerId: null };
        $scope.customers = [];

        // Package modal state
        $scope.packages = [];
        $scope.pkgModal = { show: false, selected: null, selectedOptional: {}, selectedGroup: {} };

        Api.get('/settings').then(function (res) { $scope.restaurantSettings = res.data; });
        Api.get('/categories').then(function (res) { $scope.categories = res.data; });
        Api.get('/products').then(function (res) { $scope.allProducts = res.data; });
        Api.get('/girls').then(function (res) { $scope.allGirls = res.data.filter(function (g) { return g.isActive; }); });
        Api.get('/packages', { activeOnly: true }).then(function (res) { $scope.packages = res.data; });
        Api.get('/customers').then(function (res) { $scope.customers = res.data; });

        if (!$scope.isNew) {
            Api.get('/girl-bills/' + billId)
                .then(function (res) { $scope.bill = res.data; })
                .catch(function () { Notify.error('Bill not found'); $location.path('/girl-bills'); });
        }

        $scope.toggleGirl = function (g) {
            var idx = $scope.newBillForm.selectedGirlIds.indexOf(g.id);
            if (idx === -1) { $scope.newBillForm.selectedGirlIds.push(g.id); }
            else { $scope.newBillForm.selectedGirlIds.splice(idx, 1); }
        };
        $scope.isGirlSelected = function (g) {
            return $scope.newBillForm.selectedGirlIds.indexOf(g.id) !== -1;
        };

        $scope.createBill = function () {
            if ($scope.newBillForm.selectedGirlIds.length === 0) return Notify.error('Select at least one girl');
            Api.post('/girl-bills', { girlIds: $scope.newBillForm.selectedGirlIds })
                .then(function (res) {
                    $scope.bill = res.data;
                    $scope.isNew = false;
                    $location.path('/girl-bills/' + res.data.id);
                    Notify.success('Girl bill created');
                }).catch(function () { Notify.error('Error creating bill'); });
        };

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
            Api.post('/girl-bills/' + $scope.bill.id + '/items', {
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
            Api.delete('/girl-bills/' + $scope.bill.id + '/items/' + item.id)
                .then(function (res) { $scope.bill = res.data; Notify.success('Item removed'); })
                .catch(function () { Notify.error('Error removing item'); });
        };

        $scope.openPayment = function () {
            $scope.paymentForm = { paymentMethod: 'Cash', amount: $scope.bill.balanceDue, reference: '', creditCustomerId: null };
            $scope.showPaymentModal = true;
        };
        $scope.closePayment = function () { $scope.showPaymentModal = false; };
        $scope.addPayment = function () {
            if ($scope.paymentForm.paymentMethod === 'Credit' && !$scope.paymentForm.creditCustomerId)
                return Notify.error('Select a customer for credit payment');
            Api.post('/girl-bills/' + $scope.bill.id + '/payments', {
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
            var optIds = pkg.items
                .filter(function (i) { return i.isOptional && !i.selectionGroup && $scope.pkgModal.selectedOptional[i.id]; })
                .map(function (i) { return i.id; });
            var grpIds = Object.values($scope.pkgModal.selectedGroup).filter(function (id) { return !!id; });
            var allIds = optIds.concat(grpIds);
            Api.post('/girl-bills/' + $scope.bill.id + '/add-package', {
                packageId: pkg.id,
                selectedOptionalItemIds: allIds
            }).then(function (res) {
                $scope.bill = res.data;
                $scope.closePkgModal();
                Notify.success(pkg.name + ' added');
            }).catch(function (err) { Notify.error(err.data && err.data.message || 'Error adding package'); });
        };

        $scope.goBack = function () { $location.path('/girl-bills'); };

        $scope.printBill = function () {
            if (!$scope.bill) return;
            var s = $scope.restaurantSettings || {};

            // Split items: SC vs non-SC
            var allItems = $scope.bill.items || [];
            var scItems = allItems.filter(function (i) { return i.hasServiceCharge; });
            var nonScItems = allItems.filter(function (i) { return !i.hasServiceCharge; });

            function itemRow(i) {
                var disc = i.discountPercent > 0 ? ' <span style="color:#c00;">(-' + i.discountPercent + '%)</span>' : '';
                return '<tr><td style="padding:2px 4px;">' + i.productName + disc + '</td>'
                    + '<td style="text-align:center;padding:2px 4px;">' + i.quantity + '</td>'
                    + '<td style="text-align:right;padding:2px 4px;">Rs.' + Number(i.finalAmount || 0).toFixed(2) + '</td></tr>';
            }

            var itemsHtml = '';
            if (nonScItems.length > 0) {
                itemsHtml += nonScItems.map(itemRow).join('');
            }
            if (scItems.length > 0) {
                itemsHtml += '<tr><td colspan="3" style="padding:3px 4px;font-size:10px;color:#666;border-top:1px dashed #aaa;">-- Service Charge Items --</td></tr>';
                itemsHtml += scItems.map(itemRow).join('');
            }

            var pmts = ($scope.bill.payments || []).map(function (p) {
                return '<tr><td>' + p.paymentMethod + '</td><td>' + (p.reference || '') + '</td><td style="text-align:right;">Rs.' + Number(p.amount || 0).toFixed(2) + '</td></tr>';
            }).join('');

            var d = new Date($scope.bill.createdAt);
            var dateStr = d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' }) + ' ' + d.toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' });
            var girlNames = ($scope.bill.girls || []).map(function (g) { return g.girlName; }).join(', ');

            var commSection = '';

            var h = '<html><head><title>' + $scope.bill.billNumber + '</title>'
                + '<style>body{font-family:monospace;font-size:12px;margin:0;padding:12px;width:80mm}h2,h3,p{text-align:center;margin:3px 0}table{width:100%;border-collapse:collapse}td,th{font-size:11px}hr{border:none;border-top:1px dashed #555;margin:5px 0}</style></head><body>'
                + '<h2>' + (s.restaurantName || 'Restaurant') + '</h2>'
                + (s.address ? '<p>' + s.address + '</p>' : '')
                + (s.contactNumber ? '<p>Tel: ' + s.contactNumber + '</p>' : '')
                + '<hr><h3>' + $scope.bill.billNumber + '</h3>'
                + '<p style="font-size:11px;color:#555;">' + dateStr + '</p>'
                + '<p>Girls: <strong>' + girlNames + '</strong></p>'
                + '<hr><table><thead><tr><th style="text-align:left;">Item</th><th>Qty</th><th style="text-align:right;">Total</th></tr></thead><tbody>' + itemsHtml + '</tbody></table>'
                + '<hr><table>'
                + '<tr><td>Sub Total</td><td style="text-align:right;">Rs.' + Number($scope.bill.subTotal || 0).toFixed(2) + '</td></tr>'
                + ($scope.bill.totalDiscount > 0 ? '<tr><td>Discount</td><td style="text-align:right;color:#c00;">- Rs.' + Number($scope.bill.totalDiscount || 0).toFixed(2) + '</td></tr>' : '')
                + '<tr style="font-weight:bold;border-top:1px solid #333;"><td>Total</td><td style="text-align:right;">Rs.' + Number($scope.bill.total || 0).toFixed(2) + '</td></tr>'
                + ($scope.bill.balanceDue > 0 ? '<tr><td><b>Balance Due</b></td><td style="text-align:right;color:#c00;"><b>Rs.' + Number($scope.bill.balanceDue || 0).toFixed(2) + '</b></td></tr>' : '')
                + '</table>'
                + commSection
                + (pmts ? '<hr><table><thead><tr><th>Method</th><th>Ref</th><th style="text-align:right;">Amt</th></tr></thead><tbody>' + pmts + '</tbody></table>' : '')
                + '<hr><p style="font-size:10px;">Thank you!</p></body></html>';
            var w = window.open('', '_blank', 'width=400,height=700');
            w.document.write(h); w.document.close(); w.focus(); w.print();
        };
    }]);

    // Girl Balance - commission view & settlement for a single girl
    angular.module('ncmsApp').controller('GirlBalanceController', ['$scope', '$routeParams', '$location', 'ApiService', 'Notify', function ($scope, $routeParams, $location, Api, Notify) {
        var girlId = $routeParams.id;
        $scope.girl = null;
        $scope.payments = [];
        $scope.showSettleModal = false;
        $scope.settleForm = { amount: 0, notes: '' };

        $scope.load = function () {
            Api.get('/girls/' + girlId).then(function (res) { $scope.girl = res.data; });
            Api.get('/girls/' + girlId + '/commission-payments').then(function (res) { $scope.payments = res.data; });
        };
        $scope.load();

        $scope.goBack = function () { $location.path('/girls'); };

        $scope.openSettle = function () {
            $scope.settleForm = { amount: $scope.girl ? $scope.girl.commissionBalance : 0, notes: '' };
            $scope.showSettleModal = true;
        };
        $scope.closeSettle = function () { $scope.showSettleModal = false; };

        $scope.settle = function () {
            if (!$scope.settleForm.amount || $scope.settleForm.amount <= 0) return Notify.error('Enter a valid amount');
            Api.post('/girls/commission-payments', {
                girlId: parseInt(girlId),
                amount: parseFloat($scope.settleForm.amount),
                notes: $scope.settleForm.notes || null
            }).then(function () {
                Notify.success('Commission paid');
                $scope.closeSettle();
                $scope.load();
            }).catch(function () { Notify.error('Error recording payment'); });
        };
    }]);

})();
