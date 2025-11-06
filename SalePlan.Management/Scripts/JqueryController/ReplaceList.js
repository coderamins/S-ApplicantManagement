$(document).ready(function () {
});

function Exportexcel() {
    var SalePlanId = $("#SalePlanId").val();
    var SaleVersion = $("#SaleVersion").val();
    if (SalePlanId == "" || SalePlanId == null)
        alert(" طرح پيش فروش الزامی می باشد !");
    else if (SaleVersion == "" || SaleVersion == null)
        alert("نام جدول الزامی می باشد");

    else {
        $("#btn_Excel").attr("disabled", "disabled").text("در حال بارگذاري اكسل...");
        $.ajax({
            type: "GET",
            contentType: "application/json;charset=utf-8",
            url: "/SalePlan/ExportToExcel?SaleplanId="+SalePlanId+"&SaleVersion="+SaleVersion,
            success: function (response) {
                var blob = new Blob([response], { type: 'application/ms-excel' });
                var downloadUrl = URL.createObjectURL(blob);
                var a = document.createElement("a");
                a.href = downloadUrl;
                a.download = "ReportFile.xls";
                document.body.appendChild(a);
                a.click();
                $('#btn_Excel').attr("disabled", false).text("خروجی اکسل");
            },
            error: function (jqXHR, textStatus, errorThrown) {
                console.log(textStatus, errorThrown);
            }
        });
        return false;
         }
}