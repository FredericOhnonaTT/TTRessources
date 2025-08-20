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
    public class GestionnaireService
    {
        private readonly string connectionStringTTRessource = ConfigurationManager.ConnectionStrings["BDTTRessource"].ConnectionString;

        public Tuple<List<EmployeeOption>, List<JobTitleOption>> GetEmpJobTitleOptionsGestionnaire(int empNumber, int taskid, int currentUser, int projectId)
        {
            List<EmployeeOption> employees = new List<EmployeeOption>();
            List<JobTitleOption> jobTitles = new List<JobTitleOption>();

            using (SqlConnection con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("usp_GetEmpJobTitleOptions_Gestionnaire", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@empnum", empNumber);
                    cmd.Parameters.AddWithValue("@taskID", taskid);
                    cmd.Parameters.AddWithValue("@projectid", projectId);
                    cmd.Parameters.AddWithValue("@currentUser", currentUser);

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

        public List<EmployeViewModel> GetEmployesWithProjetsDispo(int userNumber, DateTime startDate, bool isWeekly)
        {
            var employes = new Dictionary<int, EmployeViewModel>();

            using (var con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();
                using (var cmd = new SqlCommand("usp_GetProjetsByGestionnaire", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserNumber", userNumber);
                    cmd.Parameters.AddWithValue("@Start_date", startDate);
                    cmd.Parameters.AddWithValue("@Day", isWeekly);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int empNum = SafeInt(reader, "Employee_Number");
                            string empName = reader["Employee_Name"].ToString();
                            int projId = SafeInt(reader, "Project_id");
                            string projNum = reader["project_number"].ToString();
                            string projName = reader["PROJECT_NAME"].ToString();
                            int taskId = SafeInt(reader, "task_id");
                            string assignementId = reader["id_assignement"].ToString();
                            int permission = SafeInt(reader, "permission");
                            decimal hBudgeteesProjet = SafeDecimal(reader, "total_Budgetes_Projet");
                            decimal hProjeteesProjet = SafeDecimal(reader, "total_projetes_Projet");
                            decimal hCumuleesProjet = SafeDecimal(reader, "total_Cumul_Projet");
                            decimal hPCProjet = SafeDecimal(reader, "total_HPC_Projet");                            


                            // Étape 1 : créer l'employé si besoin
                            if (!employes.TryGetValue(empNum, out var emp))
                            {
                                emp = new EmployeViewModel
                                {
                                    EmployeeNumber = empNum,
                                    EmployeeName = empName,
                                    HBudgeteesEmploye = SafeDecimal(reader, "total_Budgetes_Employee"),
                                    HProjeteesEmploye = SafeDecimal(reader, "total_projetes_Employee"),
                                    HCumuleesEmploye = SafeDecimal(reader, "total_Cumul_Employee"),
                                    HPCEmploye = SafeDecimal(reader, "total_HPC_Employee"),
                                    
                                    TotalEmploye = new TotalEmployeHeuresViewModel
                                    {
                                        TotalHeure1_Employe = SafeDecimal(reader, "TotalHeure1_Employe"),
                                        TotalHeure2_Employe = SafeDecimal(reader, "TotalHeure2_Employe"),
                                        TotalHeure3_Employe = SafeDecimal(reader, "TotalHeure3_Employe"),
                                        TotalHeure4_Employe = SafeDecimal(reader, "TotalHeure4_Employe"),
                                        TotalHeure5_Employe = SafeDecimal(reader, "TotalHeure5_Employe"),
                                        TotalHeure6_Employe = SafeDecimal(reader, "TotalHeure6_Employe"),
                                        TotalHeure7_Employe = SafeDecimal(reader, "TotalHeure7_Employe"),
                                        TotalHeure8_Employe = SafeDecimal(reader, "TotalHeure8_Employe"),
                                        TotalHeure9_Employe = SafeDecimal(reader, "TotalHeure9_Employe"),
                                        TotalHeure10_Employe = SafeDecimal(reader, "TotalHeure10_Employe"),
                                        TotalHeure11_Employe = SafeDecimal(reader, "TotalHeure11_Employe"),
                                        TotalHeure12_Employe = SafeDecimal(reader, "TotalHeure12_Employe")
                                    },
                                                                        
                                    Disponibilite1 = SafeDecimal(reader, "pctcharge_1"),
                                    Disponibilite2 = SafeDecimal(reader, "pctcharge_2"),
                                    Disponibilite3 = SafeDecimal(reader, "pctcharge_3"),
                                    Disponibilite4 = SafeDecimal(reader, "pctcharge_4"),
                                    Disponibilite5 = SafeDecimal(reader, "pctcharge_5"),
                                    Disponibilite6 = SafeDecimal(reader, "pctcharge_6"),
                                    Disponibilite7 = SafeDecimal(reader, "pctcharge_7"),
                                    Disponibilite8 = SafeDecimal(reader, "pctcharge_8"),
                                    Disponibilite9 = SafeDecimal(reader, "pctcharge_9"),
                                    Disponibilite10 = SafeDecimal(reader, "pctcharge_10"),
                                    Disponibilite11 = SafeDecimal(reader, "pctcharge_11"),
                                    Disponibilite12 = SafeDecimal(reader, "pctcharge_12")

                                };
                                employes[empNum] = emp;
                            }

                            // Étape 2 : créer le projet si besoin
                            var projet = emp.Projets.FirstOrDefault(p => p.ProjectId == projId);
                            if (projet == null)
                            {
                                projet = new ProjetTacheViewModel
                                {
                                    ProjectId = projId,
                                    ProjectNumber = projNum,
                                    ProjectName = projName,
                                    Permission = permission,
                                    HBudgeteesProjet = hBudgeteesProjet,
                                    HProjeteesProjet = hProjeteesProjet,
                                    HCumuleesProjet = hCumuleesProjet,
                                    HPCProjet = hPCProjet,
                                    
                                    TotalProjet = new TotalProjetHeuresViewModel
                                    {
                                        TotalHeure1_Projet = SafeDecimal(reader, "TotalHeure1_Projet"),
                                        TotalHeure2_Projet = SafeDecimal(reader, "TotalHeure2_Projet"),
                                        TotalHeure3_Projet = SafeDecimal(reader, "TotalHeure3_Projet"),
                                        TotalHeure4_Projet = SafeDecimal(reader, "TotalHeure4_Projet"),
                                        TotalHeure5_Projet = SafeDecimal(reader, "TotalHeure5_Projet"),
                                        TotalHeure6_Projet = SafeDecimal(reader, "TotalHeure6_Projet"),
                                        TotalHeure7_Projet = SafeDecimal(reader, "TotalHeure7_Projet"),
                                        TotalHeure8_Projet = SafeDecimal(reader, "TotalHeure8_Projet"),
                                        TotalHeure9_Projet = SafeDecimal(reader, "TotalHeure9_Projet"),
                                        TotalHeure10_Projet = SafeDecimal(reader, "TotalHeure10_Projet"),
                                        TotalHeure11_Projet = SafeDecimal(reader, "TotalHeure11_Projet"),
                                        TotalHeure12_Projet = SafeDecimal(reader, "TotalHeure12_Projet")
                                    }
                                };
                                emp.Projets.Add(projet);
                            }

                            // Étape 3 : ajouter la tâche
                            if (!projet.Tasks.Any(t => t.TaskId == taskId && t.id_assignement == assignementId))
                            {
                                var task = new TacheEmployeViewModel
                                {
                                    TaskId = taskId,
                                    TaskName = reader["task_name"].ToString(),
                                    TaskNumber = reader["task_number"].ToString(),
                                    is_approved = SafeInt(reader, "is_approved"),
                                    id_assignement = assignementId,
                                                                      

                                    budget_de_base_Task = SafeDecimal(reader, "Budget de base"),
                                    HPC_Task = SafeDecimal(reader, "HPC"),
                                    Cumul_task = SafeDecimal(reader, "Cumul"),
                                    Budget_actuel_Task = SafeDecimal(reader, "Budget actuel"),
                                    HeuresReportees_Task = SafeDecimal(reader, "HeuresReportees"),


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
                                    heure12_id = SafeInt(reader, "W12_ID")
                                };

                                projet.Tasks.Add(task);
                            }
                        }
                    }
                }
            }

            // Calcul de l'approbation projet
            foreach (var emp in employes.Values)
            {
                foreach (var proj in emp.Projets)
                {
                    proj.is_approvedProjet = proj.Tasks.All(t => t.is_approved == 1);
                }
            }

            return employes.Values.ToList();
        }


        private static decimal SafeDecimal(SqlDataReader reader, string column)
        {
            return reader[column] != DBNull.Value ? Convert.ToDecimal(reader[column]) : 0;
        }

        private static int SafeInt(SqlDataReader reader, string column)
        {
            return reader[column] != DBNull.Value ? Convert.ToInt32(reader[column]) : 0;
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

        public AddEmployeeResult UpdateEmployeeTasksGestionnaire(AddEmployeeRequest request)
        {
            var result = new AddEmployeeResult
            {
                Weeks = new List<WeekValueWithDate>()
            };

            using (SqlConnection con = new SqlConnection(connectionStringTTRessource))
            {
                con.Open();                
                using (SqlCommand cmd = new SqlCommand("usp_AddEmployeeTasks_Manager", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TaskId", request.taskId);
                    cmd.Parameters.AddWithValue("@ProjectId", request.projectId);
                    cmd.Parameters.AddWithValue("@EmpNum", request.employeeNumber);
                    cmd.Parameters.AddWithValue("@EmpName", request.employeeName);
                    cmd.Parameters.AddWithValue("@created_by", request.createdBy);
                    cmd.Parameters.AddWithValue("@currentUserName", request.currentUserName);
                    cmd.Parameters.AddWithValue("@AssignmentID", request.assignementID);
                    cmd.Parameters.AddWithValue("@OldEmpNum ", request.OldEmployeeId);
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
                            if (isFirst)
                            {
                                result.AssignementId = request.ToReplace
                                    ? request.assignementID
                                    : SafeInt(reader, "AssignmentID");

                                result.HPC = SafeDecimal(reader, "HPC");
                                result.HPlanifies = SafeDecimal(reader, "HPlanifies");
                                result.HPCTask = SafeDecimal(reader, "HPCTask");
                                result.HPlanifiesTask = SafeDecimal(reader, "HPlanifiesTask");
                                result.BossNbr = SafeInt(reader, "BossNbr");
                                result.Bossname = reader["Bossname"].ToString();
                                result.is_approved = SafeInt(reader, "is_approved");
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

                // Recalcul immédiat et fiable des totaux après mise à jour SQL
                //var employes = GetEmployesWithProjets(request.employeeNumber, request.StartDate, request.IsWeekly);
                var employes = GetEmployesWithProjetsDispo(request.employeeNumber, request.StartDate, request.IsWeekly);
                result.EmployeeTotal = employes.FirstOrDefault(e => e.EmployeeNumber == request.employeeNumber);

                // chercher le projet concerné du nouvel employé
                if (result.EmployeeTotal != null)
                {
                    result.ProjectTotal = result.EmployeeTotal.Projets
                        .FirstOrDefault(p => p.ProjectId == request.projectId);
                }

                if (request.ToReplace && request.OldEmployeeId != request.employeeNumber)
                {
                    //var oldList = GetEmployesWithProjets(request.OldEmployeeId, request.StartDate, request.IsWeekly);
                    var oldList = GetEmployesWithProjetsDispo(request.OldEmployeeId, request.StartDate, request.IsWeekly);
                    result.OldEmployeeTotal = oldList.FirstOrDefault(e => e.EmployeeNumber == request.OldEmployeeId);

                    // chercher le projet concerné de l'ancien employé
                    if (result.OldEmployeeTotal != null)
                    {
                        result.OldProjectTotal = result.OldEmployeeTotal.Projets
                            .FirstOrDefault(p => p.ProjectId == request.projectId);
                    }
                }
            }

            return result;
        }

        public void ApprouverTaches(int empNumber, int projectId, int CurrentUserNumber, string CurrentUserName, List<TaskApproval> tasks)
        {
            var table = new DataTable();
            table.Columns.Add("TaskId", typeof(int));
            table.Columns.Add("AssignementId", typeof(string));

            foreach (var t in tasks)
                table.Rows.Add(t.TaskId, t.AssignementId);

            using (var connection = new SqlConnection(connectionStringTTRessource))
            using (var command = new SqlCommand("usp_Updateapprover", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@empNumber", empNumber);
                command.Parameters.AddWithValue("@projectId", projectId);
                command.Parameters.AddWithValue("@currentUserNumber", CurrentUserNumber);
                command.Parameters.AddWithValue("@currentUserName", CurrentUserName);

                var param = command.Parameters.AddWithValue("@taskData", table);
                param.SqlDbType = SqlDbType.Structured;
                param.TypeName = "TaskApprovalList";

                connection.Open();
                command.ExecuteNonQuery();
            }
        }





    }


}
