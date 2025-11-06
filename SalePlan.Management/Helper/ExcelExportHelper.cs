//using Microsoft.Office.Interop.Excel;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace ApplicantManagement.Management.Helper
{
    public class ExcelExportHelper
    {
        public static string ExcelContentType
        {
            get
            { return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"; }
        }

        //private System.Data.DataTable objToDataTable(object<T> obj)
        //{
        //    System.Data.DataTable dt = new System.Data.DataTable();
        //    Mktdetails objmkt = new Mktdetails();
        //    dt.Columns.Add("Column_Name");
        //    foreach (PropertyInfo info in typeof(Mktdetails).GetProperties())
        //    {
        //        dt.Rows.Add(info.Name);
        //    }
        //    dt.AcceptChanges();
        //    return dt;
        //}

        public static System.Data.DataTable ListToDataTable<T>(List<T> data)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
            System.Data.DataTable dataTable = new System.Data.DataTable();

            for (int i = 0; i < properties.Count; i++)
            {
                PropertyDescriptor property = properties[i];
                dataTable.Columns.Add(property.Name, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType);
            }

            object[] values = new object[properties.Count];
            foreach (T item in data)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = properties[i].GetValue(item);
                }

                dataTable.Rows.Add(values);
            }
            return dataTable;
        }

        public static byte[] ExportExcel(System.Data.DataTable dataTable, string[,] columnsToTake, string heading = "", bool showSrNo = false)
        {
            if (dataTable.Rows.Count == 0)
            {
                dataTable.Rows.Add("");
            }

            byte[] result = null;
            try
            {
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                using (ExcelPackage package = new ExcelPackage())
                {
                    ExcelWorksheet workSheet = package.Workbook.Worksheets.Add(String.Format("{0}", heading));

                    int startRowFrom = 1;// String.IsNullOrEmpty(heading) ? 1 : 4;
                    //foreach (DataColumn dr in dataTable.Columns) // search whole table
                    //{
                    //    dr.ColumnName = "cde"; //change the name
                    //}
                    //dataTable.Rows[0]["RowNum"] = "تست";
                    workSheet.View.RightToLeft = true;
                    if (showSrNo)
                    {
                        DataColumn dataColumn = dataTable.Columns.Add("#", typeof(int));
                        dataColumn.SetOrdinal(0);
                        int index = 1;
                        foreach (DataRow item in dataTable.Rows)
                        {
                            item[0] = index;
                            index++;
                        }
                    }

                    int i;
                    for (i = 0; i < columnsToTake.GetLength(0); i++)
                    {
                        dataTable.Columns[columnsToTake[i, 0]].SetOrdinal(i);
                    }

                    //removed ignored columns
                    bool isExist = false;
                    i = 0;
                    for (i = dataTable.Columns.Count - 1; i >= 0; i--)
                    {
                        if (i == 0 && showSrNo)
                        {
                            continue;
                        }

                        int j;
                        for (j = 0; j < columnsToTake.GetLength(0); j++)
                        {
                            if (columnsToTake[j, 0].Equals(dataTable.Columns[i].ColumnName))
                            {
                                isExist = true;
                                break;
                            }
                        }
                        if (isExist)
                        {
                            dataTable.Columns[i].ColumnName = columnsToTake[j, 1];
                            isExist = false;
                        }
                        else
                        {
                            dataTable.Columns.Remove(dataTable.Columns[i].ColumnName);
                            workSheet.DeleteColumn(i + 1);
                        }
                        if (!columnsToTake[i, 0].Contains(dataTable.Columns[i].ColumnName))
                        {
                            workSheet.DeleteColumn(i + 1);
                        }
                        else
                        {
                            dataTable.Columns[i].ColumnName = columnsToTake[i, 1];
                        }
                    }

                    //add the content into the Excel file
                    workSheet.Cells["A" + startRowFrom].LoadFromDataTable(dataTable, true);
                    //autofit width of cells with small content
                    int columnIndex = 1;
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        ExcelRange columnCells = workSheet.Cells[workSheet.Dimension.Start.Row, columnIndex, workSheet.Dimension.End.Row, columnIndex];
                        int maxLength = columnCells.Max(cell => cell.Value == null ? 0 : cell.Value.ToString().Count());
                        if (maxLength < 150)
                        {
                            workSheet.Column(columnIndex).AutoFit();
                        }


                        columnIndex++;
                    }

                    //format header -bold, yellow on black
                    using (ExcelRange r = workSheet.Cells[startRowFrom, 1, startRowFrom, dataTable.Columns.Count])
                    {
                        r.Style.Font.Color.SetColor(System.Drawing.Color.White);
                        r.Style.Font.Bold = true;
                        r.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        r.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#1fb5ad"));
                    }

                    //format cells -add borders
                    using (ExcelRange r = workSheet.Cells[startRowFrom + 1, 1, startRowFrom + dataTable.Rows.Count, dataTable.Columns.Count])
                    {
                        r.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                        r.Style.Border.Top.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Left.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Right.Color.SetColor(System.Drawing.Color.Black);
                    }

                    //if (!String.IsNullOrEmpty(heading))
                    //{
                    //    workSheet.Cells["A1"].Value = heading;
                    //    workSheet.Cells["A1"].Style.Font.Size = 20;

                    //    workSheet.InsertColumn(1, 1);
                    //    workSheet.InsertRow(1, 1);
                    //    workSheet.Column(1).Width = 5;
                    //}

                    result = package.GetAsByteArray();
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(HttpContext.Current.Server.MapPath("/exception.txt"), ex.Message);
            }
            return result;
        }

        public static byte[] ExportExcel<T>(List<T> data, string[,] columnsToTake, string Heading = "", bool showSlno = false)
        {
            PropertyInfo[] props = typeof(T).GetProperties();
            List<PropertyInfo> propList = GetSelectedProperties(props, "", "");
            object[,] listArray = new object[data.Count + 1, propList.Count];

            //Add property name to array as the first row
            int colIdx = 0;
            foreach (var prop in propList)
            {
                DisplayAttribute dispAttr = (DisplayAttribute)Attribute.GetCustomAttribute(prop, typeof(DisplayAttribute));
                listArray[0, colIdx] = (dispAttr == null || string.IsNullOrEmpty(dispAttr.Name)) ? prop.Name : dispAttr.Name;
                colIdx++;
            }

            return ExportExcel(ListToDataTable<T>(data), columnsToTake, Heading, showSlno);
        }

        public static byte[] ExportExcel<T>(List<T> data, string Heading = "", bool showSlno = false)
        {
            var columnNames = new List<KeyValuePair<string, string>>();

            PropertyInfo[] props = typeof(T).GetProperties();
            foreach (var prop in props)
            {
                var browsable = prop.GetCustomAttribute<BrowsableAttribute>();
                if (browsable == null || browsable.Browsable)
                {
                    var displayName = prop.GetCustomAttribute<DisplayNameAttribute>();
                    columnNames.Add(new KeyValuePair<string, string>(prop.Name,
                        displayName == null ? prop.Name : displayName.DisplayName));
                }
            }

            string[,] columnsToTake = new string[columnNames.Count, columnNames.Count];
            for (int i = 0; i < columnNames.Count; i++)
            {
                columnsToTake[i, 0] = columnNames[i].Key;
                columnsToTake[i, 1] = columnNames[i].Value;
            }

            return ExportExcel(ListToDataTable<T>(data), columnsToTake, Heading, showSlno);
        }

        public static DataSet ExcelDataToDataSet(string fileName, string fileLocation, short sheetNumber)
        {
            string excelConnectionString = string.Empty;
            excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
            fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
            string fileExtension = Path.GetExtension(fileName);
            //connection String for xls file format.
            if (fileExtension == ".xls")
            {
                excelConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" +
                fileLocation + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
            }
            //connection String for xlsx file format.
            else if (fileExtension == ".xlsx")
            {
                excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
            }
            //Create Connection to Excel work book and add oledb namespace
            OleDbConnection excelConnection = new OleDbConnection(excelConnectionString);
            excelConnection.Open();
            System.Data.DataTable dt = new System.Data.DataTable();

            dt = excelConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            if (dt == null)
            {
                return null;
            }

            String[] excelSheets = new String[dt.Rows.Count];
            int t = 0;
            //excel data saves in temp file here.
            foreach (DataRow row in dt.Rows)
            {
                excelSheets[t] = row["TABLE_NAME"].ToString();
                t++;
            }
            OleDbConnection excelConnection1 = new OleDbConnection(excelConnectionString);


            string query = string.Format("Select * from [{0}]", dt.Rows[sheetNumber]["TABLE_NAME"].ToString() + "$A1:A41");
            DataSet ds = new DataSet();
            using (OleDbDataAdapter dataAdapter = new OleDbDataAdapter(query, excelConnection1))
            {
                dataAdapter.Fill(ds);
            }
            excelConnection.Close();
            return ds;
        }

        //public static string[] ExcelDataToArray(string fileLocation)
        //{
        //    Microsoft.Office.Interop.Excel.Application xlsApp = new Microsoft.Office.Interop.Excel.Application();

        //    if (xlsApp == null)
        //    {
        //        Console.WriteLine("EXCEL could not be started. Check that your office installation and project references are correct.");
        //        return null;
        //    }

        //    Workbook wb = xlsApp.Workbooks.Open(fileLocation,
        //                    0, true, 5, "", "", true, XlPlatform.xlWindows, "\t", false, false, 0, true);
        //    Sheets sheets = wb.Worksheets;
        //    Worksheet ws = (Worksheet)sheets.get_Item(1);

        //    Microsoft.Office.Interop.Excel.Range firstColumn = ws.UsedRange.Columns[1];
        //    System.Array myvalues = (System.Array)firstColumn.Cells.Value;
        //    return myvalues.OfType<object>().Select(o => o.ToString()).ToArray();
        //}

        private static List<PropertyInfo> GetSelectedProperties(PropertyInfo[] props, string include, string exclude)
        {
            List<PropertyInfo> propList = new List<PropertyInfo>();
            if (include != "") //Do include first
            {
                var includeProps = include.ToLower().Split(',').ToList();
                foreach (var item in props)
                {
                    var propName = includeProps.Where(a => a == item.Name.ToLower()).FirstOrDefault();
                    if (!string.IsNullOrEmpty(propName))
                        propList.Add(item);
                }
            }
            else if (exclude != "") //Then do exclude
            {
                var excludeProps = exclude.ToLower().Split(',');
                foreach (var item in props)
                {
                    var propName = excludeProps.Where(a => a == item.Name.ToLower()).FirstOrDefault();
                    if (string.IsNullOrEmpty(propName))
                        propList.Add(item);
                }
            }
            else //Default
            {
                propList.AddRange(props.ToList());
            }
            return propList;
        }


        //public static byte[] MultiSheetExportExcel(System.Data.DataSet dataSet, List<string[,]> columnsToTake, List<string> heading, bool showSrNo = false)
        //{
        //    byte[] result = null;
        //    try
        //    {
        //        using (ExcelPackage package = new ExcelPackage())
        //        {
        //            int startRowFrom = heading == null ? 1 : 4;
        //            int cols_ind = 0;
        //            foreach (System.Data.DataTable dataTable in dataSet.Tables)
        //            {
        //                ExcelWorksheet workSheet = package.Workbook.Worksheets.Add(String.Format("{0}", heading[cols_ind]));
        //                workSheet.View.RightToLeft = true;
        //                if (showSrNo)
        //                {
        //                    DataColumn dataColumn = dataTable.Columns.Add("#", typeof(int));
        //                    dataColumn.SetOrdinal(0);
        //                    int index = 1;
        //                    foreach (DataRow item in dataTable.Rows)
        //                    {
        //                        item[0] = index;
        //                        index++;
        //                    }
        //                }

        //                int i;
        //                for (i = 0; i < columnsToTake[cols_ind].GetLength(0); i++)
        //                {
        //                    dataTable.Columns[columnsToTake[cols_ind][i, 0]].SetOrdinal(i);
        //                }

        //                //removed ignored columns
        //                bool isExist = false;
        //                i = 0;
        //                for (i = dataTable.Columns.Count - 1; i >= 0; i--)
        //                {
        //                    if (i == 0 && showSrNo)
        //                    {
        //                        continue;
        //                    }

        //                    int j;
        //                    for (j = 0; j < columnsToTake[cols_ind].GetLength(0); j++)
        //                    {
        //                        if (columnsToTake[cols_ind][j, 0].Equals(dataTable.Columns[i].ColumnName))
        //                        {
        //                            isExist = true;
        //                            break;
        //                        }
        //                    }
        //                    if (isExist)
        //                    {
        //                        dataTable.Columns[i].ColumnName = columnsToTake[cols_ind][j, 1];
        //                        isExist = false;
        //                    }
        //                    else
        //                    {
        //                        dataTable.Columns.Remove(dataTable.Columns[i].ColumnName);
        //                        workSheet.DeleteColumn(i + 1);
        //                    }
        //                    if (!columnsToTake[i, 0].Contains(dataTable.Columns[i].ColumnName))
        //                    {
        //                        workSheet.DeleteColumn(i + 1);
        //                    }
        //                    else
        //                    {
        //                        dataTable.Columns[i].ColumnName = columnsToTake[i, 1];
        //                    }
        //                }

        //                //add the content into the Excel file
        //                workSheet.Cells["A" + startRowFrom].LoadFromDataTable(dataTable, true);
        //                //autofit width of cells with small content
        //                int columnIndex = 1;
        //                foreach (DataColumn column in dataTable.Columns)
        //                {
        //                    ExcelRange columnCells = workSheet.Cells[workSheet.Dimension.Start.Row, columnIndex, workSheet.Dimension.End.Row, columnIndex];
        //                    int maxLength = columnCells.Max(cell => cell.Value == null ? 0 : cell.Value.ToString().Count());
        //                    if (maxLength < 150)
        //                    {
        //                        workSheet.Column(columnIndex).AutoFit();
        //                    }


        //                    columnIndex++;
        //                }

        //                //format header -bold, yellow on black
        //                        using (ExcelRange r = workSheet.Cells[startRowFrom, 1, startRowFrom, dataTable.Columns.Count])
        //                {
        //                    r.Style.Font.Color.SetColor(System.Drawing.Color.White);
        //                    r.Style.Font.Bold = true;
        //                    r.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
        //                    r.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#1fb5ad"));
        //                }

        //                //format cells -add borders
        //                        using (ExcelRange r = workSheet.Cells[startRowFrom + 1, 1, startRowFrom + dataTable.Rows.Count, dataTable.Columns.Count])
        //                {
        //                    r.Style.Border.Top.Style = ExcelBorderStyle.Thin;
        //                    r.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
        //                    r.Style.Border.Left.Style = ExcelBorderStyle.Thin;
        //                    r.Style.Border.Right.Style = ExcelBorderStyle.Thin;

        //                    r.Style.Border.Top.Color.SetColor(System.Drawing.Color.Black);
        //                    r.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black);
        //                    r.Style.Border.Left.Color.SetColor(System.Drawing.Color.Black);
        //                    r.Style.Border.Right.Color.SetColor(System.Drawing.Color.Black);
        //                }

        //                if (!String.IsNullOrEmpty(heading[cols_ind]))
        //                {
        //                    workSheet.Cells["A1"].Value = heading[cols_ind];
        //                    workSheet.Cells["A1"].Style.Font.Size = 20;

        //                    workSheet.InsertColumn(1, 1);
        //                    workSheet.InsertRow(1, 1);
        //                    workSheet.Column(1).Width = 5;
        //                }

        //                cols_ind++;
        //            }

        //            result = package.GetAsByteArray();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //    }

        //    return result;
        //}

        //public ActionResult ExportToExcel()
        //{
        //    var sheetNames = new List<string>() { "sheetName1", "sheetName2" };
        //    string fileName = "Example.xlsx";

        //    DataSet ds = GetDataSetExportToExcel();

        //    XLWorkbook wbook = new XLWorkbook();

        //    for (int k = 0; k < ds.Tables.Count; k++)
        //    {
        //        DataTable dt = ds.Tables[k];
        //        IXLWorksheet Sheet = wbook.Worksheets.Add(sheetNames[k]);
        //        for (int i = 0; i < dt.Columns.Count; i++)
        //        {
        //            Sheet.Cell(1, (i + 1)).Value = dt.Columns[i].ColumnName;
        //        }
        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {
        //            for (int j = 0; j < dt.Columns.Count; j++)
        //            {
        //                Sheet.Cell((i + 2), (j + 1)).Value = dt.Rows[i][j].ToString();
        //            }
        //        }
        //    }

        //    Stream spreadsheetStream = new MemoryStream();
        //    wbook.SaveAs(spreadsheetStream);
        //    spreadsheetStream.Position = 0;

        //    return new FileStreamResult(spreadsheetStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet") { FileDownloadName = fileName };
        //}
    }
}