
Dropzone.autoDiscover = false;
var app = angular.module('app', ['thatisuday.dropzone', 'angularUtils.directives.dirPagination', 'ui.sortable']).directive('ngFiles', ['$parse', function ($parse) {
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

    var year = getShamsiDate()[0]; //new Date().getFullYear();
    var range = [];
    range.push(year);
    for (var i = 1; i < 20; i++) {
        range.push(year - i);
    }
    $scope.years = range;


    var vm = this;
    vm.pageno = 1;
    vm.total_count = 0;
    vm.itemsPerPage = 2000;

    $scope.Car_Types = [];


    //-------------------------------------------  
    $scope.FetchCarTypes = function () {
        console.log($scope.lotinfo.SalePlanId.length);
        if ($scope.lotinfo.SalePlanId.length < 3)
            return;

        $scope.AnncCarRows = null;
        $scope.lotinfo.CarRow = null;
        $scope.lotinfo.CarTypeDesc = null;
        $scope.lotinfo.CrclRow = null;
        $scope.lotinfo.AnncRow = null;

        $http.get("/SalePlan/GetSalePlanCarTypes?SalePlanId=" + $scope.lotinfo.SalePlanId
        ).success(function (response) {
            $(".preloader2").hide();
            $scope.Car_Types = response.Result;
            debugger;
        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }

    //-------------------------------------------  
    $scope.GetCarTypeName = function () {
        $http.get("/SalePlan/GetCarTypeName?annc_row=" + $scope.lotinfo.AnncRow + "&annc_car_row=" + $scope.lotinfo.AnncCarRow
        ).success(function (response) {
            $(".preloader2").hide();
            $scope.lotinfo.CarTypeDesc = response.Result.car_type_name;
            $scope.lotinfo.CarRow = response.Result.car_row;
            debugger;
        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }

    //-------------------------------------------
    $scope.GetAnncCarRow = function () {
        console.log($scope.lotinfo.AnncRow.length);
        if ($scope.lotinfo.AnncRow.length < 4)
            return;

        $scope.lotinfo.CrclRow = null;

        $http.get("/SalePlan/GetAnncCarRow?annc_row=" + $scope.lotinfo.AnncRow
        ).success(function (response) {
            debugger;
            $(".preloader2").hide();
            $scope.AnncCarRows = response.Result;
            $scope.lotinfo.CarRow = response.Result.car_row;
            $scope.lotinfo.CarTypeDesc = response.Result.car_type_name;

        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }

    //-------------------------------------------  
    $scope.GetCRCLRow = function () {
        $http.get("/SalePlan/GetCRCLRow?annc_row=" + $scope.lotinfo.AnncRow + "&annc_car_row=" + $scope.lotinfo.AnncCarRow
        ).success(function (response) {
            $(".preloader2").hide();
            debugger;
            $scope.lotinfo.CrclRow = (response.Result == null || response.Result.crcl_row == null) ?
                $.toString($scope.lotinfo.AnncRow) + $.toString($scope.lotinfo.AnncCarRow) :
                response.Result.crcl_row;
        }
        ).error(function (err) {
            $scope.lotinfo.CrclRow = ($scope.lotinfo.AnncRow==null || $scope.lotinfo.AnncCarRow==null) ? "" : $scope.lotinfo.AnncRow + $scope.lotinfo.AnncCarRow;
            $(".preloader2").hide();
        });
    }

    //-----------------------------------------
    $scope.UpdateLotteryWinInfo = function () {
        $scope.lotinfo.CommitStatus = 1;
        debugger;
        if ($scope.lotinfo.CrclRow == null && $scope.lotinfo==2) {
            $.toast({ heading: 'خطا', text: 'شماره بخشنامه الزامی می باشد !', icon: 'error', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
            return;
        }

        $.confirm({
            title: 'برورسانی ؟',
            content: 'آیا از بروزرسانی مطمئن هستید ؟',
            autoClose: 'cancelAction|15000',
            buttons: {
                changeStatus: {
                    text: 'تغییر وضعیت',
                    action: function () {
                        $(".preloader2").show();
                        $http({
                            method: 'POST',
                            data: $scope.lotinfo,
                            url: '/SalePlan/UpdateLotteryWinInfo',
                        }).then(function (response) {
                            $(".preloader2").hide();
                            debugger;
                            $.toast({ heading: 'پیغام', text: response.data.Message, icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
                            //if (response.data.Result == true) {
                            //    $.confirm({
                            //        title: 'تایید برورسانی',
                            //        content: response.data.Message,
                            //        autoClose: 'cancelAction|15000',
                            //        buttons: {
                            //            changeStatus: {
                            //                text: 'بله',
                            //                action: function () {
                            //                    $scope.lotinfo.CommitStatus = 2;
                            //                    $scope.FinalUpdating($scope.lotinfo);
                            //                }
                            //            },
                            //            cancelAction: function () {
                            //                $scope.lotinfo.CommitStatus = 3;
                            //                $scope.FinalUpdating($scope.lotinfo);
                            //                $(".preloader2").hide();
                            //                $.alert('بروزرسانی لغو گردید !');
                            //            }
                            //        }
                            //    });
                            //}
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

        $(".preloader2").show();

    };


    //------------------
    $scope.FinalUpdating = function (model) {
        $(".preloader2").show();
        $http({
            method: 'POST',
            data: $scope.lotinfo,
            url: '/SalePlan/UpdateLotteryWinInfo',
        }).then(function (response) {
            $(".preloader2").hide();
            if (response.data.Result == true) {
                $.toast({
                    heading: 'پیغام', text: response.data.Message
                    , icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false
                });
            }
            else
                $.toast({ heading: 'خطا', text: 'خطا در انجام درخواست !', icon: 'error', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });

        }, function (error) {
            $(".preloader2").hide();
            $.toast({ heading: 'خطا', text: 'خطا در انجام درخواست !', icon: 'error', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
        });
    }
});
