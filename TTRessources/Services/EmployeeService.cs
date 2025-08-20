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
    public class EmployeeService
    {
        private readonly string connectionStringTTRessource = ConfigurationManager.ConnectionStrings["BDTTRessource"].ConnectionString;


        public List<EmployeeModel> GetEmployeeAssignmentsTasks(string employeeNumber)
        {
            List<EmployeeModel> assignments = new List<EmployeeModel>();

            using (SqlConnection con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open(); // Ouvrir la connexion SQL

                using (SqlCommand com = new SqlCommand("usp_GetEmployeeAssignmentsTasks", con))
                {
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.Add(new SqlParameter("@Employee_Number", SqlDbType.Int)).Value = Int32.Parse(employeeNumber);

                    using (SqlDataAdapter adapt = new SqlDataAdapter(com))
                    {
                        DataTable dataTable = new DataTable();
                        adapt.Fill(dataTable);
                        dataTable.TableName = "Employee";

                        foreach (DataRow row in dataTable.Rows)
                        {
                            EmployeeModel model = new EmployeeModel
                            {
                                descriptionProjet = row["descriptionProjet"].ToString(),
                                descriptionTache = row["descriptionTache"].ToString(),
                                start_date = (DateTime)row["start_date"],
                                end_date = (DateTime)row["end_date"],
                                budget_de_base = decimal.Parse(row["budget_de_base"].ToString()),
                                budget_actuel = decimal.Parse(row["budget_actuel"].ToString()),
                                cumul = decimal.Parse(row["cumul"].ToString()),
                                HPC = decimal.Parse(row["HPC"].ToString()),
                                statut_Approuve = row["statut_Approuve"].ToString()
                            };

                            assignments.Add(model);
                        }
                    }
                }
            }
            return assignments;
        }

















    }
}
