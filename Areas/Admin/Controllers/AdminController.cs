using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_bán_quần_áo.Models;

namespace web_bán_quần_áo.Areas.Admin.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin/Admin
        public ActionResult Index()
        {
            return View();
        }
        private MyStoreEntities db = new MyStoreEntities();

        
        }
    }

    
