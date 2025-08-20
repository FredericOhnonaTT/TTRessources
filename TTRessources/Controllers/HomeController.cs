using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using TTRessources.Models;
using TTRessources.Services;
using System.Security.Principal;


namespace TTRessources.Controllers
{
    public class HomeController : Controller
    {
        private readonly HomeService _homeService = new HomeService();
          
 
        public ActionResult Index()
        {
            string userName;
            int userNumber;

            if (Session["IsImpersonating"] != null && (bool)Session["IsImpersonating"])
            {
                userName = Session["userName"]?.ToString() ?? "";
                userNumber = Convert.ToInt32(Session["userNumber"] ?? 0);
            }
            else
            {
                string windowsUserName = User.Identity.IsAuthenticated ? User.Identity.Name : Environment.UserName;
                var rawName = windowsUserName.Replace(".", " ").Replace("TT\\", "");
                TextInfo textInfo = new CultureInfo("fr-FR", false).TextInfo;

                userName = textInfo.ToTitleCase(rawName.ToLower());
                var email = windowsUserName.Replace("TT\\", "") + "@tetratech.com";
                userNumber = _homeService.returnEmpNumber(email);

                Session["userName"] = userName;
                Session["userNumber"] = userNumber;
                Session["IsImpersonating"] = false;
            }

            ViewBag.UserName = userName;
            ViewBag.UserNumber = userNumber;

            return View();
        }

        [HttpPost]
        public ActionResult SwitchUser(string newUser)
        {                      
            var name = _homeService.returnEmpName(newUser)?.Replace("\"", ""); // Suppression des guillemets
            int userNumber = int.Parse(newUser);

            Session["userName"] = name;
            Session["userNumber"] = userNumber;
            
            ViewBag.UserName = Session["userName"];
            ViewBag.UserNumber = Session["userNumber"];
            Session["IsImpersonating"] = true;
            //return Json(name, JsonRequestBehavior.AllowGet);
            return Json(new { success = true });
        }

        [HttpPost]
        public ActionResult StopImpersonation()
        {
            // Supprimer la session de personnification
            Session.Remove("userName");
            Session.Remove("userNumber");
            Session["IsImpersonating"] = false;

            return RedirectToAction("Index", "Home");
        }
                      
    }
}


