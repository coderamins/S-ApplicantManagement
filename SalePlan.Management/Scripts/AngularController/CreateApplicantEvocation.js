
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
    $scope.DeliverDates = [];
    vm.newSalePlanId = 0;
    vm.salePlanInfo = [];
    //-------------------------------------------  
    $scope.GetDeliverDates = function () {
        $(".preloader2").show();
        $http.get("/SalePlan/GetDeliverDates"
        ).success(function (response) {
            $(".preloader2").hide();
            $scope.DeliverDates = response;
            //setTimeout(function () {
            //    $(".chosen-priority").chosen();
            //}, 100)
        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }
    $scope.GetDeliverDates();

    //-------------------------------------------  
    $scope.GetSalePlanInfo = function () {
        $(".preloader2").show();
        $http.get("/SalePlan/GetSalePlanInfo?SalePlanId=" + vm.newSalePlanId
        ).success(function (response) {
            $(".preloader2").hide();
            debugger;
            vm.salePlanInfo = response.Result;
        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }

    //-------------------------------------------
    $scope.GetRegisteredCarTypes = function () {
        //if ($scope.applevoc.priority == null || $scope.applevoc.priority == 'undefined')
        //    return false;

        if ($scope.applevoc.callType == null || $scope.applevoc.totaltypes == null)
            return false;

        $(".preloader2").show();

        $scope.applevoc.totaltypes = $scope.applevoc.totaltypes == null ? "-1" : $scope.applevoc.totaltypes;
        $scope.applevoc.priority = $scope.applevoc.priority == null ? "-1" : $scope.applevoc.priority;
        $http.get("/SalePlan/GetRegisteredCarTypes?priority=" + $scope.applevoc.priority +
            "&javani=" + $scope.applevoc.javani +
            "&callType=" + $scope.applevoc.callType +
            "&totaltypes=" + $scope.applevoc.totaltypes
        ).success(function (response) {
            $(".preloader2").hide();
            $scope.RegisteredCarTypes = response;

            //setTimeout(function () {
            //    $(".chosen-cartypes").chosen();
            //}, 100)
        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }

    //-------------------------------------------  
    $scope.GetAnncCarRow = function () {
        console.log($scope.lotinfo.AnncRow.length);
        if ($scope.lotinfo.AnncRow.length < 5)
            return;

        $(".preloader2").show();
        $http.get("/SalePlan/GetAnncCarRow?annc_row=" + $scope.lotinfo.AnncRow
        ).success(function (response) {
            $(".preloader2").hide();
            $scope.lotinfo.AnncCarRow = response.Result.annc_car_row;
            $scope.lotinfo.CarRow = response.Result.car_row;
            $scope.lotinfo.CarTypeDesc = response.Result.car_type_name;
            debugger;
        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }

    //-------------------------------------------  
    $scope.GetSaleTotalDetails = function () {
        $(".preloader2").show();
        $http.get("/SalePlan/GetSaleTotalDetails"
        ).success(function (response) {
            $(".preloader2").hide();
            $scope.saleTotalDetails = response;
            debugger;

            //setTimeout(function () {
            //    $(".chosen-totaltypes").chosen();
            //}, 100)
        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }
    $scope.GetSaleTotalDetails();

    $scope.ClearForm = function () {
        vm.newSalePlanId = 0;
    }
    //-----------------------------------------
    $scope.CreateNewSalePlan = function () {

        $.confirm({
            title: 'ایجاد لیست منتخبین',
            content: 'آیا از ادامه عملیات مطمئن هستید ؟',
            autoClose: 'cancelAction|15000',
            buttons: {
                changeStatus: {
                    text: 'ایجاد طرح جدید',
                    action: function () {
                        $(".preloader2").show();
                        $http({
                            method: 'POST',
                            data: $scope.applevoc,
                            url: '/SalePlan/InsertSelectedApplicants',
                        }).then(function (response) {
                            $(".preloader2").hide();
                            vm.newSalePlanId = response.data.newSalePlanId;
                            $.toast({ heading: 'پیغام', text: response.data.Message, icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
                            $scope.GetSalePlanInfo();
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

   

});
