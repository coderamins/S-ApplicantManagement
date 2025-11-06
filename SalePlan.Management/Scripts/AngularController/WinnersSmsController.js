
Dropzone.autoDiscover = false;
var app = angular.module('app', ['thatisuday.dropzone', 'angularUtils.directives.dirPagination', 'ngJalaaliFlatDatepicker', 'ui.sortable']).directive('ngFiles', ['$parse', function ($parse) {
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


app.controller('saleplanController', function ($document, $window, $scope, $http) {
    $document.on('scroll', function () {
        $scope.$apply(function () {
            $scope.pixelsScrolled = $window.scrollY;
        })
    });

    $scope.isLoading = false;
    $scope.datePattern = "^([0-9]|[۰-۹]){4}\/((0[1-9]|1[0-2])|(۰[۱-۹]|۱[۰-۲]))\/((0[1-9]|[1-2][0-9]|3[0-1])|(۰[۱-۹]|[۱-۲][۰-۹]|۳[۰-۱]))$";

    $scope.datepickerConfig = {
        allowFuture: true,
        dateFormat: 'jYYYY/jMM/jDD',
        gregorianDateFormat: 'YYYY/DD/MM',
        minDate: moment.utc('2008', 'YYYY')
    };

    var vm = this;
    vm.pageno = 1;
    vm.depositedCount = 0;
    vm.total_count = 0;
    vm.itemsPerPage = 20;
    vm.salePlanInfo = [];

    $scope.winsms = {
        winsmsstep: '2',
        pageno: vm.pageno,
        pagesize: vm.itemsPerPage
    };

    $scope.buyLimitationControl = 0;
    $scope.najiCheck = 0;
    $scope.ANNCUPDATED = 0;

    $scope.winsms.MainMessage = "با سلام احتراماً ضمن تشكر از حسن انتخاب جنابعالي از درخواست خريد" +
        "محصولات گروه  سايپا در طرح حمایت از خانواده و جوانی به اطلاع مي رساند امكان ثبت نام خودرو {CarTypeDesc} " +
        "با شرایط پیش فروش از تاريخ 1403/03/08 براي شما فراهم مي باشد.لطفاً با مراجعه به سايت فروش اينترنتي " +
        "به آدرس https://saipa.iranecar.com  جهت  واريز وجه و تكميل فرايند ثبت نام اقدام فرماييد.";


    $scope.winsms.Message = $scope.winsms.MainMessage;


    $scope.SetWellcomeMessage = function () {
        $scope.winsms.Message = ($scope.winsms.WellcomeMessage == 1 ? "جناب آقای/سرکار خانم {CustomerName}" :
            $scope.winsms.WellcomeMessage == 2 ? " سرکار خانم {CustomerName}" : "متقاضی محترم") + "\n" + $scope.winsms.MainMessage;
    }
    //-------------------------------------------  
    $scope.GetSalePlanLimitationStatus = function () {
        if ($scope.winsms.SalePlanId.length > 2)
            $(".preloader2").show();

        $http.get("/SalePlan/GetSalePlanLimitationStatus?SalePlanId=" + $scope.winsms.SalePlanId
        ).success(function (response) {
            $(".preloader2").hide();
            debugger;
            $scope.buyLimitationControl = response.Result.BUYHISTORYCONTROL;
            $scope.najiCheck = response.Result.NAJICHECK;
            $scope.ANNCUPDATED = response.Result.ANNCUPDATED;
        }
        ).error(function (err) {
            $(".preloader2").hide();
        });
    }

    //-------------------------------------------  
    $scope.GetSalePlanInfo = function () {
        $(".preloader2").show();
        $http.get("/SalePlan/GetSalePlanInfo?SalePlanId=" + $scope.winsms.SalePlanId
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
    
    vm.GetWinnersForSms = function (pageno) {
        pageno = pageno == 0 ? 1 : pageno;
        $scope.winsms.pageno = pageno;

        $(".preloader2").show();
        $http.post("/SalePlan/GetWinnersForSms", $scope.winsms
        ).success(function (response) {
            $(".preloader2").hide();
            vm.winners = response.List;
            vm.total_count = response.TotalCount;
            vm.depositedCount = response.depositedCount;

            $scope.GetSalePlanInfo();
        });
    };

    $scope.SendWinnerSms = function () {

        $.confirm({
            title: 'تایید ارسال پیامک',
            content: 'آیا از ارسال پیامک مطمئن هستید ؟',
            autoClose: 'cancelAction|10000',
            buttons: {
                changeStatus: {
                    text: 'ارسال پیامک',
                    action: function () {
                        $(".preloader2").show();
                        $http.post("/SalePlan/SendWinnersSms", $scope.winsms).then(function (response) {
                            $(".preloader2").hide();
                            debugger;
                            $scope.isLoading = false;
                            if (response.data.Result == true) {
                                $.toast({ heading: 'پیغام', text: response.data.Message, icon: 'success', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });
                            }
                            else
                                $.toast({ heading: 'پیغام', text: 'ارسال پیامک با خطا مواجه شد !', icon: 'error', hideAfter: 6000, position: { left: 650, top: 220 }, stack: false });

                        }, function (err) {
                            $(".preloader2").hide();
                        });

                    }
                },
                cancelAction: function () {
                    $(".preloader2").hide();
                    $.alert('ارسال پیامک لغو گردید !');
                }
            }
        });

    };




});
