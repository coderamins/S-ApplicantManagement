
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

    $scope.UpdateWinnersByAnncCarRow = function () {
        $.confirm({
            title: 'برورسانی ؟',
            content: 'آیا از بروزرسانی مطمئن هستید ؟',
            autoClose: 'cancelAction|10000',
            buttons: {
                changeStatus: {
                    text: 'تغییر وضعیت',
                    action: function () {
                        $(".preloader2").show();
                        $http({
                            method: 'POST',
                            url: '/SalePlan/UpdateWinnersByAnncCarRow?SalePlanId=' + $scope.SalePlanId + "&RezervCapBase=" + $scope.RezervCapBase,
                        }).then(function (response) {
                            $(".preloader2").hide();
                            vm.GetSalePlanStatistics();
                            $.toast({ heading: 'پیغام', text: 'عملیات بروزرسانی با موفقیت انجام شد .', icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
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

    $scope.FinalUpdateWinnersToPayment = function () {
        $.confirm({
            title: 'برورسانی ؟',
            content: 'آیا از بروزرسانی مطمئن هستید ؟',
            autoClose: 'cancelAction|10000',
            buttons: {
                changeStatus: {
                    text: 'تغییر وضعیت',
                    action: function () {
                        $(".preloader2").show();
                        $http({
                            method: 'POST',
                            url: '/SalePlan/FinalUpdateWinnersToPayment?SalePlanId=' + $scope.SalePlanId,
                        }).then(function (response) {
                            $(".preloader2").hide();
                            $.toast({ heading: 'پیغام', text: 'عملیات بروزرسانی با موفقیت انجام شد .', icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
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


    //--- برروزرسانی و اعلام ظرفیت دستی----

    $scope.PreparingReserves = function () {
        $.confirm({
            title: 'آماده سازی ؟',
            content: 'آیا از انجام درخواست مطمئن هستید ؟',
            autoClose: 'cancelAction|10000',
            buttons: {
                changeStatus: {
                    text: 'تغییر وضعیت',
                    action: function () {
                        $(".preloader2").show();
                        $http({
                            method: 'POST',
                            url: '/SalePlan/PreparingReserves?saleplan_id=' + $scope.ApplicantManagement.SalePlanId,
                        }).then(function (response) {
                            $(".preloader2").hide();
                            $.toast({ heading: 'پیغام', text: 'درخواست با موفقیت انجام شد .', icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
                        }, function (error) {
                            $(".preloader2").hide();
                            $.toast({ heading: 'خطا', text: 'خطا در انجام درخواست !', icon: 'error', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
                        });
                    }
                },
                cancelAction: function () {
                    $(".preloader2").hide();
                    $.alert('انجام درخواست لغو گردید !');
                }
            }
        });
    };

    $scope.TurnOverUpdatedReserves = function () {
        $.confirm({
            title: 'نهایی سازی اعلام ظرفیت ؟',
            content: 'آیا از انجام درخواست مطمئن هستید ؟',
            autoClose: 'cancelAction|10000',
            buttons: {
                changeStatus: {
                    text: 'تغییر وضعیت',
                    action: function () {
                        $(".preloader2").show();
                        $http({
                            method: 'POST',
                            url: '/SalePlan/TurnOverUpdatedReserves?saleplan_id=' + $scope.ApplicantManagement.SalePlanId,
                        }).then(function (response) {
                            $(".preloader2").hide();
                            $.toast({ heading: 'پیغام', text: 'درخواست با موفقیت انجام شد .', icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
                        }, function (error) {
                            $(".preloader2").hide();
                            $.toast({ heading: 'خطا', text: 'خطا در انجام درخواست !', icon: 'error', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
                        });
                    }
                },
                cancelAction: function () {
                    $(".preloader2").hide();
                    $.alert('انجام درخواست لغو گردید !');
                }
            }
        });
    };


    $scope.ManualUpdateRegister = function () {
        $.confirm({
            title: 'ثبت و بروزرسانی ؟',
            content: 'آیا از ثبت مطمئن هستید ؟',
            autoClose: 'cancelAction|10000',
            buttons: {
                changeStatus: {
                    text: 'تغییر وضعیت',
                    action: function () {
                        $(".preloader2").show();
                        $http({
                            method: 'POST',
                            url: '/SalePlan/ManualUpdateRegister',
                            data: $scope.saleplan,
                        }).then(function (response) {
                            $(".preloader2").hide();
                            $.toast({ heading: 'پیغام', text: 'عملیات بروزرسانی با موفقیت انجام شد .', icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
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


    vm.GetSalePlanStatistics = function () {
        vm.SalePlanWinners = [];
        $(".preloader2").show();
        $http.get("/SalePlan/GetSalePlanStatistics?SalePlanId="+$scope.SalePlanId).success(function (response) {
            $(".preloader2").hide();
            vm.SalePlanWinners = response.List;
            $scope.sum_main_capacity = response.sum_main_capacity;
            $scope.sum_reserve_capacity = response.sum_reserve_capacity;
            $scope.sum_disabled_cap = response.sum_disabled_cap;
            $scope.sum_all = response.sum_all;
        });
    };

    //--------------------------------------
    
});
