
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

app.directive("limitTo", [function () {
    return {
        restrict: "A",
        link: function (scope, elem, attrs) {
            var limit = parseInt(attrs.limitTo);
            angular.element(elem).on("keypress", function (e) {
                if (this.value.length == limit) e.preventDefault();
            });
        }
    }
}]);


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


//app.directive('minlengthDirective ', function () {
//    return {
//        restrict: 'A',
//        require: '?ngModel',
//        link: function (scope, elm, attr, ctrl) {
//            if (!ctrl) return;

//            var minlength = attr.minlength || $parse(attr.ngMinlength)(scope);
//            var minlengthParsed = parseLength(minlength) || -1;

//            attr.$observe('minlength', function (value) {
//                if (minlength !== value) {
//                    minlengthParsed = parseLength(value) || -1;
//                    minlength = value;
//                    ctrl.$validate();
//                }

//            });
//            ctrl.$validators.minlength = function (modelValue, viewValue) {
//                return ctrl.$isEmpty(viewValue) || viewValue.length >= minlengthParsed;
//            };
//        }
//    };
//});



app.controller('SaleFormController', function ($scope, $http) {
    $scope.isLoading = false;
    
    var year = getShamsiDate()[0]; //new Date().getFullYear();
    var range = [];
    range.push(year);
    for (var i = 1; i < 20; i++) {
        range.push(year - i);
    }
    $scope.years = range;


    var valueEnd = document.getElementById("value-end");

    valueEnd.addEventListener("keydown", function (e) {
        if (e.keyCode === 13) {
            $scope.PostComplaintsCustomer();
        }
    });


    $scope.PostComplaintsCustomer = function () {
        var formData = new FormData();
        var file_data = $('input[type = file]')[0].files; // for multiple files
        for (var i = 0; i < file_data.length; i++) {
            formData.append("Attached_Files", file_data[i]);
        }
        formData.append("NationalID", $scope.comp.NationalID);
        formData.append("FullName", $scope.comp.FullName);
        formData.append("CellPhone", $scope.comp.CellPhone);
        formData.append("Tel", $scope.comp.Tel);
        formData.append("ProvinceCode", $scope.comp.ProvinceCode);
        formData.append("CityCode", $scope.comp.CityCode);
        formData.append("FullAddress", $scope.comp.FullAddress);
        formData.append("Kilometer", $scope.comp.Kilometer);
        formData.append("Plaque", $scope.comp.Plaque);
        formData.append("ChassisID", $scope.comp.ChassisID);
        formData.append("Description", $scope.comp.Description);
        var req = $http({
            url: "/SaleForm/PostComplaintsCustomer",
            method: 'POST',
            data: formData,
            headers: { 'Content-Type': undefined },
            transformRequest: angular.identity
        }).then(
            function (response) {
                if (response.data != null)
                    $.toast({
                        heading: '', text: "شکایت با موفقیت ثبت شد. شماره پیگیری = " + response.data + "", icon: 'success', hideAfter: 60000, position: { right: 50, top: 50 }, stack: false
                    });
                else
                    $.toast({ heading: '', text: 'خطا در ثبت شکایت رخ داده است !', icon: 'error', hideAfter: 6000, position: { right: 50, top: 50 }, stack: false });

            }, function error(err) {
            });

    };

    $scope.ProvincList = [];
    $scope.GetProvinceCode = function () {
        $http({
            url: "/SaleForm/GetProvince",
            method: "Get"
        }).then(function (response) {
            console.log(response);
            if (response.data != null) {
                $scope.ProvincList = response.data;
            }
        }, function (err) {
            console.log(err);
        });
    };
    $scope.GetProvinceCode();


    $scope.CityCodeList = [];
    $scope.GetCityCode = function () {
        $http.get("/SaleForm/GetCity?Province=" + $scope.comp.ProvinceCode).then(function (response) {
            if (response.data != null) {
                $scope.CityCodeList = response.data;
            }
        }, function (err) {
            console.log(err);
        });
    };
});

