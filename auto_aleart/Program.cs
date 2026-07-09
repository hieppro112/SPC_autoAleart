using auto_aleart.Export;
using auto_aleart.Model;
using auto_aleart.SQL;
using ClosedXML;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace auto_aleart
{
    class Program
    {
        private static List<data> Ldata = new List<data>();
        Excel_UP excel = new Excel_UP();
        SQL_data sql = new SQL_data();
        //private static DateTime date = DateTime.Now.AddDays(-1);
        private static DateTime date = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1);

        static void Main(string[] args)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Program auto aleart list GATE  ERR!! Please, no close !!!",ConsoleColor.Red);
            Console.ForegroundColor = oldColor;
            runtime(date);
            //runReport();
            Console.ReadLine();
        }

        private static void runtime(DateTime dateFile)
        {
            while (true)
            {
                DateTime now = DateTime.Now;

                DateTime nextRun = new DateTime(
                    now.Year,
                    now.Month,
                    now.Day,
                    7,30,0
                    );

                if(now >= nextRun)
                {
                    string flagFile =
                    //$@"C:\Users\KVH_IT_Mem_Hiep\MISUMI Group Inc\IT Program - 20. GateErrorAlert\Json\Report-{date.ToString("yyyy-MM-dd")}.json";
                     $@"{HelperFile.GetServoPortFromConfig("json")}Report-{DateTime.Now.ToString("yyyy - MM - dd")}.json";
                    if (!File.Exists(flagFile))
                    {
                        runReport();
                    }
                    nextRun = nextRun.AddDays(1);

                }

                Console.WriteLine("Next time run 7 AM  everyday: " + (nextRun - now).ToString());
                //Thread.Sleep(nextRun - now);
                Thread.Sleep(1 * 60 * 60 * 1000);

            }
        }

        private static void runReport()
        {
            Ldata = SQL_data.GetdataErr(date);
            Console.WriteLine(Ldata.Count);
            if (Ldata.Count > 0)
            {
                Excel_UP.Export_excel(Ldata, date);
            }
        }

        
    }
}
