using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using TTRessources.Models;
using TTRessources.Services;
using Newtonsoft.Json;
using System.Linq;



namespace TTRessources.Controllers
{
    public class GestionnaireController : Controller
    {
        private readonly ProjetsService _projetsService;
        private readonly GestionnaireService _gestionnaireService;
        private readonly string _connectionString;


        public GestionnaireController()
        {
            _projetsService = new ProjetsService();
            _gestionnaireService = new GestionnaireService();
            _connectionString = ConfigurationManager.ConnectionStrings["BDTTRessource"].ConnectionString;
        }


        // PAGE PRINCIPALE
        [HttpGet]
        public ActionResult Index()
        {
            //int userNumber = 545591;
            //string userName = "Bernard Parent";
            int userNumber = Convert.ToInt32(Session["userNumber"] ?? 0);
            string userName = Session["userName"]?.ToString() ?? "";


            ViewBag.UserNumber = userNumber;
            ViewBag.UserName = userName;

            ViewBag.isAllowedToPageGestionnaire = _projetsService.GetSecurityToPage(userNumber, "Page Gestionnaire");

            return View();

        }

        [HttpGet]
        public JsonResult GetEmployesWithProjets(int userNumber, DateTime startDate, bool isWeekly)
        {                        
            var result = _gestionnaireService.GetEmployesWithProjetsDispo(userNumber, startDate, isWeekly);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetEmpJobTitleOptionsGestionnaire(int empNumber, int taskid, int currentUser, int projectId)
        {
            try
            {
                var result = _gestionnaireService.GetEmpJobTitleOptionsGestionnaire(empNumber, taskid, currentUser, projectId);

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
        public JsonResult UpdateEmployeeTasksGestionnaire(AddEmployeeRequest request)
        {
            try
            {
                var result = _gestionnaireService.UpdateEmployeeTasksGestionnaire(request);

                return Json(new
                {
                    success = true,
                    assignementId = result.AssignementId,
                    weeks = result.Weeks,
                    employeeTotal = result.EmployeeTotal,
                    oldEmployeeTotal = result.OldEmployeeTotal,
                    projectTotal = result.ProjectTotal,
                    oldProjectTotal = result.OldProjectTotal
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpPost]
        public JsonResult ApprouverTaches(ApprovalRequest request)
        {
            try
            {
                _gestionnaireService.ApprouverTaches(
                    request.EmpNumber,
                    request.ProjectId,
                    request.CurrentUserNumber,
                    request.CurrentUserName,
                    request.Tasks
                );

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }




















    }
}
