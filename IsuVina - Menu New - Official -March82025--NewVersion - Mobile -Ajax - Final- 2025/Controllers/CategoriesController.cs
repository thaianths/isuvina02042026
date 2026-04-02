using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using IsuVina.Models;

namespace IsuVina.Controllers
{
    public class CategoriesController : Controller
    {
        private isuVinaEntities db = new isuVinaEntities();

        //Upload1
        // GET: Categories
        public ActionResult Index(int? id = 0)
        {
            //ViewBag.Text = "test";
            ViewBag.AllCategories = db.Material_Group.ToList();
            Session["Action"] = "Index";
            Session["Controller"] = "Categories";
            //ViewBag.Accounts = new SelectList(db.Sourcing_Group.Where(x => x.MaterialGroup == id), "SourcingGroup", "SourcingGroupName", string.Empty);
            ViewBag.Accounts = new SelectList(db.Categories.Where(x => x.MaterialGroupId == id), "Id", "NameEn", string.Empty);
            if (db.Material_Group.Where(x => x.id == id).FirstOrDefault() != null)
                ViewBag.MaterialGroupName = db.Material_Group.Where(x => x.id == id).FirstOrDefault().MaterialGroupNameNameEn.ToString();
            //ViewBag.Menu = db.Material_Group.ToList();
            if (TempData["MessageSuccess"] != null)
                ViewBag.Error = TempData["MessageSuccess"].ToString();
            //if (TempData["ProductCode"] != null)
            ViewBag.Material = id.ToString();
            return View();
        }







        //public ActionResult ProductCode(int? id)
        //{
        //    //ViewBag.Text = "test";
        //    Session["Action"] = "Index";
        //    Session["Controller"] = "Categories";
        //    TempData["ProductCode"] = id.ToString();
        //    ViewBag.Accounts = new SelectList(db.Categories.Where(x=>x.MaterialGroupId== id), "Id", "NameEn", string.Empty);
        //    return RedirectToAction("Index");
        //}
        //public ActionResult FileUpload(HttpPostedFileBase file,
        //                                         string name,
        //                                         string branch,
        //                                         string spec,
        //                                         string cmodel,
        //                                         string origin,
        //                                         string package,
        //                                         string Id,
        //                                         string Material,
        //                                         string noteEn,
        //                                         string noteKo,
        //                                         string noteVn,
        //                                         string Kocname,
        //                                         string Kobranch,
        //                                         string Kospec,
        //                                         string Kocmodel,
        //                                         string Koorigin,
        //                                         string Kopackage,
        //                                         string Vnname,
        //                                         string Vnbranch,
        //                                         string Vnspec,
        //                                         string Vncmodel,
        //                                         string Vnorigin,
        //                                         string Vnpackage)
        //{
        //    DateTime dt = DateTime.Now;
        //    string rd = dt.Year.ToString() +
        //                dt.Month.ToString() +
        //                dt.Minute.ToString() +
        //                dt.Second.ToString();
        //    string prday = DateTime.Now.ToString("M/d/yyyy");
        //    Product prd = new Product();

        //    prd.CategoryId = int.Parse(Id);
        //    if (file != null)
        //    prd.Image =rd + file.FileName.ToString();
        //    prd.NameEn = name;
        //    prd.branch = branch;    
        //    prd.spec = spec;    
        //    prd.cmodel = cmodel;
        //    prd.origin = origin;
        //    prd.package = package;
        //    prd.IdMaterialGroup = int.Parse(Material);
        //    prd.noteEn = noteEn;
        //    prd.noteKo = noteKo;
        //    prd.noteVn = noteVn;
        //    prd.ProductDate = prday;
        //    if (file != null)
        //    {
        //        string pic = System.IO.Path.GetFileName(file.FileName);
        //        string path = System.IO.Path.Combine(
        //                               Server.MapPath("~/Content/img"), rd+pic);
        //        file.SaveAs(path);
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            file.InputStream.CopyTo(ms);
        //            byte[] array = ms.GetBuffer();
        //        }
        //        db.Products.Add(prd);
        //        db.SaveChanges();
        //        ViewBag.Accounts = new SelectList(db.Categories.Where(x => x.MaterialGroupId == 1), "Id", "NameEn", string.Empty);
        //        ViewBag.Error = "T";
        //        TempData["MessageSuccess"] = "T";
        //    }

        //    return RedirectToAction("Index");
        //}

        public ActionResult FileUpload(HttpPostedFileBase file,
                              string name,
                              string branch,
                              string spec,
                              string cmodel,
                              string origin,
                              string package,
                              string Id,
                              string Material,
                              string noteEn,
                              string noteKo,
                              string noteVn,
                              string Kocname,
                              string Kobranch,
                              string Kospec,
                              string Kocmodel,
                              string Koorigin,
                              string Kopackage,
                              string Vnname,
                              string Vnbranch,
                              string Vnspec,
                              string Vncmodel,
                              string Vnorigin,
                              string Vnpackage)
        {
            try
            {
                DateTime dt = DateTime.Now;
                string rd = dt.Year.ToString() + dt.Month.ToString() + dt.Minute.ToString() + dt.Second.ToString();
                string prday = dt.ToString("M/d/yyyy");

                Product prd = new Product();

                // Chuyển đổi ID & Material
                if (!int.TryParse(Id, out int categoryId))
                    throw new Exception("Invalid Category ID.");

                if (!int.TryParse(Material, out int materialId))
                    throw new Exception("Invalid Material Group ID.");

                prd.CategoryId = categoryId;
                prd.IdMaterialGroup = materialId;

                if (file != null)
                {
                    prd.Image = rd + Path.GetFileName(file.FileName);
                }

                prd.NameEn = name;
                prd.branch = branch;
                prd.spec = spec;
                prd.cmodel = cmodel;
                prd.origin = origin;
                prd.package = package;
                prd.noteEn = noteEn;
                prd.noteKo = noteKo;
                prd.noteVn = noteVn;
                prd.ProductDate = prday;

                if (file != null)
                {
                    string pic = Path.GetFileName(file.FileName);
                    string path = Path.Combine(Server.MapPath("~/Content/img"), rd + pic);
                    file.SaveAs(path);

                    // Optional: Đọc dữ liệu nhị phân nếu cần
                    using (MemoryStream ms = new MemoryStream())
                    {
                        file.InputStream.CopyTo(ms);
                        byte[] array = ms.ToArray(); // hiện chưa dùng
                    }
                }

                db.Products.Add(prd);
                db.SaveChanges();

                ViewBag.Accounts = new SelectList(db.Categories.Where(x => x.MaterialGroupId == 1), "Id", "NameEn", string.Empty);
                ViewBag.Error = "T";
                TempData["MessageSuccess"] = "T";
            }
            catch (Exception ex)
            {
                // Ghi log nếu cần hoặc hiển thị ra thông báo lỗi đơn giản
                ViewBag.Error = "Upload failed: " + ex.Message;
                TempData["MessageSuccess"] = "F";
            }

            return RedirectToAction("Index");
        }

        public ActionResult Upload2()
        {
            //ViewBag.Text = "test";
            Session["Action"] = "Upload2";
            Session["Controller"] = "Categories";
            return View();
        }
        public ActionResult Upload3()
        {
            //ViewBag.Text = "test";
            Session["Action"] = "Upload2";
            Session["Controller"] = "Categories";
            return View();
        }
        public ActionResult Upload4()
        {
            //ViewBag.Text = "test";
            Session["Action"] = "Upload2";
            Session["Controller"] = "Categories";
            return View();
        }
        public ActionResult CustomerHistory()
        {
            Session["Action"] = "CustomerHistory";
            Session["Controller"] = "Categories";
            var ListProducts =(from p in db.Product_Customer
              join c in db.Products on p.ProductId equals c.Id
              join d in db.Customers on p.CustomerId equals d.Id
              select new CustomerHistory
              {
              user = d.user,
              product = c.NameEn,
              PurchaseDate = (DateTime)p.PurchaseDate,
              Quantity = (int)p.Quantity
             }).ToList();
            return View(ListProducts);
        }
        
        // GET: Categories/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // GET: Categories/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,NameVN,NameEn,NameKorean")] Category category)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(category);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(category);
        }

        // GET: Categories/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // POST: Categories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,NameVN,NameEn,NameKorean")] Category category)
        {
            if (ModelState.IsValid)
            {
                db.Entry(category).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(category);
        }

        // GET: Categories/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Category category = db.Categories.Find(id);
            db.Categories.Remove(category);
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
