using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using Excel = Microsoft.Office.Interop.Excel;

namespace Sale.WebUI.Entity
{
    public class ExcelReportClass
    {
        public static void CrteateReport<T>(IEnumerable<string> CellNames,IEnumerable<string> HeaderTitles,IEnumerable<T> Values,IEnumerable<string> ValuesFields,string LocationOutput,string FileTitle) {
            Excel.Application oXL;
            Excel._Workbook oWB;
            Excel._Worksheet oSheet;
            Excel.Range oRng;
            object misvalue = Missing.Value;

            //Start Excel and get Application object.
            oXL = new Excel.Application();
            //Get a new workbook.
            oWB = (Excel._Workbook)(oXL.Workbooks.Add(""));
            oSheet = (Excel._Worksheet)oWB.ActiveSheet;
            oWB.Title = FileTitle;
            oWB.Subject = FileTitle;

            oSheet.Cells.Clear();
            for(int i = 1; i <= CellNames.Count(); i++)
            {
                oSheet.Range[CellNames.Skip(i-1).FirstOrDefault() + "1"].Value = HeaderTitles.Skip(i-1).FirstOrDefault();
            }

            ////Format A1:D1 as bold, vertical alignment = center.
            oSheet.get_Range(CellNames.FirstOrDefault() + "1",CellNames.LastOrDefault() + "1").Font.Bold = true;
            oSheet.get_Range(CellNames.FirstOrDefault() + "1", CellNames.LastOrDefault() + "1").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

            Type t;
            string fieldName="";
            PropertyInfo prop;
            object fieldValue;
            short j = 1;
            foreach (var item in Values)
            {
                j++;
                t = item.GetType();

                for (int i = 0; i < ValuesFields.Count(); i++)
                {
                    fieldName = ValuesFields.Skip(i).FirstOrDefault();
                    prop = t.GetProperty(fieldName);
                    fieldValue = prop.GetValue(item);
                    oSheet.Range[CellNames.Skip(i).FirstOrDefault() + j].Value = fieldValue;
                }
            }

            oXL.Visible = true;
            oXL.UserControl = false;
            oRng = oSheet.get_Range(CellNames.FirstOrDefault() + "1",CellNames.LastOrDefault() + Values.Count());
            oRng.EntireColumn.AutoFit();
            //oWB.SaveAs(LocationOutput, Excel.XlFileFormat.xlWorkbookDefault, Type.Missing, Type.Missing,
            //    false, false, Excel.XlSaveAsAccessMode.xlNoChange,
            //    Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            oWB.Close();
        }
    }

    public class ExcelReader
    {
        string _path;
        Stream _stream;

        public ExcelReader(string path)
        {
            _path = path;
        }

        public ExcelReader(Stream excel)
        {
            _stream = excel;
        }

        //public IExcelDataReader getExcelReader()
        //{
        //    // ExcelDataReader works with the binary Excel file, so it needs a FileStream
        //    // to get started. This is how we avoid dependencies on ACE or Interop:
        //    FileStream stream = File.Open(_path, FileMode.Open, FileAccess.Read);

        //    // We return the interface, so that
        //    IExcelDataReader reader = null;
        //    try
        //    {
        //        if (_path.EndsWith(".xls"))
        //        {
        //            reader = ExcelReaderFactory.CreateBinaryReader(stream);
        //        }
        //        if (_path.EndsWith(".xlsx"))
        //        {
        //            reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
        //        }
        //        return reader;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //public IExcelDataReader getExcelReaderStream()
        //{
        //    // ExcelDataReader works with the binary Excel file, so it needs a FileStream
        //    // to get started. This is how we avoid dependencies on ACE or Interop:
        //    Stream stream = _stream;

        //    // We return the interface, so that
        //    IExcelDataReader reader = null;
        //    try
        //    {
        //        //if (_path.EndsWith(".xls"))
        //        //{
        //        // reader = ExcelReaderFactory.CreateBinaryReader(stream);
        //        //}
        //        //if (_path.EndsWith(".xlsx"))
        //        //{
        //        reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
        //        //}
        //        return reader;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //public IEnumerable<string> getWorksheetNames()
        //{
        //    var reader = this.getExcelReader();
        //    var workbook = reader.AsDataSet();
        //    var sheets = from DataTable sheet in workbook.Tables select sheet.TableName;
        //    return sheets;
        //}

        //public IEnumerable<DataRow> getData(string sheet, bool firstRowIsColumnNames = true)
        //{
        //    var reader = this.getExcelReaderStream();
        //    reader.IsFirstRowAsColumnNames = firstRowIsColumnNames;
        //    var workSheet = reader.AsDataSet().Tables[sheet];
        //    //var rows = from DataRow a in workSheet.Rows select a;
        //    var filteredRows = workSheet.Rows.Cast<DataRow>().Where(row => row.ItemArray.Any(field => !(field is System.DBNull)));//remove blank data row from excel table
        //    return filteredRows;
        //}
    }
}