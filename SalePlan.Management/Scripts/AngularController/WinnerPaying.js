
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
    vm.Annc_car_Row = [];
    vm.winnersPaying = [];
    $scope.saleplan = {};
    vm.CarTypeDesc = [];

    //------Show Annc_Car_Row
    $scope.GetAnncCarRow = function () {
        debugger;
        if ($scope.ApplicantManagement.SalePlanId == null || $scope.ApplicantManagement.WinnerType == null) {
            $.toast({ heading: '', text: 'ابتدا فيلد هاي بالا را پر بفرماييد  ', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
        } else {
            if ($scope.ApplicantManagement.CarTypeDesc == undefined) {
                $scope.ApplicantManagement.CarTypeDesc = "";
            }
                $(".preloader2").show();
                $http.get("/SalePlan/GetAnncCarRow?salePlanId=" + $scope.ApplicantManagement.SalePlanId + "&cartypedesc=" + $scope.ApplicantManagement.CarTypeDesc).success(function (response) {
                    $(".preloader2").hide();
                    if (response == null)
                        $.toast({ heading: '', text: 'ديتاي موجود نمي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
                    else {
                        vm.Annc_car_Row = response;
                    }
                });
            }
        
    };
    //-------------show data shamis today
    $scope.ApplicantManagement.PayStartDate = moment().locale('fa').format('jYYYY/jMM/jDD');

    //-----------event button 
    $scope.UpdateData = function () {
        $(".preloader2").show();

        $http({
            url: "/saleplan/updatedata",
            method: "POST",
            data: $scope.saleplan
        }).then(function (response) {
            $(".preloader2").hide();
            if (response = 1)
                $.toast({ heading: '', text: 'عمليات با موفقيت انجام شد', icon: 'success', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
            else
                $.toast({ heading: '', text: 'متاسفانه عمليات ناموفق مي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
        });
    }

    //--------------get Car Type Desc
    $scope.GetCarTypeDesc = function () {
        if ($scope.ApplicantManagement.SalePlanId == undefined) {
            $.toast({ heading: '', text: 'لطفا فيلد كد طرح فروش را پر كنيد ! ', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
        }
        else {
            if ($scope.ApplicantManagement.WinnerType == undefined) {
                $(".preloader2").show();
                $http.get("/SalePlan/GetCarTypeDesc?salePlanId=" + $scope.ApplicantManagement.SalePlanId + "&WinnerType= 0").success(function (response) {
                    $(".preloader2").hide();
                    vm.CarTypeDesc = response;
                }, function (err) {
                    $(".preloader2").hide();
                });
            }
            else {
                $(".preloader2").show();
                $http.get("/SalePlan/GetCarTypeDesc?salePlanId=" + $scope.ApplicantManagement.SalePlanId + "&WinnerType=" + $scope.ApplicantManagement.WinnerType).success(function (response) {
                    $(".preloader2").hide();
                    vm.CarTypeDesc = response;
                }, function (err) {
                    $(".preloader2").hide();
                });
            }
        }
    };
    //end
});