using Csharp_MVC_WebSite.Models;
using Csharp_MVC_WebSite.Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

using System.Web.Mvc;
using System.Web.Security;

namespace Csharp_MVC_WebSite.Controllers
{
    public class MemberController : Controller
    {
        private MemberService _service;
        public MemberController() {
            if (_service == null) { 
                _service = new MemberService();
            }
        }
        // GET: Member
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Authorize]
        public async Task<ActionResult> Details()
        {
            //DataTable members = await _service.getMemberList();
            List<MemberBean> list = await _service.getMemberList();
            
            return View(list);
        }

        [HttpPost]

        public async Task<ActionResult> GetAllMembers() {

            List<MemberBean> list = await _service.getMemberList();

            if (list == null || list.Count <= 0) { 
                return HttpNotFound();
            }
            return Json(list);
        }

        [AllowAnonymous]
        public ActionResult Login() { 
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Login(string memberid,string pwd) {

            bool isValid;

            try {
                MemberBean member = _service.LoginValid(memberid,pwd);
                FormsAuthentication.RedirectFromLoginPage(member.name,true);
                return RedirectToAction("Index", "Home");
                //isValid = _service.LoginValid(memberid, pwd);
            }
            catch(Exception ex) {
                isValid = false;
                ViewBag.ErrorMessage = ex.Message;

                return View();
            }

            //Random rnd = new Random();
            //if (rnd.Next(10) <= 5){
            //    ViewBag.Error = "隨機失敗機率";
            //    return View();
            //}

            //if (isValid) {
            //    FormsAuthentication.RedirectFromLoginPage(, true);
            //}

            //Session["User"] = "Test";
            
        }

        public ActionResult LogOut() { 
            FormsAuthentication.SignOut();
            Session.Remove("User");

            return RedirectToAction("Index", "Home");
        
        }
       

        // GET: Member/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Member/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Member/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Member/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here
                

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Member/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Member/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
