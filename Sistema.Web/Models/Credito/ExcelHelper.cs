using System;
using System.Collections.Generic;
using System.IO;
using OfficeOpenXml;

namespace Sistema.Web.Models.Credito
{
    public class ExcelHelper
    {
        public static string CreateExcelFromList<T>(List<T> dataList, List<string> headers)
        {
            string sWebRootFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tempExcel");
            if (!Directory.Exists(sWebRootFolder))
            {
                Directory.CreateDirectory(sWebRootFolder);
            }
           // string sFileName = $@"tempExcel_{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
           // string sFileName = $@"RecordatorioDeuda_{DateTime.Now.ToString("yyyy-MM-dd")}.xlsx";
            string sFileName = $@"RecordatorioDeuda_{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
            var path = Path.Combine(sWebRootFolder, sFileName);
            FileInfo file = new FileInfo(path);
            if (file.Exists)
            {
                file.Delete();
                file = new FileInfo(path);
            }

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // Crear hoja
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("sheet1");
               // worksheet = package.Workbook.Worksheets.Add("Example");
                worksheet.Cells.LoadFromCollection(dataList, true);
                // Campo de encabezado
                for (int i = 0; i < headers.Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                    //worksheet.Cells["A1:D1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.LightTrellis;
                    //worksheet.Cells["A1:D1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightSeaGreen);
                    //var allCells = worksheet.Cells["A1:D1"];
                    //var cellFont = allCells.Style.Font;

                  
                   // string index = "A1:D1";
                    worksheet.Cells[1, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                }
              
                package.Save();
            }


            return path;
        }

    }
}
