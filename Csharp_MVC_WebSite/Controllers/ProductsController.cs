using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Csharp_MVC_WebSite.EF;
using System.Transactions;
using System.Runtime.CompilerServices;
using Csharp_MVC_WebSite.Service;
using System.Threading.Tasks;

namespace Csharp_MVC_WebSite.Controllers
{
    public class ProductsController : Controller
    {
        private projectEntities db = new projectEntities();
        private ImageService _imgserive = new ImageService();

        // GET: Products
        public ActionResult Index()
        {
            return View(db.Product.ToList());
        }

        public ActionResult ProductList()
        {
            return View(db.Product.ToList());
        }

        public ActionResult Empty() {
            return View();
        
        }

        // GET: Products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Product.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // GET: Products/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        // 若要避免過量張貼攻擊，請啟用您要繫結的特定屬性。
        // 如需詳細資料，請參閱 https://go.microsoft.com/fwlink/?LinkId=317598。
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "brandno,brandname,producttype,productno,productname,productseries,productcategory,skintype,productprice,imagepath,identify,productstatus,status,stock")] Product product)
        {
            if (ModelState.IsValid)
            {
                db.Product.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(product);
        }

        // GET: Products/Edit/5
        [Authorize]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Product.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Products/Edit/5
        // 若要避免過量張貼攻擊，請啟用您要繫結的特定屬性。
        // 如需詳細資料，請參閱 https://go.microsoft.com/fwlink/?LinkId=317598。
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "brandno,brandname,producttype,productno,productname,productseries,productcategory,skintype,productprice,imagepath,identify,productstatus,status,stock")] Product product, HttpPostedFileBase imageFile)//, HttpPostedFileBase test, HttpFileCollection imageFile HttpPostedFileBase
        {
            //var image = imageFile;
            var test = imageFile;
            //var files = Request.Files;
            //HttpPostedFileBase test = files[0];

            if ( ModelState.IsValid)//ModelState.IsValid
            {
                try
                {
                    //string dir = Directory.GetCurrentDirectory();
                    test.SaveAs(Path.Combine(@"C:\Users\armya\Desktop\PIC\Upload", string.Format($"{Guid.NewGuid()}.jpg")));

                    using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        //加入圖片上傳邏輯
                        int imgid=await _imgserive.SaveImage(test);
                        if (imgid <= 0) {

                            throw new Exception("save image fail");
                        }

                        db.Entry(product).State = EntityState.Modified;
                        product.imagepath = imgid;
                        await db.SaveChangesAsync();
                        scope.Complete();
                    }
                    return RedirectToAction("Index");


                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message);

                }

            }
            return View(product);
        }

        // GET: Products/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Product.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Product.Find(id);
            db.Product.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
