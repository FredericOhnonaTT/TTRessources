using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Mvc;
using System.Threading.Tasks;
using TTRessources.Models;
using System.Linq;
using System.Text;

namespace TTRessources.Services
{
    public class ProjetsService
    {
        private readonly string connectionStringTTRessource = ConfigurationManager.ConnectionStrings["BDTTRessource"].ConnectionString;

        public List<TTRessourceProjet> GetProjects(int userNumber)
        {
            List<TTRessourceProjet> listeProjets = new List<TTRessourceProjet>();

            using (SqlConnection con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand("usp_getProjectsByNumber", con))
                {
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@UserNumber", userNumber);

                    using (SqlDataReader reader = com.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listeProjets.Add(new TTRessourceProjet
                            {
                                project_id = reader["Project_id"].ToString(),
                                project_number = reader["project_number"].ToString(),
                                project_desc = reader["project_desc"].ToString(),
                                project_start_date = reader["project_start_date"].ToString(),
                                project_end_date = reader["project_end_date"].ToString(),
                                hrs_budget = reader["hrs_budget"].ToString(),
                                heures_restant = reader["heures_restant"].ToString(),
                                hrs_itd = reader["hrs_itd"].ToString(),
                                hrs_projetees = reader["hrs_projetees"].ToString()                                
                            });
                        }
                    }
                }
            }

            return listeProjets;
        }

        public List<TTRessourceOpportunities> GetOpportunities(int userNumber)
        {
            List<TTRessourceOpportunities> listeOpportunities = new List<TTRessourceOpportunities>();

            using (SqlConnection con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand("usp_getOpportunitiesByNumber", con))
                {
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@UserNumber", userNumber);

                    using (SqlDataReader reader = com.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listeOpportunities.Add(new TTRessourceOpportunities
                            {
                                project_id = reader["Project_id"].ToString(),
                                project_number = reader["project_number"].ToString(),
                                project_desc = reader["project_desc"].ToString(),
                                project_start_date = reader["project_start_date"].ToString(),
                                project_end_date = reader["project_end_date"].ToString(),
                                hrs_budget = reader["hrs_budget"].ToString(),
                                heures_restant = reader["heures_restant"].ToString(),
                                hrs_itd = "0",
                                hrs_projetees = reader["heures_restant"].ToString()
                            });
                        }
                    }
                }
            }

            return listeOpportunities;
        }

        public List<TasksByProject> GetTasksByProject(int projectId, DateTime startDate, bool isWeekly)
        {
            
            List<TasksByProject> taskList = new List<TasksByProject>();

            using (SqlConnection con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand("usp_getTasksByProject", con))
                {
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@ProjectID", projectId);
                    com.Parameters.AddWithValue("@Start_date", startDate);
                    com.Parameters.AddWithValue("@Day", isWeekly);

                    using (SqlDataReader reader = com.ExecuteReader())
                    {
                        Dictionary<int, TasksByProject> taskDictionary = new Dictionary<int, TasksByProject>();

                        while (reader.Read())
                        {
                            int taskId = SafeInt(reader, "Task_ID");

                            if (!taskDictionary.ContainsKey(taskId))
                            {
                                taskDictionary[taskId] = new TasksByProject
                                {                                    
                                    project_id = SafeInt(reader, "project_id"),
                                    task_id = SafeInt(reader, "Task_ID"),
                                    task_number = reader["task_number"].ToString(),                                    
                                    task_name = reader["task_name"].ToString(),
                                    budget_de_base_Task = SafeDecimal(reader, "budget_de_base_Task"),
                                    HPC_Task = SafeDecimal(reader, "HPC_Task"),
                                    Cumul_task = SafeDecimal(reader, "Cumul_task"),
                                    Budget_actuel_Task = SafeDecimal(reader, "Budget_actuel_Task"),
                                    Totalheure1_Task = SafeDecimal(reader, "TotalHeure1_tache"),
                                    Totalheure2_Task = SafeDecimal(reader, "TotalHeure2_tache"),
                                    Totalheure3_Task = SafeDecimal(reader, "TotalHeure3_tache"),
                                    Totalheure4_Task = SafeDecimal(reader, "TotalHeure4_tache"),
                                    Totalheure5_Task = SafeDecimal(reader, "TotalHeure5_tache"),
                                    Totalheure6_Task = SafeDecimal(reader, "TotalHeure6_tache"),
                                    Totalheure7_Task = SafeDecimal(reader, "TotalHeure7_tache"),
                                    Totalheure8_Task = SafeDecimal(reader, "TotalHeure8_tache"),
                                    Totalheure9_Task = SafeDecimal(reader, "TotalHeure9_tache"),
                                    Totalheure10_Task = SafeDecimal(reader, "TotalHeure10_tache"),
                                    Totalheure11_Task = SafeDecimal(reader, "TotalHeure11_tache"),
                                    Totalheure12_Task = SafeDecimal(reader, "TotalHeure12_tache"),

                                    Employees = new List<EmployeeModel>()
                                };
                            }

                            if (!reader.IsDBNull(reader.GetOrdinal("Employee_Number")))
                            {
                                taskDictionary[taskId].Employees.Add(new EmployeeModel
                                {
                                    id_assignement = reader["id_assignement"].ToString(),
                                    Employee_Number = SafeInt(reader, "Employee_Number"),
                                    Employee_Name = reader["Employee_Name"].ToString(),
                                    HPC = SafeDecimal(reader, "HPC"),
                                    cumul = SafeDecimal(reader, "Cumul"),
                                    budget_actuel = SafeDecimal(reader, "Budget actuel"),
                                    budget_de_base = SafeDecimal(reader, "Budget de base"),

                                    heure1 = SafeDecimal(reader, "heure1"),
                                    heure2 = SafeDecimal(reader, "heure2"),
                                    heure3 = SafeDecimal(reader, "heure3"),
                                    heure4 = SafeDecimal(reader, "heure4"),
                                    heure5 = SafeDecimal(reader, "heure5"),
                                    heure6 = SafeDecimal(reader, "heure6"),
                                    heure7 = SafeDecimal(reader, "heure7"),
                                    heure8 = SafeDecimal(reader, "heure8"),
                                    heure9 = SafeDecimal(reader, "heure9"),
                                    heure10 = SafeDecimal(reader, "heure10"),
                                    heure11 = SafeDecimal(reader, "heure11"),
                                    heure12 = SafeDecimal(reader, "heure12"),

                                    heure1_id = SafeInt(reader, "W1_ID"),
                                    heure2_id = SafeInt(reader, "W2_ID"),
                                    heure3_id = SafeInt(reader, "W3_ID"),
                                    heure4_id = SafeInt(reader, "W4_ID"),
                                    heure5_id = SafeInt(reader, "W5_ID"),
                                    heure6_id = SafeInt(reader, "W6_ID"),
                                    heure7_id = SafeInt(reader, "W7_ID"),
                                    heure8_id = SafeInt(reader, "W8_ID"),
                                    heure9_id = SafeInt(reader, "W9_ID"),
                                    heure10_id = SafeInt(reader, "W10_ID"),
                                    heure11_id = SafeInt(reader, "W11_ID"),
                                    heure12_id = SafeInt(reader, "W12_ID"),
                                    BossNbr = SafeInt(reader, "BossNbr"),
                                    Bossname = reader["Bossname"].ToString(),
                                    is_approved = SafeInt(reader, "is_approved"),
                                    emp_is_active = SafeInt(reader, "emp_is_active"),
                                    is_new = SafeInt(reader, "is_new"),
                                    HeuresReportees = SafeDecimal(reader, "HeuresReportees"),

                                });
                            }                            
                        }

                        taskList = taskDictionary.Values.ToList();
                    }
                }
            }

            return taskList;
        }
         
        public UpdateEmployeeResult UpdateEmployee(int idAssignement, decimal hpcInput, decimal HPlanifiesInput, int currentUserNumber, string currentUserName, decimal HPCTask, decimal HPlanifiesTask, List<WeekValueWithDate> weeks)
        {
            var updatedWeeks = new List<WeekValueWithDate>();
            decimal hpc = 0;
            decimal hPlanifies = 0;
            int isApproved = 0;
            decimal hpcTask = 0;
            decimal hPlanifiesTask = 0;
            int bossNbr = 0;
            string bossname = "";
            decimal hBudgeteesProjet = 0;
            decimal hProjeteesProjet = 0;
            decimal hCumuleesProjet = 0;
            decimal hPCProjet = 0;

            using (SqlConnection con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();

                using (SqlCommand com = new SqlCommand("usp_UpdateTasksProjects", con))
                {
                    com.CommandType = CommandType.StoredProcedure;

                    com.Parameters.AddWithValue("@IdAssignement", idAssignement);
                    com.Parameters.AddWithValue("@HPC", hpcInput);
                    com.Parameters.AddWithValue("@HPlanifies", HPlanifiesInput);
                    com.Parameters.AddWithValue("@currentUserNumber", currentUserNumber);
                    com.Parameters.AddWithValue("@currentUserName", currentUserName);
                    com.Parameters.AddWithValue("@HPCTask", HPCTask);
                    com.Parameters.AddWithValue("@HPlanifiesTask", HPlanifiesTask);

                    var weekTable = BuildWeekValueDataTable(weeks);
                    var tvp = com.Parameters.AddWithValue("@tblHours", weekTable);
                    tvp.SqlDbType = SqlDbType.Structured;
                    tvp.TypeName = "dbo.AssgnmtType";

                    using (var reader = com.ExecuteReader())
                    {
                        bool firstRow = true;
                        while (reader.Read())
                        {
                            if (firstRow)
                            {
                                hpc = SafeDecimal(reader, "HPC");
                                hPlanifies = SafeDecimal(reader, "HPlanifies");
                                isApproved = SafeInt(reader, "is_approved");
                                hpcTask = SafeDecimal(reader, "HPCTask");
                                hPlanifiesTask = SafeDecimal(reader, "HPlanifiesTask");
                                bossNbr = SafeInt(reader, "BossNbr");
                                bossname = reader["Bossname"].ToString();
                              
                                hBudgeteesProjet = SafeDecimal(reader, "hrs_budget");
                                hProjeteesProjet = SafeDecimal(reader, "hrs_projetees");
                                hCumuleesProjet = SafeDecimal(reader, "hrs_itd");
                                hPCProjet = SafeDecimal(reader, "heures_restant");

                                firstRow = false;
                            }

                            updatedWeeks.Add(new WeekValueWithDate
                            {
                                id = SafeInt(reader, "id"),
                                date = Convert.ToDateTime(reader["date"]).ToString("yyyy-MM-dd"),
                                hours = SafeDecimal(reader, "hours")
                            });
                        }
                    }
                }
            }

            return new UpdateEmployeeResult
            {
                Success = true,
                Weeks = updatedWeeks,
                HPC = hpc,
                HPlanifies = hPlanifies,
                IsApproved = isApproved,
                HPCTask = hpcTask,
                HPlanifiesTask = hPlanifiesTask, 
                BossNbr = bossNbr,
                Bossname = bossname,
                HBudgeteesProjet = hBudgeteesProjet,
                HProjeteesProjet = hProjeteesProjet,
                HCumuleesProjet = hCumuleesProjet,
                HPCProjet = hPCProjet
            };
        }



        private DataTable BuildWeekValueDataTable(List<WeekValueWithDate> weeks)
        {
            var table = new DataTable();
            table.Columns.Add("id", typeof(int));
            table.Columns.Add("Start_Date", typeof(DateTime));
            table.Columns.Add("Hours", typeof(decimal));
            table.Columns.Add("comments", typeof(string));

            foreach (var w in weeks)
            {
                table.Rows.Add(
                    w.id ?? 0,                           
                    DateTime.Parse(w.date),             
                    w.hours,
                    DBNull.Value

                );
            }

            return table;
        }

        public DeleteEmployeeResult DeleteEmployee(int idAssignement)
        {
            var result = new DeleteEmployeeResult();

            using (SqlConnection con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("usp_SoftDeleteAssignments", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@assignmentID", idAssignement);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result.HPCTask = SafeDecimal(reader, "HPCTask");
                            result.HPlanifiesTask = SafeDecimal(reader, "HPlanifiesTask");
                            result.HBudgeteesProjet = SafeDecimal(reader, "hrs_budget");
                            result.HProjeteesProjet = SafeDecimal(reader, "hrs_projetees");
                            result.HCumuleesProjet = SafeDecimal(reader, "hrs_itd");
                            result.HPCProjet = SafeDecimal(reader, "heures_restant");
                        }
                    }
                }
            }

            return result;
        }

        public Tuple<List<EmployeeOption>, List<JobTitleOption>> GetEmpJobTitleOptions(int empNumber, int taskid)
        {
            List<EmployeeOption> employees = new List<EmployeeOption>();
            List<JobTitleOption> jobTitles = new List<JobTitleOption>();

            using (SqlConnection con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("usp_GetEmpJobTitleOptions", con)) 
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@empnum", empNumber);
                    cmd.Parameters.AddWithValue("@taskID", taskid);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(new EmployeeOption
                            {
                                EmpNum = SafeInt(reader, "EMPLOYEE_NUMBER"),
                                EmpName = reader["FULL_NAME"].ToString()
                            });
                        }

                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                jobTitles.Add(new JobTitleOption
                                {
                                    JobTitleNum = SafeInt(reader, "employee_number"),
                                    JobTitleName = reader["hr_title"].ToString()
                                });
                            }
                        }
                    }
                }
            }

            return Tuple.Create(employees, jobTitles);
        }

        public List<DisponibiliteResult> GetDisponibilityEmp(int empNum, DateTime startDate, bool isWeekly)
        {
            var list = new List<DisponibiliteResult>();

            int isWeeklyFlag = isWeekly ? 0 : 1;

            using (SqlConnection con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("usp_GetDisponibilityEmp", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmpNum", empNum);                    
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@isWeekly", isWeeklyFlag);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            

                            list.Add(new DisponibiliteResult
                            {
                                date = Convert.ToDateTime(reader["W"]).ToString("yyyy-MM-dd"),
                                disponibilite = SafeDecimal(reader, "Disponibilite"),
                                hrs_dispo = SafeDecimal(reader, "hrs_dispo"),
                                Sal_Basis = SafeDecimal(reader, "Sal_Basis")
                            });
                        }
                    }
                }
            }

            return list;
        }
        
        public AddEmployeeResult AddEmployeeTasks(AddEmployeeRequest request)
        {
            var result = new AddEmployeeResult
            {
                Weeks = new List<WeekValueWithDate>()
            };

            using (SqlConnection con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("usp_AddEmployeeTasks", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TaskId", request.taskId);
                    cmd.Parameters.AddWithValue("@ProjectId", request.projectId);
                    cmd.Parameters.AddWithValue("@EmpNum", request.employeeNumber);
                    cmd.Parameters.AddWithValue("@EmpName", request.employeeName);
                    cmd.Parameters.AddWithValue("@created_by", request.createdBy);
                    cmd.Parameters.AddWithValue("@currentUserName", request.currentUserName);
                    cmd.Parameters.AddWithValue("@ToReplace", request.ToReplace);
                    cmd.Parameters.AddWithValue("@AssignmentID", request.assignementID);
                    cmd.Parameters.AddWithValue("@CommentText", request.comment);

                    var weekTable = BuildWeekValueDataTable(request.weeks);
                    SqlParameter tvpParam = cmd.Parameters.AddWithValue("@Weeks", weekTable);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "dbo.AssgnmtType";

                    using (var reader = cmd.ExecuteReader())
                    {
                        bool isFirst = true;

                        while (reader.Read())
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                Console.WriteLine("Colonne: " + reader.GetName(i));
                            }

                            // Stocker une seule fois les infos globales
                            if (isFirst)
                            {
                                //result.AssignementId = request.ToReplace
                                //    ? request.assignementID
                                //    : SafeInt(reader, "AssignmentID");
                                result.AssignementId = SafeInt(reader, "AssignmentID");
                                result.HPC = SafeDecimal(reader, "HPC");
                                result.HPlanifies = SafeDecimal(reader, "HPlanifies");
                                result.HPCTask = SafeDecimal(reader, "HPCTask");
                                result.HPlanifiesTask = SafeDecimal(reader, "HPlanifiesTask");
                                result.BossNbr = SafeInt(reader, "BossNbr");
                                result.Bossname = reader["Bossname"].ToString();
                                result.is_approved = SafeInt(reader, "is_approved");
                                result.HBudgeteesProjet = SafeDecimal(reader, "hrs_budget");
                                result.HPCProjet = SafeDecimal(reader, "heures_restant");
                                result.HCumuleesProjet = SafeDecimal(reader, "hrs_itd");
                                result.HProjeteesProjet = SafeDecimal(reader, "hrs_projetees");
                                isFirst = false;
                            }

                            result.Weeks.Add(new WeekValueWithDate
                            {
                                id = SafeInt(reader, "id_assignement"),
                                date = reader["date"].ToString(),
                                hours = SafeDecimal(reader, "hours")
                            });
                        }
                    }
                }
            }

            return result;
        }

        public string GetCommentHistory(int assignmentId)
        {
            var sb = new StringBuilder();

            using (var con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();
                using (var cmd = new SqlCommand("usp_GetCommentHistory", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AssignmentID", assignmentId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var date = Convert.ToDateTime(reader["DateCreated"]).ToString("yyyy-MM-dd HH:mm");
                            var comment = reader["Comment"].ToString();
                            var CreatedBy = reader["CreatedBy"].ToString();

                            sb.AppendLine($"[{CreatedBy} : {date}] : {comment}");
                        }
                    }
                }
            }

            return sb.ToString();
        }

        public void AddComment(int assignmentId, string comment, string UserName)
        {
            using (var con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();
                using (var cmd = new SqlCommand("usp_AddComment", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AssignmentID", assignmentId);
                    cmd.Parameters.AddWithValue("@CommentText", comment);
                    cmd.Parameters.AddWithValue("@UserName", UserName);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public bool GetSecurityToPage(int userNumber, string pageName)
        {
            using (var con = new SqlConnection(connectionStringTTRessource))
            {
                    con.Open();
                    using (var cmd = new SqlCommand("usp_GetSecurityToPage", con)) 
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserNumber", userNumber);
                        cmd.Parameters.AddWithValue("@PageName", pageName);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return SafeInt(reader, "result") > 0;
                            }
                        }
                    }
            }          

            return false; 
        }

        private static decimal SafeDecimal(SqlDataReader reader, string column)
        {
            return reader[column] != DBNull.Value ? Convert.ToDecimal(reader[column]) : 0;
        }

        private static int SafeInt(SqlDataReader reader, string column)
        {
            return reader[column] != DBNull.Value ? Convert.ToInt32(reader[column]) : 0;
        }


    }
}

