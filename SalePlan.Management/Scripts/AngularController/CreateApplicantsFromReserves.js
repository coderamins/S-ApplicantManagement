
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
    vm.carType = "";
    vm.salePlanInfo = [];
    vm.salePlans = [];
    vm.salePlanTypes = [];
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
    $scope.GetSalePlanTypes = function () {
        $(".preloader2").show();
        $http.get("/SalePlan/GetSalePlanTypes"
        ).success(function (response) {
            $(".preloader2").hide();
            debugger;
            vm.salePlanTypes = response.Result;
        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }
    $scope.GetSalePlanTypes();

    //-------------------------------------------  
    $scope.GetLatestSalePlans = function () {
        $(".preloader2").show();

        $http.get("/SalePlan/GetLatestSalePlans?saleTotalId=" + $scope.reserveApp.salePlanType
        ).success(function (response) {
            $(".preloader2").hide();
            debugger;
            vm.salePlans = response.Result;
        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }

    //-------------------------------------------  
    $scope.GetSalePlanInfo = function () {
        debugger;
        $(".preloader2").show();
        $http.get("/SalePlan/GetSalePlanReservesInfo?SalePlanId=" + $scope.reserveApp.SalePlanId + "&carType=" + $scope.reserveApp.car_type
        ).success(function (response) {
            $(".preloader2").hide();
            debugger;
            vm.salePlanInfo = response.Result;
        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }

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
                            data: $scope.reserveApp,
                            url: '/SalePlan/CreateNewSalePlanFromReserves',
                        }).then(function (response) {
                            $(".preloader2").hide();
                            debugger;
                            vm.newSalePlanId = response.data.Result;
                            $.toast({ heading: 'پیغام', text: "طرح جدید با شماره " + response.data.Result +" ایجاد شد ", icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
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
