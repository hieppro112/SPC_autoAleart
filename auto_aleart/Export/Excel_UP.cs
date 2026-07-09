using auto_aleart.Model;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using System.Threading;

namespace auto_aleart.Export
{
    public class Excel_UP
    {
        public static void Export_excel(List<data> list, DateTime date)
        {
            //DateTime date = DateTime.Now.AddDays(-1);
            using (var wb = new XLWorkbook())
            {
                var wx = wb.Worksheets.Add("Report");


                wx.Cell(1, 1).Value = "AUFNR";
                wx.Cell(1, 2).Value = "AFVC_LTXA1";
                wx.Cell(1, 3).Value = "Sdate";
                wx.Cell(1, 4).Value = "Stime";
                wx.Cell(1, 5).Value = "Edate";
                wx.Cell(1, 6).Value = "Etime";
                wx.Cell(1, 7).Value = "LNMGA";
                wx.Cell(1, 8).Value = "XMNGA";
                wx.Cell(1, 9).Value = "UPDDT";
                wx.Cell(1, 10).Value = "UPDID";
                wx.Cell(1, 11).Value = "MACNO";
                wx.Cell(1, 12).Value = "Descriptions";




                int row = 2;

                foreach (var item in list)
                {
                    wx.Cell(row, 1).Value = item.po;
                    wx.Cell(row, 2).Value = item.AFVC_LTXA1;
                    wx.Cell(row, 3).SetValue(item.Sdate);
                    wx.Cell(row, 4).Value = item.Stime;
                    wx.Cell(row, 5).Value = item.Edate;
                    wx.Cell(row, 6).Value = item.Etime;
                    wx.Cell(row, 7).Value = item.LNMGA;
                    wx.Cell(row, 8).Value = item.XMNGA;
                    wx.Cell(row, 9).Value = item.date.ToString();
                    wx.Cell(row, 10).Value = item.UPDID;
                    wx.Cell(row, 11).Value = item.MACNO;
                    //wx.Cell(row, 2).SetValue(item.date.ToString());
                    item.des = des_err(item);
                    wx.Cell(row, 12).SetValue(item.des);



                    row++;
                }

                var range = wx.Range(1,1,row -1 , 12);
                range.CreateTable("Table1");
                string name_file = $"Report-{DateTime.Now.ToString("yyyy - MM - dd")}";
                string file =
                    $@"{HelperFile.GetServoPortFromConfig("excel")}{name_file}.xlsx";

                wx.Column(1).Width = 20;
                wx.Column(2).Width = 30;
                wx.Column(3).Width = 30;
                wx.Column(4).Width = 30;
                wx.Column(5).Width = 30;
                wx.Column(6).Width = 30;
                wx.Column(7).Width = 30;
                wx.Column(8).Width = 30;
                wx.Column(9).Width = 30;
                wx.Column(10).Width = 30;
                wx.Column(11).Width = 30;
                wx.Column(12).Width = 30;

                wb.SaveAs(file);

                //xuat file json 
                string json = JsonSerializer.Serialize(list);

                File.WriteAllText(
                    $@"{HelperFile.GetServoPortFromConfig("json")}{name_file}",
                    json
                );

                //Thread.Sleep(5000);
            }
        }

        public static string des_err(data dataProduct)
        {
            string s_log = "";
            if(dataProduct.Sdate > dataProduct.Edate)
            {
                s_log += $"SDate: {dataProduct.Sdate} > EDate: {dataProduct.Edate}\n  ";
            }
            if (dataProduct.Stime > dataProduct.Etime)
            {
                s_log += $"STime: {dataProduct.Stime} > ETime: {dataProduct.Etime}\n";
            }
            return s_log;
        }
        
    }
}
