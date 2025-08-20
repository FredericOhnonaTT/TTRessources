using System;
using System.Collections.Generic;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TTRessources.Models;
using System.Globalization;
using TTRessources.Services;

namespace TTRessources.Controllers
{
    public class EmployeeController : Controller
    {
                
        private readonly EmployeeService _employeeService = new EmployeeService();

        

        // GET: Employee
        public ActionResult Index(int? userNumber = 0, string userName = "")
        {

          
            ViewBag.UserNumber = userNumber;

            ViewBag.UserName = userName;

            //userNumber = 592014;

            List<EmployeeModel> assignments = _employeeService.GetEmployeeAssignmentsTasks(userNumber.ToString());

            return View(assignments);
        }

    }
}