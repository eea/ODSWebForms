using System;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Configuration;


namespace ODSForms.Objects
{
    /// <summary>
    /// Stores an info message in the data base.
    /// It requires an LOGLEVEL setting in the webconfig (the lower the more restritive)
    /// 0-Silence mode
    /// 1-Panic mode
    /// 2-Critical mode
    /// 3-Error mode
    /// 4-Waning mode
    /// 5-Info mode
    /// 6-Debug mode
    /// </summary>
    public static class Log
    {

        private static int getLevel()
        {

            if (WebConfigurationManager.AppSettings.AllKeys.Contains("LOGLEVEL"))
            {
                return Int32.Parse(WebConfigurationManager.AppSettings["LOGLEVEL"]);
            }
            else
            {
                return 3; //By default, just errors
            }

        }
        /// <summary>
        /// Stores trace messages in the data base
        /// </summary>
        /// <param name="pMessage">Error to store</param>
        public static void debug(String pMessage)
        {
            if (getLevel() <= 6) write("DEBUG", pMessage);

        }
        /// <summary>
        /// Stores info in the data base
        /// </summary>
        /// <param name="pMessage">Info to store</param>
        public static void info(String pMessage)
        {
            if (Int32.Parse(WebConfigurationManager.AppSettings["LOGLEVEL"]) <= 5) write("INFO", pMessage);

        }
        /// <summary>
        /// Stores a warning in the data base
        /// </summary>
        /// <param name="pMessage">Warning to store</param>
        public static void warning(String pMessage)
        {
            if (Int32.Parse(WebConfigurationManager.AppSettings["LOGLEVEL"]) <= 4) write("WARNING", pMessage);

        }
        /// <summary>
        /// Stores an error in the data base
        /// </summary>
        /// <param name="pMessage">Error to store</param>
        public static void error(String pMessage)
        {
            if (Int32.Parse(WebConfigurationManager.AppSettings["LOGLEVEL"]) <= 3) write("ERROR", pMessage);

        }
        /// <summary>
        /// Stores a critical error in the data base
        /// </summary>
        /// <param name="pMessage">Error to store</param>
        public static void critical(String pMessage)
        {
            if (Int32.Parse(WebConfigurationManager.AppSettings["LOGLEVEL"]) <= 2) write("CRITICAL", pMessage);

        }
        /// <summary>
        /// In case of "RunForYourLive" error type
        /// </summary>
        /// <param name="pMessage">Error to store</param>
        public static void panic(String pMessage)
        {
            if (Int32.Parse(WebConfigurationManager.AppSettings["LOGLEVEL"]) <= 1) write("PANIC", pMessage);

        }

        private static void write(String pLevel, String pMessage)
        {
            SqlConnection conn = null;
            SqlCommand comm = null;
            try
            {
                conn = new SqlConnection(WebConfigurationManager.ConnectionStrings["AUXData"].ConnectionString);
                conn.Open();

                comm = new SqlCommand();
                comm.CommandType = System.Data.CommandType.Text;
                comm.CommandText = "INSERT INTO SystemLog VALUES(@LEVEL,@DATE,@MESSAGE)";
                comm.Parameters.Add(new SqlParameter("DATE", DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString()));
                comm.Parameters.Add(new SqlParameter("LEVEL", pLevel));
                comm.Parameters.Add(new SqlParameter("MESSAGE", pMessage));

                comm.Connection = conn;
                comm.ExecuteReader();

            }
            catch (Exception ex)
            {
                //If panic and exception, send a mail.
            }
            finally
            {
                if (comm != null)
                {
                    comm.Dispose();
                    comm = null;
                }
                if (conn != null)
                {
                    if (conn.State != System.Data.ConnectionState.Closed) conn.Close();
                    conn.Dispose();
                    conn = null;
                }
            }





        }

    }
}