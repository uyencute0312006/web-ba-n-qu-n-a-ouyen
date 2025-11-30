using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_bán_quần_áo.Models;

namespace web_bán_quần_áo.Controllers
{
    public class BaseController : Controller
    {


        public ActionResult Index()
        {
            {
                var pmmodel = new PersonalMenuVM
                {
                    IsLoggedIn = Session["Username"] != null,
                    Username = Session["Username"]?.ToString(),
                    CartCount = (Session["Cart"] as List<CartItem>)?.Count ?? 0
                };

                ViewBag.pmmodel = pmmodel;
                return View();
            }
        }
    }
}
       
