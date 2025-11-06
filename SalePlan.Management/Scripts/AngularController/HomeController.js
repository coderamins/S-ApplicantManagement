
var app = angular.module('app', ['angularUtils.directives.dirPagination']);

app.directive('allowOnlyNumbers', function () {
    return {
        restrict: 'A',
        link: function (scope, elm, attrs, ctrl) {
            elm.on('keydown', function (event) {
                if (event.which == 64 || event.which == 16) {
                    return false;
                } else if (event.which >= 48 && event.which <= 57) {
                    return true;
                } else if (event.which >= 96 && event.which <= 105) {
                    return true;
                } else if ([8, 13, 27, 37, 38, 39, 40].indexOf(event.which) > -1) {
                    return true;
                } else {
                    event.preventDefault();
                    return false;
                }
            });
        }
    }
});

app.controller('homeController', function ($scope, $http) {

    $scope.UpdateOrderStatus = function () {
        $scope.isLoading = true;
        if ($scope.prevorderstatus == $scope.SelectedStatusForEdit) {
            $.toast({ heading: 'پیغام', text: 'وضعیت انتخابی با وضعیت قبلی یکسان می باشد !', icon: 'error', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
            return false;
        }

        $http({
            method: 'GET',
            url: '/order/GetOrderStatistics',
        }).then(function (response) {

        }, function (error) {
            $(".preloader2").hide();
            $.toast({ heading: 'پیغام', text: 'خطا در بازیابی اطلاعات !', icon: 'error', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
        });

    }

    $scope.GetOrderStatistics();

});


