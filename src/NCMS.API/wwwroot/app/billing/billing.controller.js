(function () {
    'use strict';

    // Billing list - shows open orders ready for billing
    angular.module('ncmsApp').controller('BillingController', ['$scope', '$location', 'ApiService', 'Notify', function ($scope, $location, Api, Notify) {
        $scope.orders = [];

        $scope.load = function () {
            // Show Open and Billed orders (Billed = bill generated, payment pending)
            Api.get('/orders').then(function (res) {
                $scope.orders = res.data.filter(function (o) {
                    return o.status === 'Open' || o.status === 'Billed';
                });
            }).catch(function (err) {
                Notify.error('Error loading orders');
            });
        };
        $scope.load();

        $scope.openBilling = function (o) { $location.path('/billing/' + o.id); };

        $scope.statusClass = function (s) {
            return { 'Open': 'status-open', 'Billed': 'status-pending', 'Paid': 'status-active' }[s] || '';
        };
    }]);

    // Billing detail - generate bill & add payments
    angular.module('ncmsApp').controller('BillingDetailController', ['$scope', '$routeParams', '$location', 'ApiService', 'Notify', 'PAYMENT_METHODS', 'AuthService', function ($scope, $routeParams, $location, Api, Notify, PAYMENT_METHODS, Auth) {
        $scope.order = null;
        $scope.bill = null;
        $scope.paymentMethods = PAYMENT_METHODS;
        $scope.paymentForm = { paymentMethod: 'Cash', amount: 0, reference: '', creditCustomerId: null };
        $scope.discountForm = { percent: 0 };
        $scope.showPaymentModal = false;
        $scope.user = Auth.getUser();
        $scope.customers = [];
        $scope.restaurantSettings = {};

        Api.get('/customers').then(function (res) { $scope.customers = res.data; });
        Api.get('/settings').then(function (res) { $scope.restaurantSettings = res.data; });

        $scope.loadOrder = function () {
            Api.get('/orders/' + $routeParams.orderId).then(function (res) {
                $scope.order = res.data;
            });
        };

        $scope.loadBill = function () {
            Api.get('/bills/by-order/' + $routeParams.orderId)
                .then(function (res) { $scope.bill = res.data; })
                .catch(function () { $scope.bill = null; });
        };

        $scope.loadOrder();
        $scope.loadBill();

        $scope.hasServiceChargeItems = function () {
            return $scope.order && $scope.order.items && $scope.order.items.some(function(i){ return i.hasServiceCharge; });
        };

        $scope.generateBill = function () {
            Api.post('/bills/generate', { orderId: parseInt($routeParams.orderId), discountPercent: $scope.discountForm.percent || 0 })
                .then(function (res) {
                    $scope.bill = res.data;
                    Notify.success('Bill generated');
                    $scope.loadOrder();
                }).catch(function (err) { Notify.error(err.data && err.data.message || 'Cannot generate bill'); });
        };

        $scope.applyDiscount = function () {
            Api.put('/bills/' + $scope.bill.id + '/discount', $scope.discountForm.percent)
                .then(function (res) { $scope.bill = res.data; Notify.success('Discount applied'); })
                .catch(function () { Notify.error('Error applying discount'); });
        };

        $scope.openPayment = function () {
            $scope.paymentForm = { paymentMethod: 'Cash', amount: $scope.bill.balanceDue, reference: '', creditCustomerId: null };
            $scope.showPaymentModal = true;
        };
        $scope.closePayment = function () { $scope.showPaymentModal = false; };

        $scope.addPayment = function () {
            var payload = { paymentMethod: $scope.paymentForm.paymentMethod, amount: parseFloat($scope.paymentForm.amount), reference: $scope.paymentForm.reference || null, creditCustomerId: null };
            if ($scope.paymentForm.paymentMethod === 'Credit') {
                if (!$scope.paymentForm.creditCustomerId) return Notify.error('Select a customer for credit payment');
                payload.creditCustomerId = parseInt($scope.paymentForm.creditCustomerId);
            }
            Api.post('/bills/' + $scope.bill.id + '/payments', payload)
                .then(function (res) {
                    $scope.bill = res.data;
                    Notify.success('Payment recorded');
                    $scope.closePayment();
                    $scope.loadOrder();
                }).catch(function (err) { Notify.error(err.data && err.data.message || 'Error adding payment'); });
        };

        
        $scope.printBill = function () {
            if (!$scope.bill) return;
            var s = $scope.restaurantSettings || {};
            var allItems = $scope.order ? $scope.order.items : [];

            // Separate SC and non-SC items
            var noSC = allItems.filter(function(i){ return !i.hasServiceCharge; });
            var hasSC = allItems.filter(function(i){ return i.hasServiceCharge; });

            function itemRow(i) {
                return '<tr><td style="padding:2px 4px;">' + i.productName + '</td>'
                    + '<td style="text-align:center;padding:2px 4px;">' + i.quantity + '</td>'
                    + '<td style="text-align:right;padding:2px 4px;">Rs.' + Number(i.lineTotal||0).toFixed(2) + '</td></tr>';
            }

            var noSCRows = noSC.map(itemRow).join('');
            var scRows = hasSC.map(itemRow).join('');

            // SC rate label (use first item's rate, typically same for all)
            var scRate = hasSC.length > 0 ? hasSC[0].serviceChargePercent : 0;

            var pmts = ($scope.bill.payments||[]).map(function(p){
                return '<tr><td style="padding:2px 4px;">' + p.paymentMethod + '</td>'
                    + '<td style="padding:2px 4px;">' + (p.reference||'') + '</td>'
                    + '<td style="text-align:right;padding:2px 4px;">Rs.' + Number(p.amount||0).toFixed(2) + '</td></tr>';
            }).join('');

            var h = '<html><head><title>Bill ' + ($scope.bill.billNumber||'') + '</title>'
              + '<style>'
              + 'body{font-family:monospace;font-size:12px;margin:0;padding:12px;width:80mm}'
              + 'h2,h3,p{text-align:center;margin:3px 0}'
              + 'table{width:100%;border-collapse:collapse}'
              + 'td,th{font-size:11px}'
              + '.sec-title{font-weight:bold;font-size:11px;background:#f5f5f5;padding:2px 4px;margin:4px 0}'
              + 'hr{border:none;border-top:1px dashed #555;margin:5px 0}'
              + '@media print{button{display:none}}'
              + '</style></head><body>'
              + '<h2>' + (s.restaurantName||'Restaurant') + '</h2>'
              + (s.address ? '<p>' + s.address + '</p>' : '')
              + (s.contactNumber ? '<p>Tel: ' + s.contactNumber + '</p>' : '')
              + '<hr>'
              + '<h3>' + ($scope.bill.billNumber||'') + '</h3>'
              + '<p style="font-size:11px;color:#555;">' + (function(){ var d=new Date($scope.bill.createdAt); return d.toLocaleDateString('en-GB',{day:'2-digit',month:'short',year:'numeric'}) + ' ' + d.toLocaleTimeString('en-GB',{hour:'2-digit',minute:'2-digit'}); })() + '</p>'
              + '<p>Table: ' + ($scope.order ? $scope.order.tableNumber : '')
              + '&nbsp;|&nbsp;Waiter: ' + ($scope.order ? $scope.order.waiterName : '') + '</p>'
              + '<hr>';

            // Items without service charge
            if (noSC.length > 0) {
                h += (hasSC.length > 0 ? '<div class="sec-title">Items (No Service Charge)</div>' : '')
                   + '<table><thead><tr><th style="text-align:left;padding:2px 4px;">Item</th><th style="text-align:center;">Qty</th><th style="text-align:right;">Total</th></tr></thead>'
                   + '<tbody>' + noSCRows + '</tbody></table>';
            }

            // Items with service charge
            if (hasSC.length > 0) {
                h += '<div class="sec-title">Items + Service Charge (' + scRate + '%)</div>'
                   + '<table><thead><tr><th style="text-align:left;padding:2px 4px;">Item</th><th style="text-align:center;">Qty</th><th style="text-align:right;">Total</th></tr></thead>'
                   + '<tbody>' + scRows + '</tbody></table>';
            }

            // Totals
            h += '<hr><table>'
              + '<tr><td style="padding:2px 4px;">Sub Total</td><td style="text-align:right;padding:2px 4px;">Rs.' + Number($scope.bill.subTotal||0).toFixed(2) + '</td></tr>'
              + ($scope.bill.serviceChargeTotal > 0 ? '<tr><td style="padding:2px 4px;">Service Charge (' + scRate + '%)</td><td style="text-align:right;padding:2px 4px;">Rs.' + Number($scope.bill.serviceChargeTotal||0).toFixed(2) + '</td></tr>' : '')
              + ($scope.bill.discountAmount > 0 ? '<tr><td style="padding:2px 4px;">Discount (' + $scope.bill.discountPercent + '%)</td><td style="text-align:right;padding:2px 4px;color:#c00;">- Rs.' + Number($scope.bill.discountAmount||0).toFixed(2) + '</td></tr>' : '')
              + '<tr style="font-weight:bold;border-top:1px solid #333;"><td style="padding:2px 4px;">Total</td><td style="text-align:right;padding:2px 4px;">Rs.' + Number($scope.bill.totalAmount||0).toFixed(2) + '</td></tr>'
              + ($scope.bill.balanceDue > 0 ? '<tr><td style="padding:2px 4px;font-weight:bold;">Balance Due</td><td style="text-align:right;padding:2px 4px;font-weight:bold;color:#c00;">Rs.' + Number($scope.bill.balanceDue||0).toFixed(2) + '</td></tr>' : '')
              + '</table>'
              + ($scope.bill.creditCustomerName ? '<hr><p><b>Credit: ' + $scope.bill.creditCustomerName + '</b></p>' : '')
              + (pmts ? '<hr><p style="font-weight:bold;margin-bottom:3px;">Payments</p><table><thead><tr><th>Method</th><th>Ref</th><th style="text-align:right;">Amt</th></tr></thead><tbody>' + pmts + '</tbody></table>' : '')
              + '<hr><p style="font-size:10px;color:#555;">Thank you for visiting!</p>'
              + '</body></html>';

            var w = window.open('', '_blank', 'width=400,height=650');
            w.document.write(h); w.document.close(); w.focus(); w.print();
        };
$scope.goBack = function () { $location.path('/billing'); };

        $scope.paymentStatusClass = function () {
            if (!$scope.bill) return '';
            if ($scope.bill.status === 'Paid') return 'status-active';
            if ($scope.bill.paidAmount > 0) return 'status-pending';
            return 'status-open';
        };
    }]);

})();

