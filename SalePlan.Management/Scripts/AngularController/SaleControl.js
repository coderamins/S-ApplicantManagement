
Dropzone.autoDiscover = false;
var app = angular.module('app', ['thatisuday.dropzone', 'angularUtils.directives.dirPagination', 'ui.sortable', 'ngJalaaliFlatDatepicker']).directive('ngFiles', ['$parse', function ($parse) {
    function fn_link(scope, element, attrs) {
        var onChange = $parse(attrs.ngFiles);
        element.on('change', function (event) {
            onChange(scope, { $files: event.target.files });
        });
    };
    return {
        link: fn_link
    }
}]);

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

app.directive('dropZone', function () {
    return function (scope, element, attrs) {
        element.dropzone({
            url: "/desiredupload",
            maxFilesize: 100,
            paramName: "uploadfile",
            maxThumbnailFilesize: 200,
            init: function () {
                this.on("addedfile", function (file) {
                    alert("Added file.");
                });
            }
        });
    }
});

app.config(function (dropzoneOpsProvider) {
    dropzoneOpsProvider.setOptions({
        //acceptedFiles: 'video/mpeg, video/avi, video/mp4',
        addRemoveLinks: true,
        dictDefaultMessage: 'افزودن تصویر',
        dictRemoveFile: 'حذف تصویر',
        dictResponseError: 'فرمت تصویر نامعتبر است !'
    });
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

app.directive('textarea', function ($parse) {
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

app.directive('chosen', function () {
    var linker = function (scope, element, attrs) {
        var model = attrs['ngModel'];

        scope.$watch('Facilities', function () {
            element.trigger('liszt:updated');
        });
        scope.$watch('Facilities', function () {
            element.trigger('liszt:updated');
        });

        /* Added this in so that you could preselect items */
        scope.$watch(model, function () {
            element.trigger("liszt:updated");
        });

        element.chosen();
    };

    return {
        restrict: 'A',
        link: linker
    }
})




app.controller('saleplanController', function ($scope, $http) {
    $scope.isLoading = false;
    $scope.datePattern = "^([0-9]|[۰-۹]){4}\/((0[1-9]|1[0-2])|(۰[۱-۹]|۱[۰-۲]))\/((0[1-9]|[1-2][0-9]|3[0-1])|(۰[۱-۹]|[۱-۲][۰-۹]|۳[۰-۱]))$";

    $scope.datepickerConfig = {
        allowFuture: true,
        dateFormat: 'jYYYY/jMM/jDD',
        gregorianDateFormat: 'YYYY/DD/MM',
        minDate: moment.utc('2008', 'YYYY')
    };
    var year = getShamsiDate()[0]; //new Date().getFullYear();
    var range = [];
    range.push(year);
    for (var i = 1; i < 20; i++) {
        range.push(year - i);
    }
    $scope.years = range;
    var vm = this;
    vm.annc_row = [];
    vm.annc_car_row = [];

    vm.crcl_row = [];
    vm.winnersPaying = [];
    $scope.saleplan = {};
    vm.CarTypeDesc = [];
    vm.total_count = 0;
    vm.car_type_desc = "";
    vm.winStageNoLottryList = [];

    //------Show Annc_Row
    //$scope.GetAnnRow = function () {

    //    if ($scope.ApplicantManagement.SalePlanId == null) {
    //        $.toast({ heading: '', text: 'ابتدا فيلد طرح فروش را پر بفرماييد  ', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
    //    } else {

    //        $(".preloader2").show();
    //        $http.get("/SaleForm/GetAnnRow?salePlanId=" + $scope.ApplicantManagement.SalePlanId).success(function (response) {
    //            $(".preloader2").hide();
    //            if (response == null)
    //                $.toast({ heading: '', text: 'ديتاي موجود نمي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
    //            else {
    //                vm.annc_row = response;
    //                vm.annc_car_row = [];
    //                vm.crcl_row = [];
    //            }
    //        });
    //    }

    //};
    //------Show Annc_Car_Row
    //$scope.GetAnnCarRow = function () {


    //    if ($scope.ApplicantManagement.SalePlanId == null) {
    //        $.toast({ heading: '', text: 'ابتدا فيلد طرح فروش را پر بفرماييد  ', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
    //    } else {

    //        $(".preloader2").show();
    //        $http.get("/SaleForm/GetAnnCarRow?salePlanId=" + $scope.ApplicantManagement.SalePlanId + "&annc_row=" + $scope.ApplicantManagement.annc_row).success(function (response) {
    //            $(".preloader2").hide();
    //            if (response == null)
    //                $.toast({ heading: '', text: 'ديتاي موجود نمي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
    //            else {
    //                vm.annc_car_row = response;
    //                vm.crcl_row = [];
                    
    //            }
    //        });
    //    }

    //};
    //------Show Crcl_row
    //$scope.GetCrclRow = function () {


    //    if ($scope.ApplicantManagement.SalePlanId == null) {
    //        $.toast({ heading: '', text: 'ابتدا فيلد طرح فروش را پر بفرماييد  ', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
    //    } else {

    //        $(".preloader2").show();
    //        $http.get("/SaleForm/GetCrclRow?annc_row=" + $scope.ApplicantManagement.annc_row + "&annc_car_row=" + $scope.ApplicantManagement.annc_car_row).success(function (response) {
    //            $(".preloader2").hide();
    //            if (response == null)
    //                $.toast({ heading: '', text: 'ديتاي موجود نمي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
    //            else {
    //                vm.crcl_row = response;
    //            }
    //        });
    //    }

    //};
    //------Show car_type_desc
    //$scope.GetTypeDesc = function () {
    //    if ($scope.ApplicantManagement.SalePlanId == null) {
    //        $.toast({ heading: '', text: 'ابتدا فيلد طرح فروش را پر بفرماييد  ', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
    //    } else {

    //        $(".preloader2").show();
    //        $http.get("/SaleForm/GetTypeDesc?annc_row=" + $scope.ApplicantManagement.annc_row + "&annc_car_row=" + $scope.ApplicantManagement.annc_car_row).success(function (response) {
              
    //            $(".preloader2").hide();
    //            if (response == null)
    //                $.toast({ heading: '', text: 'ديتاي موجود نمي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
    //            else {
    //                vm.car_type_desc = response;
    //            }
    //        });
    //    }

    //};
    //------Button for show table stage_winner exists lottoryWinner

    $scope.GetStageNoLottry = function () {
        if ($scope.ApplicantManagement.SalePlanId == null) {
            $.toast({ heading: '', text: 'ابتدا فيلد طرح فروش را پر بفرماييد  ', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
        } else {

            $(".preloader2").show();
            $http.get("/SaleForm/GetStageNoLottry?salePlanId=" + $scope.ApplicantManagement.SalePlanId).success(function (response) {
                $(".preloader2").hide();
                if (response == null)
                    $.toast({ heading: '', text: 'ديتاي موجود نمي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
                else {
                    vm.winStageNoLottryList = response.List;
                    vm.total_count = response.Total_Count;
                    vm.winLottryNoStageList = [];
                    vm.winDealerCrmNoLottryList = [];
                    if (vm.total_count == 0)
                        $.toast({ heading: '', text: 'رکوردی یافت نشد', icon: 'error', hideAfter: 8000, position: { right: 50, top: 50 }, stack: false });

                }
            });
        }
    };
    //------Button for show table  lottoryWinner exists stage_winner

    $scope.GetLottryNoStage = function () {
        if ($scope.ApplicantManagement.SalePlanId == null) {
            $.toast({ heading: '', text: 'ابتدا فيلد طرح فروش را پر بفرماييد  ', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
        } else {

            $(".preloader2").show();
            $http.get("/SaleForm/GetLottryNoStage?salePlanId=" + $scope.ApplicantManagement.SalePlanId).success(function (response) {
                $(".preloader2").hide();
                if (response == null)
                    $.toast({ heading: '', text: 'ديتاي موجود نمي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
                else {
                    vm.winLottryNoStageList = response.List;
                    vm.total_count = response.Total_Count;
                    vm.winStageNoLottryList = [];
                    vm.winDealerCrmNoLottryList = [];
                    if (vm.total_count == 0)
                        $.toast({ heading: '', text: 'رکوردی یافت نشد', icon: 'error', hideAfter: 8000, position: { right: 50, top: 50 }, stack: false });

                }
            });
        }
    };



    //------Button for show table Dealer_crm exists lottoryWinner

    $scope.GetDealerCrmNoLottry = function () {
        if ($scope.ApplicantManagement.SalePlanId == null) {
            $.toast({ heading: '', text: 'ابتدا فيلد طرح فروش را پر بفرماييد  ', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
        } else {

            $(".preloader2").show();
            $http.get("/SaleForm/GetDealerCrmNoLottry?salePlanId=" + $scope.ApplicantManagement.SalePlanId).success(function (response) {
                $(".preloader2").hide();
                if (response == null)
                    $.toast({ heading: '', text: 'ديتاي موجود نمي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
                else {
                    debugger;
                    vm.winDealerCrmNoLottryList = response.List;
                    vm.total_count = response.Total_Count;
                    vm.winLottryNoStageList=[];
                    vm.winStageNoLottryList = [];
                    if (vm.total_count == 0)
                        $.toast({ heading: '', text: 'رکوردی یافت نشد', icon: 'error', hideAfter: 8000, position: { right: 50, top: 50 }, stack: false });

                }
            });
        }
    };


});