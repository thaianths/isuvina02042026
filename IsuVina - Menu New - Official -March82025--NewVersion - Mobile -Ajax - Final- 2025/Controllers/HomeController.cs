using IsuVina.Models;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.Services.Description;
using System.Web.UI.WebControls;

namespace IsuVina.Controllers
{
    public class HomeController : Controller
    {

        isuVinaEntities db = new isuVinaEntities();
        [HttpGet]
        public ActionResult Index()
        {
            Session["Action"] = "Index";
            Session["Controller"] = "Home";
            int IdConstruction = 7;
            ListCommon cm = new ListCommon();
            cm.lstConstruction = db.Products.Where(x=>x.CategoryId== IdConstruction).ToList();
            cm.lstRecentProduct = db.Products.ToList();
            if (Session["lang"] == null)
            Session["lang"] = "en";
            return View(cm);
        }

        [HttpGet]
        public ActionResult TestDeviceMobile()
        {
            Session["Action"] = "TestDeviceMobile";
            Session["Controller"] = "Home";
            int IdConstruction = 7;
            if (TempData["Mobile"]!=null)
            ViewBag.Mobile = TempData["Mobile"].ToString();
            ListCommon cm = new ListCommon();
            cm.lstConstruction = db.Products.Where(x => x.CategoryId == IdConstruction).ToList();
            cm.lstRecentProduct = db.Products.ToList();
            if (Session["lang"] == null)
                Session["lang"] = "en";
            return View(cm);
        }

        public ActionResult TestDeviceMobile1()
        {
            Session["Action"] = "Index";
            Session["Controller"] = "Home";
            int IdConstruction = 7;
            ListCommon cm = new ListCommon();
            cm.lstConstruction = db.Products.Where(x => x.CategoryId == IdConstruction).ToList();
            cm.lstRecentProduct = db.Products.ToList();
            if (Session["lang"] == null)
                Session["lang"] = "en";
            return View(cm);
        }
        //public string changeLang(string lang)
        //{
        //    if (lang == null)
        //        lang = "en";
        //    Session["lang"] = lang;
        //    return lang;
        //}
        public ActionResult Innovation()
        {
            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "Innovation";
            Session["Controller"] = "Home";
            return View();
        }
        [HttpGet]
        public ActionResult Production()
        {
            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "Production";
            Session["Controller"] = "Home";
            int IdConstruction = 18;
            ListCommon cm = new ListCommon();
            cm.lstConstruction = db.Products.Where(x => x.CategoryId == IdConstruction).ToList();
            cm.lstRecentProduct = db.Products.ToList();
            if (Session["lang"] == null)
                Session["lang"] = "en";
            return View(cm);
        }
        [HttpGet]
        public ActionResult History_Company()
        {
            Session["Action"] = "History_Company";
            Session["Controller"] = "Home";
            return View();
        }
        [HttpGet]
        public ActionResult TestDevices()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Mobile()
        {

            return View();
        }
        [HttpGet]
        public ActionResult Tablet()
        {

            return View();
        }
        [HttpGet]
        public ActionResult Television()
        {

            return View();
        }

        [HttpGet]
        public ActionResult HistoryCompany()
        {
            Session["Action"] = "HistoryCompany";
            Session["Controller"] = "Home";
            return View();
        }
        public ActionResult Location()
        {

            return View();
        }
        public ActionResult Career()
        {
            Session["Action"] = "Career";
            return View();
        }
        
        [HttpGet]
        public ActionResult SendMail(String MailAddress,
                                     String MailSubject, 
                                     String MailBody,
                                     String PathFile)
        {
            try
            {
                Session["Action"] = "SendMail";
                Session["parameter"] = MailAddress;
                Session["CategoryId"] = MailSubject;
                Session["parameter1"] = MailBody;
                MailMessage message = new MailMessage();
                SmtpClient smtp = new SmtpClient();
                message.From = new MailAddress(MailAddress);
                message.To.Add(new MailAddress("isuvinacompany@gmail.com"));
                message.Subject = MailSubject;
                message.IsBodyHtml = true; 
                message.Body ="From: " + message.From + "<br>" +  MailBody;
                smtp.Port = 587;
                smtp.Host = "smtp.gmail.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                if (PathFile != null)
               {
                System.Net.Mail.Attachment attachment;
                attachment = new System.Net.Mail.Attachment(PathFile);
                message.Attachments.Add(attachment);

              }
                smtp.Credentials = new NetworkCredential("thaianxg@gmail.com", "w y f m r f j y g l b l a l j d");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.ToString());
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult SendMail(IsuVina.Models.MailModel objModelMail, HttpPostedFileBase fileUploader)
        {
            if (!string.IsNullOrEmpty(objModelMail.To))
            {
                string from = objModelMail.To; //example:- sourabh9303@gmail.com  
                using (MailMessage mail = new MailMessage(from, "isuvinacompany@gmail.com"))
                {
                    mail.Subject = objModelMail.Subject;
                    mail.Body = "From: " + from + "<br>" + objModelMail.Body;
                    
                    if (fileUploader != null)
                    {
                        string fileName = Path.GetFileName(fileUploader.FileName);
                        mail.Attachments.Add(new Attachment(fileUploader.InputStream, fileName));
                    }
                    mail.IsBodyHtml = true;
                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = "smtp.gmail.com";
                    smtp.EnableSsl = true;
                    NetworkCredential networkCredential = new NetworkCredential("thaianxg@gmail.com", "w y f m r f j y g l b l a l j d");
                    smtp.UseDefaultCredentials = true;
                    smtp.Credentials = networkCredential;
                    smtp.Port = 587;
                    smtp.Send(mail);
                    //ViewBag.Message = "Sent";
                    Session["parameter1"] = "Sent";
                    return RedirectToAction("JobDetail");
                }
            }
            else
            {
                return RedirectToAction("JobDetail");
            }
        }
        public ActionResult NotFound()
        {
            Session["Action"] = "NotFound";
            Response.StatusCode = 404;
            //SendMail();
            return View();
        }
        public ActionResult HandleLangugeMobile (string id,
                                                string act)
        {
            if (id == null)
                id = "en";
            Session["lang"] = id;
            return View(act.ToString());
        }
        public ActionResult HandleLanguge(string id)
        {
                if (id == null)
                id = "en";
                Session["lang"] = id;
            if ((String)Session["Action"] == "Product_detail")
            {
                if (Session["parameter"] == null)
                {
                    return RedirectToAction("Product_detail", new {  CategoryId = (int)Session["CategoryId"] });
                }
                else if (Session["CategoryId"] == null)
                {
                    return RedirectToAction("Product_detail", new { id = (int)Session["parameter"]});

                }
                else
                {
                    return RedirectToAction("Product_detail", new { id = (int)Session["parameter"], CategoryId = (int)Session["CategoryId"] , MatGroup = (int)Session["parameter1"] });

                }
            }
             if ((String)Session["Action"] == "TestDeviceMobile")
            {
                TempData["Mobile"] = "T";
                return RedirectToAction("TestDeviceMobile");

            }
            if ((String)Session["Action"] == "Innovation")
            {
                return RedirectToAction("Innovation");

            }
            if ((String)Session["Action"] == "Contact")
            {
                return RedirectToAction("Contact");
            }
            if ((String)Session["Action"] == "Index" && (String)Session["Controller"]=="Home")
            {
                return RedirectToAction("Index","Home");
            }
            if ((String)Session["Action"] == "Production" && (String)Session["Controller"] == "Home")
            {
                return RedirectToAction("Production", "Home");
            }
            if ((String)Session["Action"] == "Product")
            {
                return RedirectToAction("Product");
            }


            //if ((String)Session["Action"] == "Category")
            //{
            //    if(Session["parameter"]!=null)
            //    return RedirectToAction("Category", new { id = (int)Session["parameter"] });
            //    return RedirectToAction("Category");

            //}
            if ((String)Session["Action"] == "Category")
            {
                if (Session["parameter"] != null)
                    return RedirectToAction("Category", new { id = (int)Session["parameter1"] , SubId1 = (int)Session["parameter"] });
                return RedirectToAction("Category");

            }

            if ((String)Session["Action"] == "CategoryRecent")
            {
                if (Session["parameter"] != null)
                    return RedirectToAction("CategoryRecent", new { id = (int)Session["parameter1"], SubId1 = (int)Session["parameter"] });
                return RedirectToAction("CategoryRecent");

            }









            if ((String)Session["Action"] == "Contact")
            {
                return RedirectToAction("Contact");
            }
            if ((String)Session["Action"] == "Login")
            {
                return RedirectToAction("Login");
            }
            if ((String)Session["Action"] == "CartList")
            {
               if(Session["parameter"]!=null)
                return RedirectToAction("CartList", new { id = (int)Session["parameter"] });
                return RedirectToAction("CartList");

            }
            if ((String)Session["Action"] == "MyAccount")
            {

                return RedirectToAction("MyAccount");
            }
            if ((String)Session["Action"] == "AboutMe")
            {

                return RedirectToAction("AboutMe");
            }
            if ((String)Session["Action"] == "About")
            {

                return RedirectToAction("About");
            }
            if ((String)Session["Action"] == "NotFound")
            {

                return RedirectToAction("NotFound");
            }
            if ((String)Session["Action"] == "Error")
            {

                return RedirectToAction("Error");
            }
            if ((String)Session["Action"] == "Index" && (String)Session["Controller"] == "Categories")
            {
                return RedirectToAction("Index","Categories");
            }
            if ((String)Session["Action"] == "CustomerHistory")
            {

                return RedirectToAction("CustomerHistory","Categories");
            }
            if ((String)Session["Action"] == "Recruitment")
            {

                return RedirectToAction("Recruitment");
            }
            if ((String)Session["Action"] == "Career")
            {

                return RedirectToAction("Career");
            }
            if ((String)Session["Action"] == "Customer")
            {

                return RedirectToAction("Customer");
            }
            if ((String)Session["Action"] == "Newest")
            {
                if(Session["parameter"]!=null)
                return RedirectToAction("Newest", new { id = (int)Session["parameter"] });
                return RedirectToAction("Newest");

            }
            if ((String)Session["Action"] == "Popular")
            {
                if (Session["parameter"] != null)
                    return RedirectToAction("Popular", new { id = (int)Session["parameter"] });
                return RedirectToAction("Popular");

            }
            if ((String)Session["Action"] == "JobDetail")
            {
                if (Session["parameter"] != null)
                    return RedirectToAction("JobDetail", new { id = (int)Session["parameter"] });
                return RedirectToAction("JobDetail");

            }
            if (((String)Session["Action"] == "Index") && ((String)Session["Controller"] == "Categories"))
            {

                return RedirectToAction("Index", "Categories");
            }
            if ((String)Session["Action"] == "Search_Category")
            {
                if (Session["parameter"] != null)
                    return RedirectToAction("Search_Category", new { Name = (String)Session["parameter"] });
                return RedirectToAction("Search_Category");

            }
            if ((String)Session["Action"] == "HistoryCompany")
            {
                RedirectToAction("HistoryCompany");

            }
            if ((String)Session["Action"] == "Logout")
            {
                return RedirectToAction("Login","Home");
            }
            if ((String)Session["Action"] == "MRO")
            {
                return RedirectToAction("MRO", "Home");
            }
            if ((String)Session["Action"] == "Print3D")
            {
                return RedirectToAction("Print3D", "Home");
            }
            if ((String)Session["Action"] == "Vision")
            {
                return RedirectToAction("Vision", "Home");
            }
            if ((String)Session["Action"] == "Construction")
            {
                return RedirectToAction("Construction", "Home");
            }
            if ((String)Session["Action"] == "Overview")
            {
                return RedirectToAction("Overview", "Home");
            }
            //if ((String)Session["Action"] == "Customer")
            //{
            //    return RedirectToAction("Customer", "Home");
            //}

            //Session["parameter"] = MailAddress;
            //Session["CategoryId"] = MailSubject;
            //Session["parameter1"] = MailBody;
            if ((String)Session["Action"] == "SendMail")
            {
                if (Session["parameter"] == null)
                {
                    return RedirectToAction("SendMail", new { MailSubject = (int)Session["CategoryId"], MailBody = (int)Session["parameter1"] });
                }
                else if (Session["CategoryId"] == null)
                {
                    return RedirectToAction("SendMail", new { MailAddress = (int)Session["parameter"], MailBody = (int)Session["parameter1"] });

                }
                else if (Session["parameter1"] == null)
                {
                    return RedirectToAction("SendMail", new { MailAddress = (int)Session["parameter"], MailSubject = (int)Session["CategoryId"] });

                }
                else
                {
                    return RedirectToAction("Product_detail", new { MailAddress = (int)Session["parameter"], MailSubject = (int)Session["CategoryId"], MailBody = (int)Session["parameter1"] });

                }
            }
            // Dang debug loi 
            return View();
        }
        public ActionResult Contact()
        {
            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "Contact";
            return View();
        }
        public ActionResult Product()
        {
            Session["Action"] = "Product";
            //var list = db.Products.ToList();
            return View(this.GetPrdduct(1));

        }
        public ActionResult Product1()
        {
            Session["Action"] = "Product";
            //var list = db.Products.ToList();
            return View(this.GetPrdduct(1));

         }
        //public ActionResult Product2(int Id = 5)
        //{
        //    Session["Action"] = "Product";
        //    ViewBag.CategoriesId = Id;
        //    //var list = db.Products.ToList();
        //    return View(this.GetPrdduct2(Id,1));

        //}
        //[HttpPost]
        //public ActionResult Product2(int Id = 5,int currentPageIndex = 1)
        //{
        //    List<Product> products;
        //    ViewBag.CategoriesId = Id;
        //    try
        //    {
        //        if (currentPageIndex > PageModel.PageCount)
        //            currentPageIndex = PageModel.PageCount;
        //        if (currentPageIndex == 0)
        //            currentPageIndex = 1;
        //        products = this.GetPrdduct2(Id, currentPageIndex);
        //        ViewBag.TableIndex = currentPageIndex;
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.error = ex;
        //        return View("Error");

        //    }
        //    return View(products);
        //}
        //private List<Product> GetPrdduct2(int Id,int currentPage)
        //{
        //    int maxRows = 6;
        //    //int id = 5;
        //    List<Product> products = new List<Product>();
        //    products = (from product in db.Products
        //                where product.CategoryId == 5
        //                select product
        //                ).OrderBy(product => product.Id).Skip((currentPage - 1) * maxRows).Take(maxRows).ToList();
        //    double pageCount = (double)((decimal)db.Products.Where(x => x.CategoryId == 5).Count() / Convert.ToDecimal(maxRows));
        //    PageModel.PageCount = (int)Math.Ceiling(pageCount);
        //    PageModel.CurrentPageIndex = currentPage;
        //    return products;
        //}
        [HttpPost]
        public ActionResult Product1(int currentPageIndex = 1)
        {
            List<Product> products;
            try
            {
                if (currentPageIndex > PageModel.PageCount)
                    currentPageIndex = PageModel.PageCount;
                if (currentPageIndex == 0)
                    currentPageIndex = 1;
                products = this.GetPrdduct(currentPageIndex);
                ViewBag.TableIndex = currentPageIndex;
            }
            catch (Exception ex)
            {
                ViewBag.error = ex;
                return View("Error");

            }
            return View(products);
        }
        [HttpPost]
        public ActionResult Product(int currentPageIndex = 1)
        {
            List<Product> products;
            try
            {
                    if (currentPageIndex>PageModel.PageCount)
                    currentPageIndex = PageModel.PageCount;
                    if (currentPageIndex == 0)
                    currentPageIndex = 1;
                    products = this.GetPrdduct(currentPageIndex);
                    ViewBag.TableIndex = currentPageIndex;   
            }
            catch (Exception ex)
            {
                ViewBag.error = ex;
                return View("Error");

            }
            return View(products);
        }
        private List<Product> GetPrdduct(int currentPage)
        {
            int maxRows =3;
            //int id = 5;
            List<Product> products = new List<Product>();
            products = (from product in db.Products
                        select product 
                        ).OrderBy(product => product.Id).Skip((currentPage - 1) * maxRows).Take(maxRows).ToList();
            double pageCount = (double)((decimal)db.Products.Count() / Convert.ToDecimal(maxRows));
            PageModel.PageCount = (int)Math.Ceiling(pageCount);
            PageModel.CurrentPageIndex = currentPage;
            return products;
        }
        //private List<Product> GetPrdduct2(int currentPage)
        //{
        //    int maxRows = 3;
        //    //int id = 5;
        //    List<Product> products = new List<Product>();
        //    products = (from product in db.Products
        //                where product.CategoryId == 5
        //                select product
        //                ).OrderBy(product => product.Id).Skip((currentPage - 1) * maxRows).Take(maxRows).ToList();
        //    double pageCount = (double)((decimal)db.Products.Where(x => x.CategoryId == 5).Count() / Convert.ToDecimal(maxRows));
        //    PageModel.PageCount = (int)Math.Ceiling(pageCount);
        //    PageModel.CurrentPageIndex = currentPage;
        //    return products;
        //}
        //[ValidateInput(false)]
        //public ActionResult Category(int? Id)
        //{
        //    Session["Action"] = "Category";
        //    Session["parameter"] = Id;
        //    var list = db.Products.Where(x => x.CategoryId == Id).ToList();
        //    return View(list);
        //}
        [ValidateInput(false)]
        [HttpGet]
        public ActionResult Category(int? Id,
                                     int? SubId1,
                                     int SubId2 = 0)
        {

            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "Category";
            if (SubId1 == null) return View("Error");
            Session["parameter"] = SubId1;
            Session["parameter1"] = Id;
            //ViewBag.CategoriesId = Id;
            //var list = db.Products.Where(x => x.CategoryId == Id).ToList();
            //return View(list);
            ViewBag.Categories = db.Categories.Where(x=>x.MaterialGroupId== Id).ToList();
            ViewBag.MateralGroup = Id.ToString();

            return View(this.GetCategory(SubId1, 1));
        }

        [ValidateInput(false)]
        [HttpGet]
        public ActionResult Category1(int? Id,
                                     int? SubId1,
                                     int SubId2 = 0)
        {
            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "Category";
            if (SubId1 == null) return View("Error");
            Session["parameter"] = SubId1;
            Session["parameter1"] = Id;
            //ViewBag.CategoriesId = Id;
            //var list = db.Products.Where(x => x.CategoryId == Id).ToList();
            //return View(list);
            ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == Id).ToList();
            ViewBag.MateralGroup = Id.ToString();

            return View(this.GetCategory1(Id, 1));
        }





        [ValidateInput(false)]
        [HttpGet]
        public ActionResult CategoryRecent(int? Id,
                                    int? SubId1,
                                    int SubId2 = 0)
        {
            Session["Action"] = "CategoryRecent";
            if (SubId1 == null) return View("Error");
            Session["parameter"] = SubId1;
            Session["parameter1"] = Id;
            //ViewBag.CategoriesId = Id;
            //var list = db.Products.Where(x => x.CategoryId == Id).ToList();
            //return View(list);
            ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == Id).ToList();
            ViewBag.MateralGroup = Id.ToString();

            return View(this.GetCategory(SubId1, 1));
        }


        [ValidateInput(false)]
        [HttpGet]
        public ActionResult CategoryNewest(int? Id,
                                    int? SubId1,
                                    int SubId2 = 0)
        {
            Session["Action"] = "CategoryRecent";
            if (SubId1 == null) return View("Error");
            Session["parameter"] = SubId1;
            Session["parameter1"] = Id;
            //ViewBag.CategoriesId = Id;
            //var list = db.Products.Where(x => x.CategoryId == Id).ToList();
            //return View(list);
            ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == Id).ToList();
            ViewBag.MateralGroup = Id.ToString();

            return View(this.GetCategory(SubId1, 1));
        }

        [ValidateInput(false)]
        [HttpGet]
        public ActionResult CategoryPopular(int? Id,
                                   int? SubId1,
                                   int SubId2 = 0)
        {
            Session["Action"] = "CategoryRecent";
            if (SubId1 == null) return View("Error");
            Session["parameter"] = SubId1;
            Session["parameter1"] = Id;
            //ViewBag.CategoriesId = Id;
            //var list = db.Products.Where(x => x.CategoryId == Id).ToList();
            //return View(list);
            ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == Id).ToList();
            ViewBag.MateralGroup = Id.ToString();

            return View(this.GetCategoryPopular(SubId1, 1));
        }








        //recent product
        //[ValidateInput(false)]
        //[HttpGet]
        //public ActionResult Category(int? Id,
        //                            int? SubId1,
        //                            int SubId2,
        //                            int SubId3 = 0)
        //{
        //    Session["Action"] = "Category";
        //    if (SubId1 == null) return View("Error");
        //    Session["parameter"] = SubId1;
        //    Session["parameter1"] = Id;
        //    //ViewBag.CategoriesId = Id;
        //    //var list = db.Products.Where(x => x.CategoryId == Id).ToList();
        //    //return View(list);
        //    ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == Id).ToList();
        //    ViewBag.MateralGroup = Id.ToString();

        //    return View(this.GetCategory(SubId1, 1, SubId3));
        //}



        //public ActionResult Category1(int Id = 5)
        //{
        //    Session["Action"] = "Product";
        //    ViewBag.CategoriesId = Id;
        //    //var list = db.Products.ToList();
        //    return View(this.GetPrdduct2(Id, 1));

        //}
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult Category(int? Id ,
                                    string MaterialGroup,
                                    int currentPageIndex = 1)
        {

            int m = int.Parse(MaterialGroup); 
            List <Product> products;
            ViewBag.CategoriesId = Id;
            try
            {
                if (currentPageIndex > PageModel.PageCount)
                    currentPageIndex = PageModel.PageCount;
                if (currentPageIndex == 0)
                    currentPageIndex = 1;
                products = this.GetCategory(Id, currentPageIndex);
                ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == m).ToList();
                ViewBag.TableIndex = currentPageIndex;
                ViewBag.MateralGroup = MaterialGroup;   
            }
            catch (Exception ex)
            {
                ViewBag.error = ex;
                return View("Error");

            }
            return View(products);
        }

        [ValidateInput(false)]
        [HttpPost]
        public ActionResult Category1(int? Id,
                                   string MaterialGroup,
                                   int currentPageIndex = 1)
        {

            int m = int.Parse(MaterialGroup);
            List<Product> products;
            ViewBag.CategoriesId = Id;
            try
            {
                if (currentPageIndex > PageModel.PageCount)
                    currentPageIndex = PageModel.PageCount;
                if (currentPageIndex == 0)
                    currentPageIndex = 1;
                products = this.GetCategory1(Id, currentPageIndex);
                ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == m).ToList();
                ViewBag.TableIndex = currentPageIndex;
                ViewBag.MateralGroup = MaterialGroup;
            }
            catch (Exception ex)
            {
                ViewBag.error = ex;
                return View("Error");

            }
            return View(products);
        }




        [ValidateInput(false)]
        [HttpPost]
        public ActionResult CategoryRecent(int? Id,
                                    string MaterialGroup,
                                    int currentPageIndex = 1)
        {

            int m = int.Parse(MaterialGroup);
            List<Product> products;
            ViewBag.CategoriesId = Id;
            try
            {
                if (currentPageIndex > PageModel.PageCount)
                    currentPageIndex = PageModel.PageCount;
                if (currentPageIndex == 0)
                    currentPageIndex = 1;
                products = this.GetCategoryRecent(Id, currentPageIndex);
                ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == m).ToList();
                ViewBag.TableIndex = currentPageIndex;
                ViewBag.MateralGroup = MaterialGroup;
            }
            catch (Exception ex)
            {
                ViewBag.error = ex;
                return View("Error");

            }
            return View(products);
        }


        [ValidateInput(false)]
        [HttpPost]
        public ActionResult CategoryPopular(int? Id,
                                 string MaterialGroup,
                                 int currentPageIndex = 1)
        {

            int m = int.Parse(MaterialGroup);
            List<Product> products;
            ViewBag.CategoriesId = Id;
            try
            {
                if (currentPageIndex > PageModel.PageCount)
                    currentPageIndex = PageModel.PageCount;
                if (currentPageIndex == 0)
                    currentPageIndex = 1;
                products = this.GetCategoryRecent(Id, currentPageIndex);
                ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == m).ToList();
                ViewBag.TableIndex = currentPageIndex;
                ViewBag.MateralGroup = MaterialGroup;
            }
            catch (Exception ex)
            {
                ViewBag.error = ex;
                return View("Error");

            }
            return View(products);
        }


        [ValidateInput(false)]
        [HttpPost]
        public ActionResult CategoryNewest(int? Id,
                                   string MaterialGroup,
                                   int currentPageIndex = 1)
        {

            int m = int.Parse(MaterialGroup);
            List<Product> products;
            ViewBag.CategoriesId = Id;
            try
            {
                if (currentPageIndex > PageModel.PageCount)
                    currentPageIndex = PageModel.PageCount;
                if (currentPageIndex == 0)
                    currentPageIndex = 1;
                products = this.GetCategoryNewest(Id, currentPageIndex);
                ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == m).ToList();
                ViewBag.TableIndex = currentPageIndex;
                ViewBag.MateralGroup = MaterialGroup;
            }
            catch (Exception ex)
            {
                ViewBag.error = ex;
                return View("Error");

            }
            return View(products);
        }


        [ValidateInput(false)]
        private List<Product> GetCategory(int? Id, int currentPage)
        {
            int maxRows = 9;
            //int id = 5;
            List<Product> products = new List<Product>();
            products = (from product in db.Products
                        where product.CategoryId == Id
                        select product
                        ).OrderBy(product => product.Id).Skip((currentPage - 1) * maxRows).Take(maxRows).ToList();
            double pageCount = (double)((decimal)db.Products.Where(x => x.CategoryId == Id).Count() / Convert.ToDecimal(maxRows));
            PageModel.PageCount = (int)Math.Ceiling(pageCount);
            PageModel.CurrentPageIndex = currentPage;
            return products;
        }

        [ValidateInput(false)]
        private List<Product> GetCategory1(int? Id, int currentPage)
        {
            int maxRows = 9;
            //int id = 5;
            List<Product> products = new List<Product>();
            products = (from product in db.Products
                        where product.IdMaterialGroup == Id
                        select product
                        ).OrderBy(product => product.Id).Skip((currentPage - 1) * maxRows).Take(maxRows).ToList();
            double pageCount = (double)((decimal)db.Products.Where(x => x.IdMaterialGroup == Id).Count() / Convert.ToDecimal(maxRows));
            PageModel.PageCount = (int)Math.Ceiling(pageCount);
            PageModel.CurrentPageIndex = currentPage;
            return products;
        }



        [ValidateInput(false)]
        private List<Product> GetCategoryRecent(int? Id, int currentPage)
        {
            int maxRows = 3;
            //int id = 5;
            List<Product> products = new List<Product>();
            products = (from product in db.Products
                        where product.CategoryId == Id
                        select product
                        ).OrderBy(product => product.Id).Skip((currentPage - 1) * maxRows).Take(maxRows).ToList();
            double pageCount = (double)((decimal)db.Products.Where(x => x.CategoryId == Id).Count() / Convert.ToDecimal(maxRows));
            PageModel.PageCount = (int)Math.Ceiling(pageCount);
            PageModel.CurrentPageIndex = currentPage;
            return products;
        }

        [ValidateInput(false)]
        private List<Product> GetCategoryNewest(int? Id, int currentPage)
        {
            int maxRows = 3;
            //int id = 5;
            List<Product> products = new List<Product>();
            products = (from product in db.Products
                        where product.CategoryId == Id
                        select product
                        ).OrderBy(product => product.Id).Skip((currentPage - 1) * maxRows).Take(maxRows).ToList();
            double pageCount = (double)((decimal)db.Products.Where(x => x.CategoryId == Id).Count() / Convert.ToDecimal(maxRows));
            PageModel.PageCount = (int)Math.Ceiling(pageCount);
            PageModel.CurrentPageIndex = currentPage;
            return products;
        }

        [ValidateInput(false)]
        private List<Product> GetCategoryPopular(int? Id, int currentPage)
        {
            int maxRows = 3;
            //int id = 5;
            List<Product> products = new List<Product>();
            products = (from product in db.Products
                        where product.CategoryId == Id
                        select product
                        ).OrderBy(product => product.Id).Skip((currentPage - 1) * maxRows).Take(maxRows).ToList();
            double pageCount = (double)((decimal)db.Products.Where(x => x.CategoryId == Id).Count() / Convert.ToDecimal(maxRows));
            PageModel.PageCount = (int)Math.Ceiling(pageCount);
            PageModel.CurrentPageIndex = currentPage;
            return products;
        }

        //recent product
        //[ValidateInput(false)]
        //private List<Product> GetCategory(int? Id, 
        //                                  int currentPage,
        //                                   int SubId3)
        //{

        //    int maxRows = 3;
        //    double pageCount;
        //    //int id = 5;
        //    List<Product> products = new List<Product>();
        //        Id = 2;
        //        products = (from product in db.Products
        //                    where product.CategoryId == Id
        //                    select product
        //    ).OrderBy(product => product.Id).Skip((currentPage - 1) * maxRows).Take(maxRows).ToList();
        //        pageCount = (double)((decimal)db.Products.Where(x => x.CategoryId == Id).Count() / Convert.ToDecimal(maxRows));
        //    PageModel.PageCount = (int)Math.Ceiling(pageCount);
        //    PageModel.CurrentPageIndex = currentPage;
        //    return products;
        //}


        [ValidateInput(false)]
        public ActionResult Newest(int? Id)
        {
            Session["Action"] = "Newest";
            if (Id == null) return View("Error");
            Session["parameter"] = Id;
            //ViewBag.CategoriesId = Id;
            //var list = db.Products.Where(x => x.CategoryId == Id).ToList();
            //return View(list);
            return View(this.GetNewest(Id, 1));
        }
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult Newest(int? Id, int currentPageIndex = 1)
        {
            Session["Action"] = "Newest";
            List<Product> products;
            ViewBag.CategoriesId = Id;
            try
            {
                if (currentPageIndex > PageModel.PageCount)
                    currentPageIndex = PageModel.PageCount;
                if (currentPageIndex == 0)
                    currentPageIndex = 1;
                products = this.GetNewest(Id, currentPageIndex);
                ViewBag.TableIndex = currentPageIndex;
            }
            catch (Exception ex)
            {
                ViewBag.error = ex;
                return View("Error");

            }
            return View(products);
        }
        [ValidateInput(false)]
        private List<Product> GetNewest(int? Id, int currentPage)
        {
            int maxRows = 6;
            //int id = 5;
            List<Product> products = new List<Product>();
            products = (from product in db.Products
                        where product.Discount == Id
                        select product
                        ).OrderBy(product => product.Id).Skip((currentPage - 1) * maxRows).Take(maxRows).ToList();
            double pageCount = (double)((decimal)db.Products.Where(x => x.Discount == Id).Count() / Convert.ToDecimal(maxRows));
            PageModel.PageCount = (int)Math.Ceiling(pageCount);
            PageModel.CurrentPageIndex = currentPage;
            return products;
        }
        [ValidateInput(false)]
        public ActionResult Popular(int? Id)
        {
            Session["Action"] = "Popular";
            if (Id == null) return View("Error");
            Session["parameter"] = Id;
            //ViewBag.CategoriesId = Id;
            //var list = db.Products.Where(x => x.CategoryId == Id).ToList();
            //return View(list);
            return View(this.GetPopular(Id, 1));
        }
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult Popular(int? Id, int currentPageIndex = 1)
        {
            Session["Action"] = "Popular";
            List<Product> products;
            ViewBag.CategoriesId = Id;
            try
            {
                if (currentPageIndex > PageModel.PageCount)
                    currentPageIndex = PageModel.PageCount;
                if (currentPageIndex == 0)
                    currentPageIndex = 1;
                products = this.GetPopular(Id, currentPageIndex);
                ViewBag.TableIndex = currentPageIndex;
            }
            catch (Exception ex)
            {
                ViewBag.error = ex;
                return View("Error");

            }
            return View(products);
        }
        [ValidateInput(false)]
        private List<Product> GetPopular(int? Id, int currentPage)
        {
            int maxRows = 6;
            //int id = 5;
            List<Product> products = new List<Product>();
            products = (from product in db.Products
                        where product.UnitPrice == Id
                        select product
                        ).OrderBy(product => product.Id).Skip((currentPage - 1) * maxRows).Take(maxRows).ToList();
            double pageCount = (double)((decimal)db.Products.Where(x => x.UnitPrice == Id).Count() / Convert.ToDecimal(maxRows));
            PageModel.PageCount = (int)Math.Ceiling(pageCount);
            PageModel.CurrentPageIndex = currentPage;
            return products;
        }
        [ValidateInput(false)]
        public ActionResult Search_Category(string Name)
        {
            Session["Action"] = "Search_Category";
            Session["parameter"] = Name;
            List<Product> list = null;
            switch (Session["lang"] as string)
            {
                case "en":
            list = db.Products.Where(x => x.NameEn.Contains(Name)).ToList();
                break;
                case "ko":
             list = db.Products.Where(x => x.NameKorean.Contains(Name)).ToList();
                break;
                case "vn":
             list = db.Products.Where(x => x.NameVn.Contains(Name)).ToList();
                break;

            }
              
            string mg = db.Products.Where(x => x.NameEn.Contains(Name)).FirstOrDefault
                ().IdMaterialGroup.ToString();
            int mt = int.Parse(mg);
            ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == mt).ToList();
            ViewBag.MateralGroup = mg;
            return View(list);
        }

       

        //[ValidateInput(false)]
        //public ActionResult Newest(int? Id)
        //{
        //    Session["Action"] = "Newest";
        //    Session["parameter"] = Id;
        //    var list = db.Products.Where(x => x.Discount == Id).ToList();
        //    return View(list);
        //}
        //[ValidateInput(false)]
        //public ActionResult Popular(int? Id)
        //{
        //    Session["Action"] = "Popular";
        //    Session["parameter"] = Id;
        //    var list = db.Products.Where(x => x.UnitPrice == Id).ToList();
        //    return View(list);
        //}
        public ActionResult Customer()
        {
            Session["Action"] = "Customer";
            //var list = db.Products.ToList();
            //Session["Action"] = "CustomerHistory";
            Session["Controller"] = "Categories";
            var ListProducts = (from p in db.Product_Customer
                                join c in db.Products on p.ProductId equals c.Id
                                join d in db.Customers on p.CustomerId equals d.Id
                                select new CustomerHistory
                                {
                                    userId = p.CustomerId,
                                    user = d.user,
                                    product = c.NameEn,
                                    PurchaseDate = (DateTime)p.PurchaseDate,
                                    Quantity = (int)p.Quantity
                                }).ToList().Where(x=>x.userId.Equals((int)Session["userId"])).ToList();
            ViewBag.Fullname = (Session["UserInfor"] as User).Fullname;
            ViewBag.Email = (Session["UserInfor"] as User).Email;
            ViewBag.Address = (Session["UserInfor"] as User).Address;
            ViewBag.Phone = (Session["UserInfor"] as User).Phone;
            return View(ListProducts);
        }
        [HttpGet]
        public ActionResult Login()
        {
            Session["Action"] = "Login";
            var list = db.Products.ToList();
            return View(list);
        }

        [HttpGet]
        public ActionResult History()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Overview()
        {
            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "Overview";
            return View();
        }
        public ActionResult Mission()
        {
            return View();
        }

        public ActionResult Logout()
        {
            Session["Action"] = "Logout";
            Session["username"] = null;
            return View("Login");
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Login(string user, string password)
        {
            if (ModelState.IsValid)
            {
                string _password = FormsAuthentication.HashPasswordForStoringInConfigFile(password, "MD5");
                var username = (from _user in db.Customers
                                where (_user.user).Equals(user)
                                && (_user.Password).Equals(password)
                                select new
                                {_user.user,
                                _user.Password,
                                _user.Id,
                                _user.Fullname,
                                _user.Address,
                                _user.Email,
                                _user.Phone}).ToList();
                if (username.FirstOrDefault() != null)
                {
                    //kiem tra chu hoa hay thuong
                    if (String.Equals(username.FirstOrDefault()
                        .user, user, StringComparison.Ordinal))
                    {
                        int idUser = int.Parse(username.FirstOrDefault().Id.ToString());
                        //Session["full-dieuxe"] = entity.GetPermission(user.FirstOrDefault().username, "full", "dieuxe");
                        //Session["read-dieuxe"] = entity.GetPermission(user.FirstOrDefault().username, "read", "dieuxe");
                        //Session["write"] = entity.GetPermission(user.FirstOrDefault().username, "write");
                        //Session["create"] = entity.GetPermission(user.FirstOrDefault().username, "create");
                        //Session["edit-dieuxe"] = entity.GetPermission(user.FirstOrDefault().username, "edit", "dieuxe");
                        //Session["delete"] = entity.GetPermission(user.FirstOrDefault().username, "delete");
                        //Session["pass-dieuxe"] = entity.GetPermission(user.FirstOrDefault().username, "pass", "dieuxe");
                        //Session["pass-chamcong"] = entity.GetPermission(user.FirstOrDefault().username, "pass", "chamcong");
                        //Session["pass-nghiphep"] = entity.GetPermission(user.FirstOrDefault().username, "pass", "nghiphep");

                        //Session["PhongBan"] = db.NhanViens.Where(x => x.IdUser == idUser).FirstOrDefault().IdPhongBan;
                        //Session["ChucVu"] = db.NhanViens.Where(x => x.IdUser == idUser).FirstOrDefault().ChucVu;
                        Session["UserName"] = user;
                        if (Session["UserInfor"] == null)
                        {
                            Session["UserInfor"] = new User();
                        }
                        var items = (User)Session["UserInfor"];
                        items.Email = username.FirstOrDefault().Email;
                        items.Phone = username.FirstOrDefault().Phone;
                        items.Address = username.FirstOrDefault().Address;
                        items.Fullname = username.FirstOrDefault().Fullname;
                        Session["UserInfor"] = items;
                        //Session["UserAddress"] = user;
                        Session["userId"] = username.FirstOrDefault().Id;
                        //Session["NhanVien"] = db.NhanViens.Where(x => x.IdUser == idUser).FirstOrDefault().IdNhanVien;
                        //tao session cho dropdownlist ds nhan vien cong tac ban dau la 4 phần CREATE
                        //tao session cho dropdownlist ds nhan vien cong tac ban dau la 4 phần EDIT và DUYỆT
                        //Ghi logfile

                        //string tendangnhap = Session["UserName"].ToString();


                        //db la entities su dung chung voi login, k nen dung nhieu entities
                        //log.HamLogFile("Login", "Index", tendangnhap,db);
                        //entity.HamGhiLogFile("Login", "Index", tendangnhap, db);

                        //int xn = int.Parse(db.roleusercontrollers.FirstOrDefault(X => X.userId == idUser).roleId.ToString());
                        //if (xn == 2)
                        //{
                        //    return Redirect("/Default7/index10");
                        //}
                        //else if (xn == 1002)
                        //{
                        //    return Redirect("/Default7/index");
                        //}
                        //else
                        //{
                        //    return Redirect("/Default7/index2");
                        //}
                        if (username.FirstOrDefault().user.Equals("admin"))
                        return RedirectToAction("Index", "Categories");
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ViewBag.Error = "T";
                        if ((string)Session["lang"] == "en")
                        {
                            ViewBag.Content = "Unable login, try again!";
                            ViewBag.End = "Close";
                        }
                        else if ((string)Session["lang"] == "ko")
                        {
                            ViewBag.Content = "로그인할 수 없습니다. 다시 시도해 주세요!";
                            ViewBag.End = "닫다";

                        }
                        else
                        {
                            ViewBag.Content = "Đăng nhập không thành công,hãy thử lại!";
                            ViewBag.End = "Đóng";
                        }
                        //ModelState.AddModelError(string.Empty, "Lỗi chữ hoa hay thường ");
                    }
                }
                else
                {
                    ViewBag.Error = "T";
                    if((string)Session["lang"] == "en"){
                        ViewBag.Content = "Unable login, try again!";
                        ViewBag.End = "Close";
                    }
                    else if ((string)Session["lang"] == "ko")
                    {
                        ViewBag.Content = "로그인할 수 없습니다. 다시 시도해 주세요!";
                        ViewBag.End = "닫다";
                    }
                    else
                    {
                        ViewBag.Content = "Đăng nhập không thành công,hãy thử lại!";
                        ViewBag.End = "Đóng";

                    }
                }
            }
            return View();
            //string _user = user;
            //string _password = password;
            //if( _user == "admin" && _password == "123456") {

            //    return RedirectToAction("Index", "Categories");
            //}
            //else if (_user == "an" && _password == "123456")
            //{
            //    Session["user"] = "an";
            //    return RedirectToAction("Customer", "Home");

            //}
            //else
            //{
            //    ViewBag.Error = "T";
            //    ViewBag.Content = "Authentication failture! Try again";
            //}

            
            //return View();
        }

        [ValidateInput(false)]
        public ActionResult Product_detail(int? Id,
                                          int? CategoryId,
                                           int? MatGroup)
        {
            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "Product_detail";
            Session["parameter"] = Id;
            Session["parameter1"] = MatGroup;
            Session["CategoryId"] = CategoryId;
            //Session["ProductTag"] = new List<Product>();
            var product = db.Products.Find(Id);
            ListProductDetail lstProductDetail = new ListProductDetail();
            lstProductDetail.product = product;
            lstProductDetail.lstproduct = db.Products.Where(x => x.CategoryId == CategoryId).ToList();
            ViewBag.Categories = db.Categories.Where(x => x.MaterialGroupId == MatGroup).ToList();
            ViewBag.MateralGroup = MatGroup.ToString(); 
            return View(lstProductDetail);
        }

        [ValidateInput(false)]
        public ActionResult Product_detail1(int? Id, int? CategoryId)
        {
            Session["Action"] = "Product_detail";
            Session["parameter"] = Id;
            Session["CategoryId"] = CategoryId;
            //Session["ProductTag"] = new List<Product>();
            var product = db.Products.Find(Id);
            ListProductDetail lstProductDetail = new ListProductDetail();
            lstProductDetail.product = product;
            lstProductDetail.lstproduct = db.Products.Where(x => x.CategoryId == CategoryId).ToList();
            return View(lstProductDetail);
        }
        [ValidateInput(false)]
        public ActionResult CartList(int? Id, 
                                     string PageName,
                                     int? CategoryId)
        {
            Session["Action"] = "CartList";
            Session["parameter"] = Id;
            Session["ReturnURL"] = PageName;
            Session["ReturnCategoryId"] = CategoryId;
            Session["ReturnId"] = Id;
            var product = db.Products.Find(Id);
            return View(product);
        }
        [ValidateInput(false)]
        public ActionResult MyAccount(int? Id)
        {
            Session["Action"] = "MyAccount";
            if (Session["CartList"] != null){
                ViewBag.Quantity = Id;
                ViewBag.SumQuantity = (Session["CartList"] as List<CartList>).Select(x => x.Quantity).Sum();
                ViewBag.SumUnitPrice = (Session["CartList"] as List<CartList>).Select(x => x.UnitPrice).Sum();
            }
            if (Session["UserInfor"] != null)
            {
                ViewBag.User = Session["username"].ToString();
                ViewBag.Fullname = (Session["UserInfor"] as User).Fullname;
                ViewBag.Email = (Session["UserInfor"] as User).Email;
                ViewBag.Address = (Session["UserInfor"] as User).Address;
                ViewBag.Phone = (Session["UserInfor"] as User).Phone;
     
            }
            return View();
        }
        [ValidateInput(false)]
        public ActionResult _Construction(int PageNo = 0)
        {
            var list = db.Products.ToList();
           return PartialView(list);
        }
        public ActionResult ModalAdmin()
        {
            return View();
        }
        public ActionResult About()
        {

            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "About";
            ViewBag.Message = "Your application description page.";

            return View();
        }
        public ActionResult Recruitment()
        {
            Session["Action"] = "Recruitment";
            ViewBag.Message = "Your application description page.";

            return View();
        }
        public ActionResult Recruitment1()
        {
            Session["Action"] = "Recruitment";
            ViewBag.Message = "Your application description page.";

            return View();
        }
        [ValidateInput(false)]
        public ActionResult RemoveCartList(int? Id)
            {
            if (Session["CartList"] == null)
            {
                Session["CartList"] = new List<Product>();
            }
            //int countCartList = (Session["CartList"] as List<CartList>).Count();
            //if (countCartList == 0)
            //    Session["Approve"] = null;

            //Session["Approve"] = true;
            var lstitems = (List<CartList>)Session["CartList"];
            CartList product = lstitems.SingleOrDefault(x => x.Id == Id);
            lstitems.Remove(product);
            Session["CartList"] = lstitems;
            ViewBag.List = Session["CartList"];
            return RedirectToAction("MyAccount");
        }
        [ValidateInput(false)]
        public ActionResult AddToCartList(int? Id,int? Quantity)
        {
            if (Session["CartList"] == null)
            {
                Session["CartList"] = new List<CartList>();
            }
            if (Quantity > 0)
            {
                var items = (List<CartList>)Session["CartList"];
                Product product = db.Products.Find(Id);
                CartList cart = new CartList();
                if (product != null)
                {
                    cart.Id = product.Id;
                    cart.NameEn = product.NameEn;
                    cart.Quantity = (int)Quantity;
                    cart.UnitPrice = ((double)product.Discount)*((int)Quantity);
                    CartList product_duplicate = items.FirstOrDefault(x => x.Id == Id);
                    if (product_duplicate == null)
                        items.Add(cart);
                    Session["CartList"] = items;
                    ViewBag.List = Session["CartList"];
                }
                //QuantityCartlist qltCartlist = new QuantityCartlist();
                //qltCartlist.Quantity = Quantity.ToString();
            }
            return RedirectToAction("MyAccount", new { Id = Quantity });
        }
        public ActionResult AboutMe()
        {
            Session["Action"] = "AboutMe";
            ViewBag.Message = "Your application description page.";
            return View();
        }
            public ActionResult ReturnURL()
        {
            try
            {
                if (Session["ReturnURL"] != null)
                {
                    if ((String)Session["ReturnURL"] == "Index")
                    {

                        return RedirectToAction("Index", "Home");
                    }
                    else if ((String)Session["ReturnURL"] == "Product_detail")
                    {
                        return RedirectToAction("Product_detail", "Home", new { id = (int)Session["ReturnId"], CategoryId = (int)Session["ReturnCategoryId"] });
                    }
                    else
                    {
                        return RedirectToAction((String)Session["ReturnURL"], "Home", new { id = (int)Session["ReturnCategoryId"] });

                    }
                }
                else
                {
                    return RedirectToAction("Index", "Home");

                }
            }
            catch
            {
                return RedirectToAction("Index", "Home");

            }

        }
            public ActionResult Succeed()
        {
            try
            {
                Product_Customer pc = null;
                if ((Session["CartList"] as List<CartList>).Count() > 0)
                {
                    foreach (CartList items in (Session["CartList"] as List<CartList>))
                    {
                        pc = new Product_Customer
                        {
                            ProductId = items.Id,
                            CustomerId = (int)Session["userId"],
                            PurchaseDate = DateTime.Now,
                            Quantity = items.Quantity

                        };
                        db.Product_Customer.Add(pc);
                        db.SaveChanges();

                    }
                    Session["Action"] = "Succeed";
                    Session["CartList"] = null;
                    return View();

                }
                else
                {
                    Session["Action"] = "Succeed";
                    return RedirectToAction("Error", "Home");
                }
            }
            catch
            {
                return RedirectToAction("Error", "Home");
            }
            //test agian fail when back to purchase
        }
        public ActionResult Error()
        {
            Session["Action"] = "Error";
            return PartialView();
        }
        public ActionResult Subwebpage1()
        {
            return View();
        }
        public ActionResult MRO()
        {
            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "MRO";
            return View();
        }

         public ActionResult Print3D()
        {
            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "Print3D";
            return View();
        }
        public ActionResult Construction()
        {

            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "Construction";
            return View();
        }
        public ActionResult Vision()
        {
            if (Session["lang"] == null)
                Session["lang"] = "en";
            Session["Action"] = "Vision";
            return View();
        }
        public ActionResult JobDetail(int? Id)
        {
            switch (Id)
            {
                case 1:
                    if ((string)Session["lang"] == "en")
                    {
                        ViewBag.Name = "Software Engineer";
                    }
                    else if ((string)Session["lang"] == "ko")
                    {
                        ViewBag.Name = "소프트웨어 엔지니어";

                    }
                    else
                    {
                        ViewBag.Name = "Kỹ sư phần mềm";

                    }
                    break;

                case 2:
                  
                    if ((string)Session["lang"] == "en")
                    {
                        ViewBag.Name = "Purchase Manager";
                    }
                    else if ((string)Session["lang"] == "ko")
                    {
                        ViewBag.Name = "구매 관리자";

                    }
                    else
                    {
                        ViewBag.Name = "Quản lý mua hàng";


                    }
                    break;

                case 3:
                   
                    if ((string)Session["lang"] == "en")
                    {
                        ViewBag.Name = "Purchase Employee";
                    }
                    else if ((string)Session["lang"] == "ko")
                    {
                        ViewBag.Name = "직원 구매";

                    }
                    else
                    {
                        ViewBag.Name = "Nhân viên mua hàng";


                    }
                    break;

                case 4:
             
                    if ((string)Session["lang"] == "en")
                    {
                        ViewBag.Name = "Business Employee";
                    }
                    else if ((string)Session["lang"] == "ko")
                    {
                        ViewBag.Name = "비즈니스 직원";

                    }
                    else
                    {
                        ViewBag.Name = "Nhân viên kinh doanh";


                    }
                    break;

                case 5:
                    if ((string)Session["lang"] == "en")
                    {
                        ViewBag.Name = "Design Employee";

                    }
                    else if ((string)Session["lang"] == "ko")
                    {
                        ViewBag.Name = "디자인사원";

                    }
                    else
                    {
                        ViewBag.Name = "Nhân viên thiết kế";


                    }
                    break;
            }
            Session["Action"] = "JobDetail";
            Session["parameter"] = Id;
            //if ((string)Session["parameter1"] == "Sent")
            //{
            //    if ((string)Session["lang"] == "en")
            //    {
            //        ViewBag.Message = "Sent";

            //    }
            //    else if ((string)Session["lang"] == "ko")
            //    {
            //        ViewBag.Message = "전송된";

            //    }
            //    else
            //    {
            //        ViewBag.Message = "Gửi";


            //    }
            //    ViewBag.Content = "Mail has been sent successfully'";
            //    Session["parameter1"] = null;
            //}
               
            return View();
        }
       
    }
}