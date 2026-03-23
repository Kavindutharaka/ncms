(function () {
    'use strict';
    angular.module('ncmsApp').factory('Notify', ['$rootScope', '$timeout', function ($rootScope, $timeout) {
        $rootScope.notifications = [];
        function show(type, msg) {
            var n = { type: type, message: msg };
            $rootScope.notifications.push(n);
            $timeout(function () {
                var i = $rootScope.notifications.indexOf(n);
                if (i > -1) $rootScope.notifications.splice(i, 1);
            }, 3000);
        }
        return {
            success: function (msg) { show('success', msg); },
            error: function (msg) { show('danger', msg); },
            warning: function (msg) { show('warning', msg); },
            info: function (msg) { show('info', msg); }
        };
    }]);
})();
