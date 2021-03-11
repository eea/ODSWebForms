using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Web.Configuration;
using System.Web.SessionState;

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
            MethodBase method = new StackFrame(2, false).GetMethod();
            string name = "[" + System.Web.HttpContext.Current.Session["INFOCCODE"] + "]";
            if (method.Name != "lambda_method") { 
                name += ((method.DeclaringType != null) ? "[" + method.DeclaringType.Name + "]" : "") + "[" + method.Name + "]";
            }
            if (getLevel() <= 5) write("INFO", name + "  " + pMessage);

        }
        /// <summary>
        /// Stores a warning in the data base
        /// </summary>
        /// <param name="pMessage">Warning to store</param>
        public static void warning(String pMessage)
        {
            MethodBase method = new StackFrame(2, false).GetMethod();
            string name = "[" + System.Web.HttpContext.Current.Session["INFOCCODE"] + "]";
            if (method.Name != "lambda_method")
            {
                name += ((method.DeclaringType != null) ? "[" + method.DeclaringType.Name + "]" : "") + "[" + method.Name + "]";
            }
            if (getLevel() <= 4) write("WARNING",  name + pMessage);

        }
        /// <summary>
        /// Stores an error in the data base
        /// </summary>
        /// <param name="pMessage">Error to store</param>
        public static void error(String pMessage)
        {
            MethodBase method = new StackFrame(2, false).GetMethod();
            string name = "[" + System.Web.HttpContext.Current.Session["INFOCCODE"] + "]";
            if (method.Name != "lambda_method")
            {
                name += ((method.DeclaringType != null) ? "[" + method.DeclaringType.Name + "]" : "") + "[" + method.Name + "]";
            }
            if (getLevel() <= 3) write("ERROR",  name + pMessage);

        }
        /// <summary>
        /// Stores a critical error in the data base
        /// </summary>
        /// <param name="pMessage">Error to store</param>
        public static void critical(String pMessage)
        {
            MethodBase method = new StackFrame(2, false).GetMethod();
            string name = "[" + System.Web.HttpContext.Current.Session["INFOCCODE"] + "]";
            if (method.Name != "lambda_method")
            {
                name += ((method.DeclaringType != null) ? "[" + method.DeclaringType.Name + "]" : "") + "[" + method.Name + "]";
            }
            if (getLevel() <= 2) write("CRITICAL",  name +pMessage);

        }
        /// <summary>
        /// In case of "RunForYourLive" error type
        /// </summary>
        /// <param name="pMessage">Error to store</param>
        public static void panic(String pMessage)
        {
            MethodBase method = new StackFrame(2, false).GetMethod();
            string name = "[" + System.Web.HttpContext.Current.Session["INFOCCODE"] + "]";
            if (method.Name != "lambda_method")
            {
                name += ((method.DeclaringType != null) ? "[" + method.DeclaringType.Name + "]" : "") + "[" + method.Name + "]";
            }
            if (getLevel() <= 1) write("PANIC",   name +pMessage);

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
                comm.Parameters.Add(new SqlParameter("DATE", DateTime.Now));
                comm.Parameters.Add(new SqlParameter("LEVEL", pLevel));
                comm.Parameters.Add(new SqlParameter("MESSAGE", pMessage));

                comm.Connection = conn;
                comm.ExecuteNonQuery();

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