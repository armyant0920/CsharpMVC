using Csharp_MVC_WebSite.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Csharp_MVC_WebSite.Controllers
{
    public class ImageController : Controller
    {
        private ImageService _service;
        public ImageController() {
            if (_service == null) { 
                _service =new ImageService();
            }               
        }
        
        public async Task<ActionResult> GetImage(int id)
        {
            byte[] imageData = await _service.GetImage(id);


            if (imageData == null || imageData.Length <= 0)
            {
                //return HttpNotFound();              
                string defaultImagePath = Server.MapPath(ConfigurationManager.AppSettings["NOIMAGE"]);
                imageData = System.IO.File.ReadAllBytes(defaultImagePath);
                return File(imageData, "image/jpeg");
            }

            return File(imageData, "image/jpeg");      
        
        }

        // GET: Image
        public ActionResult Index()
        {
            return View();
        }

        // GET: Image/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Image/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Image/Create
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

        // GET: Image/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Image/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here
                //_service.

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Image/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Image/Delete/5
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
