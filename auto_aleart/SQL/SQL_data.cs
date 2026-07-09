using auto_aleart.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace auto_aleart.SQL
{
    public class SQL_data
    {
        public static string connectionString { get; } = "Data Source=192.168.122.2;Initial Catalog=MANUFASPCPD;User ID=kuser;Password=SPC123@";

        //lay danh sach err
        public static string query_getData_err { get; } = @"
            SELECT*
            FROM MANUFASPCPD.dbo.MANUFA_F_PD_DT_JDAY
            WHERE
            (
                SDATE<> 0
                AND EDATE <> 0
                AND STIME <> 0
                AND ETIME <> 0
                AND UPDDT >= @Datest
	            AND UPDDT <  @DateEN
            )
            AND
            (
                TRY_CONVERT(date, CAST(SDATE AS varchar(8)), 112) IS NULL
                OR
                TRY_CONVERT(date, CAST(EDATE AS varchar(8)), 112) IS NULL
                OR
                TRY_CONVERT
                (
                    time,
                    STUFF(STUFF(RIGHT('000000' + CAST(STIME AS varchar(6)),6),3,0,':'),6,0,':')
                ) IS NULL

                OR

                TRY_CONVERT
                (
                    time,
                    STUFF(STUFF(RIGHT('000000' + CAST(ETIME AS varchar(6)),6),3,0,':'),6,0,':')
                ) IS NULL

                OR

                TRY_CONVERT
                (
                    datetime,
                    CAST(SDATE AS varchar(8))
                    + ' ' +
                    STUFF(STUFF(RIGHT('000000' + CAST(STIME AS varchar(6)),6),3,0,':'),6,0,':')
                )
                >
                TRY_CONVERT
                (
                    datetime,
                    CAST(EDATE AS varchar(8))
                    + ' ' +
                    STUFF(STUFF(RIGHT('000000' + CAST(ETIME AS varchar(6)),6),3,0,':'),6,0,':')
                )
            )
            Order by UPDDT DESC;";
            public static List<data> GetdataErr(DateTime date)
            {
                List<data> LdataErr = new List<data>();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query_getData_err, conn))
                    {
                        cmd.Parameters.AddWithValue("@Datest", date.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@DateEN", DateTime.Now.ToString("yyyy-MM-dd"));


                    using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int.TryParse(reader["SDATE"].ToString(), out int sd);
                                int.TryParse(reader["EDATE"].ToString(), out int ed);
                                int.TryParse(reader["STIME"].ToString(), out int st);
                                int.TryParse(reader["ETIME"].ToString(), out int et);

                            LdataErr.Add(new data
                                {
                                    po = reader["AUFNR"].ToString(),
                                    date = reader["UPDDT"].ToString(),
                                    Sdate = sd,
                                    Edate =ed,
                                    Stime =st,
                                    Etime = et,
                                    des=des_err(sd,ed,st,et),
                                    AFVC_LTXA1 = reader["AFVC_LTXA1"].ToString(),
                                    LNMGA = reader["LNMGA"].ToString(),
                                    XMNGA = reader["XMNGA"].ToString(),
                                    MACNO= reader["MACNO"].ToString(),
                                    UPDID = reader["UPDID"].ToString(),
                            });
                            }
                        }
                    }
                }

                return LdataErr;
            }

        public static string des_err(int Sdate,int Edate,int Stime, int Etime)
        {
            string s_log = "";
            if (Sdate > Edate)
            {
                s_log += $"Kiem tra SDate: {Sdate} và EDate: {Edate}\n";
            }
            if (Stime > Etime)
            {
                s_log += $"Kiem tra SDate: {Stime} và EDate: {Etime}\n";
            }

            return s_log;
        }
    }
}
