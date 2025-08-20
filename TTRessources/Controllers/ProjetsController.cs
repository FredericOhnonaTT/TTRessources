using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using TTRessources.Models;
using TTRessources.Services;
using Newtonsoft.Json;

namespace TTRessources.Controllers
{
    public class ProjetsController : Controller
    {
        private readonly ProjetsService _projetsService;
        private readonly string _connectionString;

       
        public ProjetsController()
        {
            _projetsService = new ProjetsService();
            _connectionString = ConfigurationManager.ConnectionStrings["BDTTRessource"].ConnectionString;
        }


        // PAGE PRINCIPALE
        [HttpGet]
        public ActionResult Index()
        {
            int userNumber = Convert.ToInt32(Session["userNumber"] ?? 0);
            string userName = Session["userName"]?.ToString() ?? "";
            ViewBag.UserNumber = userNumber;
            ViewBag.UserName = userName;
            
            ViewBag.isAllowedToPagePlanification = _projetsService.GetSecurityToPage(userNumber, "Page Planification");

            var viewModel = new TTRessourceViewModel
            {
                Liste_Des_Projets = _projetsService.GetProjects(userNumber),
                Liste_Des_Opportunities = _projetsService.GetOpportunities(userNumber)
            };

            return View(viewModel);

        }

        [HttpPost]
        public JsonResult GetTasksByProject(int projectId, DateTime startDate, bool isWeekly)
        {
            try
            {
                var tasks = _projetsService.GetTasksByProject(projectId, startDate, isWeekly);

                if (tasks == null || tasks.Count == 0)
                {
                    return Json(new { success = false, message = "Aucune tâche trouvée." }, JsonRequestBehavior.AllowGet);
                }

                return Json(tasks, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult UpdateEmployee(int idAssignement, decimal hpc, decimal HPlanifies, int currentUserNumber, string currentUserName, decimal HPCTask, decimal HPlanifiesTask, List<WeekValueWithDate> weeks)
        {            
            try
            {
                var result = _projetsService.UpdateEmployee(idAssignement, hpc, HPlanifies, currentUserNumber, currentUserName, HPCTask, HPlanifiesTask, weeks);

                return Json(new
                {
                    success = result.Success,
                    weeks = result.Weeks,
                    hpc = result.HPC,
                    HPlanifies = result.HPlanifies,
                    isApproved = result.IsApproved,
                    HPCTask = result.HPCTask,
                    HPlanifiesTask = result.HPlanifiesTask,
                    BossNbr = result.BossNbr,
                    Bossname = result.Bossname,
                    HBudgeteesProjet = result.HBudgeteesProjet,
                    HProjeteesProjet = result.HProjeteesProjet,
                    HCumuleesProjet = result.HCumuleesProjet,
                    HPCProjet = result.HPCProjet
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteEmployee(int idAssignement)
        {
            var result = _projetsService.DeleteEmployee(idAssignement);

            return Json(new
            {
                success = true,
                HPCTask = result.HPCTask,
                HPlanifiesTask = result.HPlanifiesTask,
                HBudgeteesProjet = result.HBudgeteesProjet,
                HProjeteesProjet = result.HProjeteesProjet,
                HCumuleesProjet = result.HCumuleesProjet,
                HPCProjet = result.HPCProjet

            });
        }


        [HttpGet]
        public JsonResult GetEmpJobTitleOptions(int empNumber, int taskid)
        {
            try
            {
                var result = _projetsService.GetEmpJobTitleOptions(empNumber, taskid); 

                return Json(new
                {
                    EmployeeOption = result.Item1,    // liste des employés
                    JobTitleOption = result.Item2     // liste des titres
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult GetDisponibilityEmp(int empNum, DateTime startDate, bool isWeekly)
        {
            try
            {
                var result = _projetsService.GetDisponibilityEmp(empNum,  startDate, isWeekly);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpPost]
        public JsonResult AddEmployeeTasks(AddEmployeeRequest request)
        {
            try
            {
                var result = _projetsService.AddEmployeeTasks(request);

                return Json(new
                {
                    success = true,
                    assignementId = result.AssignementId,
                    weeks = result.Weeks,
                    HPCTask = result.HPCTask,
                    HPlanifiesTask = result.HPlanifiesTask,
                    HPC = result.HPC,
                    HPlanifies = result.HPlanifies,
                    Bossname = result.Bossname,
                    BossNbr = result.BossNbr,
                    is_approved = result.is_approved,
                    HBudgeteesProjet = result.HBudgeteesProjet,
                    HCumuleesProjet = result.HCumuleesProjet,
                    HPCProjet = result.HPCProjet,
                    HProjeteesProjet = result.HProjeteesProjet
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpPost]
        public JsonResult GetCommentHistory(int assignmentId)
        {
            var history = _projetsService.GetCommentHistory(assignmentId);
            return Json(new { history });
        }

        [HttpPost]
        public JsonResult SaveComment(int assignmentId, string comment, string UserName)
        {
            _projetsService.AddComment(assignmentId, comment, UserName);
            return Json(new { success = true });
        }

    }
}
