
Dropzone.autoDiscover = false;
var app = angular.module('app', ['angularUtils.directives.dirPagination', 'ui.sortable']);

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

app.directive('input', function ($parse) {
    return {
        restrict: 'E',
        require: '?ngModel',
        link: function (scope, element, attrs) {
            if (attrs.ngModel && attrs.value) {
                $parse(attrs.ngModel).assign(scope, attrs.value);
            }
        }
    };
});

app.controller('saleplanController', function ($scope, $http) {
    $scope.isLoading = false;

    var vm = this;
    vm.DealersCapacity = [];
    vm.SalePlans = [];
    vm.pageno = 1;
    vm.total_count = 0;
    vm.itemsPerPage = 20;
    vm.newSalePlanId = 0;

    $scope.IRFavaRegisterEnrollmentApplicantsInfo = function () {
        $.confirm({
            title: 'برورسانی ؟',
            content: 'آیا از ادامه فرآیند مطمئن هستید ؟',
            autoClose: 'cancelAction|10000',
            buttons: {
                changeStatus: {
                    text: 'تغییر وضعیت',
                    action: function () {
                        $(".preloader2").show();
                        $http({
                            method: 'POST',
                            url: '/SalePlan/IRFavaRegisterEnrollmentApplicantsInfo?SalePlanId=' + $scope.SalePlanId + "&salePlanType=2"// + $scope.salePlanType,
                        }).then(function (response) {
                            $(".preloader2").hide();
                            debugger;
                            if (response.data.result.insertedItems > 0)
                                $.toast({ heading: 'پیغام', text: 'تعداد' + response.data.result.insertedItems + 'رکورد با موفقیت ثبت شد .', icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
                            else
                                $.toast({ heading: 'پیغام', text: 'رکورد جدیدی ثبت نشد !', icon: 'error', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });

                        }, function (error) {
                            $(".preloader2").hide();
                            $.toast({ heading: 'خطا', text: 'خطا در انجام درخواست !', icon: 'error', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
                        });
                    }
                },
                cancelAction: function () {
                    $(".preloader2").hide();
                    $.alert('بروزرسانی لغو گردید !');
                }
            }
        });
    };


    //--------------------------------------


    $scope.CreateNewSalePlanByIranFavaSalePlan = function () {
        $.confirm({
            title: 'برورسانی ؟',
            content: 'آیا از ادامه فرآیند مطمئن هستید ؟',
            autoClose: 'cancelAction|10000',
            buttons: {
                changeStatus: {
                    text: 'تغییر وضعیت',
                    action: function () {
                        $(".preloader2").show();
                        $http({
                            method: 'POST',
                            url: '/SalePlan/CreateNewSalePlanByIranFavaSalePlan?SalePlanId=' + $scope.SalePlanId ,
                        }).then(function (response) {
                            $(".preloader2").hide();
                            vm.newSalePlanId = response.data.newSalePlanId;
                            $.toast({ heading: 'پیغام', text: response.data.Message, icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });

                        }, function (error) {
                            $(".preloader2").hide();
                            $.toast({ heading: 'خطا', text: 'خطا در انجام درخواست !', icon: 'error', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
                        });
                    }
                },
                cancelAction: function () {
                    $(".preloader2").hide();
                    $.alert('بروزرسانی لغو گردید !');
                }
            }
        });
    };

    //------------------------------------------------------
});
