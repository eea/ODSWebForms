using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Data.SqlClient;

namespace ODSForms.Objects
{
    public class AuxData
    {
        /// <summary>
        ///     Returns a list of contacts for a Company
        /// </summary>
        /// <param name="pCompanyID">ID of the company</param>
        /// <returns>List<ODSEntities.ContactInfo></returns>
        public List<ODSEntities.ContactInfo> getFullContactList(String pCompanyID)
        {
            List<ODSEntities.ContactInfo> contactList = null;
            ODSEntities.ContactInfo contact = null;
            SqlConnection conn = null;
            SqlCommand comm = null;
            SqlDataReader reader = null;
            try
            {
                //Create database connection
                conn = new SqlConnection(WebConfigurationManager.ConnectionStrings["AUXData"].ConnectionString);
                conn.Open();

                comm = new SqlCommand();
                comm.CommandType = System.Data.CommandType.Text;
                comm.CommandText = "SELECT idContactInfo,ContactPerson,Email,Telephone,FaxNumber FROM ContactinfoAUX WHERE CompanyID = @COMPANYID ORDER BY CONTACTPERSON";
                comm.Parameters.Add(new SqlParameter("COMPANYID", pCompanyID));
                comm.Connection = conn;
                //Retrive the contacts for the selected company
                reader = comm.ExecuteReader();
                if (reader.HasRows)
                {
                    //convert each row into a new entity
                    contactList = new List<ODSEntities.ContactInfo>();
                    while (reader.Read())
                    {
                        contact = new ODSEntities.ContactInfo();
                        contact.idContactInfo = long.Parse(reader.GetSqlValue(0).ToString());
                        contact.ContactPerson = reader.GetString(1);
                        contact.Email = reader.GetString(2);
                        contact.Telephone = reader.GetString(3);
                        contact.FaxNumber = reader.GetString(4);
                        contactList.Add(contact);
                    }
                }
                else
                {
                    contactList = null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (reader != null)
                {
                    if (!reader.IsClosed) reader.Close();
                    reader = null;
                }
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
            //return the list
            return contactList;
        }



        public void MOC_setContactsToCompany(String pCompanyCode) {
            List<ODSEntities.ContactInfo> contactList = null;
            ODSEntities.ContactInfo contact = null;
            SqlConnection conn = null;
            SqlCommand comm = null;
            SqlDataReader reader = null;
            try
            {
                //Create database connection
                conn = new SqlConnection(WebConfigurationManager.ConnectionStrings["AUXData"].ConnectionString);
                conn.Open();

                comm = new SqlCommand();
                comm.CommandType = System.Data.CommandType.Text;
                comm.CommandText = "SELECT distinct ContactPerson,Email,Telephone,FaxNumber FROM ContactinfoAUX ORDER BY CONTACTPERSON";
                comm.Connection = conn;
                //Retrive the contacts for the selected company
                reader = comm.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        comm = new SqlCommand();
                        comm.CommandType = System.Data.CommandType.Text;
                        comm.CommandText = "INSERT INTO ContactinfoAUX VALUES ((SELECT MAX(idContactInfo) + 1 FROM  ContactinfoAUX),'"+ reader.GetString(0) +"','" + reader.GetString(2) + "','" + reader.GetString(3) + "','" + reader.GetString(1) +"','" + pCompanyCode  + "')";
                        comm.Connection = conn;
                        comm.ExecuteNonQuery();

                    }
                }
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (reader != null)
                {
                    if (!reader.IsClosed) reader.Close();
                    reader = null;
                }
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