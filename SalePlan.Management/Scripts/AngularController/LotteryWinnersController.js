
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
    vm.GetLotteryWinners = [];
    vm.pageno = 1;
    vm.total_count = 0;
    vm.itemsPerPage = 2000000000;

    $scope.buyLimitationControl = 0;
    $scope.najiCheck = 0;
    $scope.ANNCUPDATED = 0;

    //-------------------------------------------  
    $scope.GetSalePlanLimitationStatus = function () {
        $scope.SheetTitle = "منتخبین یکپارچه طرح " + $scope.SalePlanId

        if ($scope.SalePlanId.length > 2)
            $(".preloader2").show();

        $http.get("/SalePlan/GetSalePlanLimitationStatus?SalePlanId=" + $scope.SalePlanId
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
    vm.GetLotteryWinners = function (pageno) {
        if ($scope.SalePlanId == '' || $scope.CapacityType == '')
            return false;

        $(".preloader2").show();
        $http.get("/SalePlan/GetLotteryWinners?SalePlanId=" + $scope.SalePlanId
            + "&WinnerType=" + $scope.WinnerType).success(function (response) {
                $(".preloader2").hide();
                vm.LotteryWinners = response.List;
                vm.total_count = response.TotalCount;
            }
            ).error(function (err) { $(".preloader2").hide(); });
    };

    vm.RegisterLotteryWinners = function (pageno) {
        if ($scope.SalePlanId == '' || $scope.CapacityType == '')
            return false;

        $(".preloader2").show();
        $http.post("/SalePlan/RegisterLotteryWinners", $scope.SalePlan).success(function (response) {
            $(".preloader2").hide();
        }
        ).error(function (err) { $(".preloader2").hide(); });
    };




});
