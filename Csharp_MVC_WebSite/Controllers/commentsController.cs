using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Csharp_MVC_WebSite.EF;

namespace Csharp_MVC_WebSite.Controllers
{
    public class commentsController : Controller
    {
        private projectEntities db = new projectEntities();

        // GET: comments
        public async Task<ActionResult> Index()
        {
            var comment = db.comment.Include(c => c.MemberBean);
            return View(await comment.ToListAsync());
        }

        // GET: comments/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            comment comment = await db.comment.FindAsync(id);
            if (comment == null)
            {
                return HttpNotFound();
            }
            return View(comment);
        }

        // GET: comments/Create
        public ActionResult Create()
        {
            ViewBag.member = new SelectList(db.MemberBean, "memberid", "account");
            return View();
        }

        // POST: comments/Create
        // 若要避免過量張貼攻擊，請啟用您要繫結的特定屬性。
        // 如需詳細資料，請參閱 https://go.microsoft.com/fwlink/?LinkId=317598。
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "commentId,commentTime,contentBox,editTime,keynumber,status,type,member,identify")] comment comment)
        {
            if (ModelState.IsValid)
            {
                db.comment.Add(comment);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.member = new SelectList(db.MemberBean, "memberid", "account", comment.member);
            return View(comment);
        }

        // GET: comments/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            comment comment = await db.comment.FindAsync(id);
            if (comment == null)
            {
                return HttpNotFound();
            }
            ViewBag.member = new SelectList(db.MemberBean, "memberid", "account", comment.member);
            return View(comment);
        }

        // POST: comments/Edit/5
        // 若要避免過量張貼攻擊，請啟用您要繫結的特定屬性。
        // 如需詳細資料，請參閱 https://go.microsoft.com/fwlink/?LinkId=317598。
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "commentId,commentTime,contentBox,editTime,keynumber,status,type,member,identify")] comment comment)
        {
            if (ModelState.IsValid)
            {
                db.Entry(comment).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.member = new SelectList(db.MemberBean, "memberid", "account", comment.member);
            return View(comment);
        }

        // GET: comments/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            comment comment = await db.comment.FindAsync(id);
            if (comment == null)
            {
                return HttpNotFound();
            }
            return View(comment);
        }

        // POST: comments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            comment comment = await db.comment.FindAsync(id);
            db.comment.Remove(comment);
            await db.SaveChangesAsync();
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
