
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


    //-----------آپلود لیست جوانی---------------
    $scope.UploadJavaniApplicantsExcel = function () {
        var fd = new FormData();
        var files = $('#fileinput')[0].files;
        if (files.length <= 0) {
            $.toast({ heading: 'پیغام', text: 'فایل انتخاب نشده است !', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
            return false;
        }

        fd.append('ExcelFile', files[0]);
        fd.append('SheetNo', $scope.SheetNo);

        $(".preloader2").show();

        $.confirm({
            title: 'برورسانی ؟',
            content: 'آیا از ادامه عملیات مطمئن هستید ؟ ؟',
            autoClose: 'cancelAction|10000',
            buttons: {
                changeStatus: {
                    text: 'تغییر وضعیت',
                    action: function () {
                        var req = $http({
                            url: "/SalePlan/UploadJavaniApplicants",
                            method: 'POST',
                            data: fd,
                            headers: { 'Content-Type': undefined },
                            transformRequest: angular.identity
                        }).then(
                            function (response) {
                                $(".preloader2").hide();
                                debugger;
                                if (response.data.result === true) {
                                    $scope.CreatedSalePlanId = response.data.SalePlanId;
                                    $.toast({ heading: 'پیغام', text: response.data.message, icon: 'success', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
                                }
                                else
                                    $.toast({ heading: 'پیغام', text: 'خطا در ثبت اطلاعات !', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });

                            }, function error(err) {
                                $(".preloader2").hide();
                                $.toast({ heading: 'پیغام', text: 'خطا در ثبت اطلاعات !', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });
                            });
                    }
                },
                cancelAction: function () {
                    $(".preloader2").hide();
                    $.alert('بارگذاری لغو گردید !');
                }
            }
        });

    };



});
