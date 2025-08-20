using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Mvc;
using System.Threading.Tasks;
using TTRessources.Models;
using System.Linq;

namespace TTRessources.Services
{
    public class HomeService
    {
        private readonly string connectionStringTTRessource = ConfigurationManager.ConnectionStrings["BDTTRessource"].ConnectionString;

        public string returnEmpName(string empNum)
        {
            if (string.IsNullOrWhiteSpace(empNum))
                return string.Empty;

            using (var con = new SqlConnection(connectionStringTTRessource))
            using (var cmd = new SqlCommand("usp_GetSwitchUserName", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empNum", empNum);

                con.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return reader["fullName"]?.ToString() ?? string.Empty;
                    }
                }
            }

            return string.Empty;
        }

        public int returnEmpNumber(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return 0; 

            using (var con = new SqlConnection(connectionStringTTRessource))
            using (var cmd = new SqlCommand("usp_GetEmpNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@email", email);

                con.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        if (int.TryParse(reader["EMPLOYEE_NUMBER"]?.ToString(), out int empNumber))
                        {
                            return empNumber;
                        }
                    }
                }
            }

            return 0; 
        }

















    }
}
