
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


app.controller('SaleFormController', function ($scope, $http) {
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
    vm.Detailsaleplan = "false";



    //--------check saleplan befor enroll ---------------

    $scope.CheckSaleplan = function () {
       
        if ($scope.ApplicantManagement.SALEPLAN_ID == null) {
            $.toast({ heading: '', text: 'لطفا كد طرح فروش را وارد كنيد  ', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
        } else {
            $(".preloader2").show();
            $http.get("/SaleForm/CheckSaleplan?salePlanId=" + $scope.ApplicantManagement.SALEPLAN_ID).success(function (response) {
                $(".preloader2").hide();

                vm.saleplan_details = response;
            });
        }
    };

    //-------------- show type saleplan --------

    $scope.TypeSaleplan = function () {
        
        $(".preloader2").show();
        $http.get("/SaleForm/TypeSaleplan").success(function (response) {
            $(".preloader2").hide();
            if (response != null) {
                $scope.TYPE_CODE = response;
            }
            else
                $.toast({ heading: '', text: 'اطلاعات نوع طرح موجود نمي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
        });
    };

    //---------------button save--------------

    $scope.EnrollSaleplan = function () {

        $(".preloader2").show();

        if ($scope.ApplicantManagement.TYPE_CODE == "فروش فوق العاده ")
            $scope.ApplicantManagement.TYPE_CODE = "1";

        if ($scope.ApplicantManagement.TYPE_CODE == "پيش فروش ")
            $scope.ApplicantManagement.TYPE_CODE = "2";

        if ($scope.ApplicantManagement.TYPE_CODE == "پيش فروش مشارکت در توليد ")
            $scope.ApplicantManagement.TYPE_CODE = "3";
        

        $http({
            url: "/SaleForm/EnrollSaleplan",
            method: "POST",
            data: $scope.saleplan
        }).then(function (response) {
            $(".preloader2").hide();
            if (response = 1)
                $.toast({ heading: '', text: 'عمليات با موفقيت انجام شد', icon: 'success', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
            else
                $.toast({ heading: '', text: 'متاسفانه عمليات ناموفق مي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
        });
    };

    //---------------button Update--------------

    $scope.UpdateSalePlan = function () {

        $(".preloader2").show();

        $http({
            url: "/SaleForm/UpdateSalePlan",
            method: "POST",
            data: $scope.saleplan
        }).then(function (response) {
            $(".preloader2").hide();
            if (response = 1)
                $.toast({ heading: '', text: 'عمليات با موفقيت انجام شد', icon: 'success', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
            else
                $.toast({ heading: '', text: 'متاسفانه عمليات ناموفق مي باشد', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
        });
    };
});