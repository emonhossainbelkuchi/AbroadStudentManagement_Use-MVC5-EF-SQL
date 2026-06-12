using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MVCAbroadStudent.Models;
using MVCAbroadStudent.Models.ViewModels;
using PagedList;

namespace MVCAbroadStudent.Controllers
{
    public class StudentsController : Controller
    {
        private MVCAbroadStudentEntities db = new MVCAbroadStudentEntities();

        private IEnumerable<SelectListItem> GetDeptlist(int? sid = null) =>
            db.Departments.OrderBy(s => s.DptName)
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.DptName,
                Selected = sid.HasValue && s.Id == sid.Value
            }).ToList();

        public ActionResult Index(int? id = null, string search = null, int? page = null)
        {
            var query = db.Students.Include("Department").Include("Universities").AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                int searchId;
                bool isNumber = int.TryParse(search, out searchId);
                if (isNumber)
                {
                    query = query.Where(x => x.Id == searchId);
                }
                else
                {
                    query = query.Where(x => x.Name.StartsWith(search));
                }
            }

            if (id.HasValue)
            {
                query = query.Where(x => x.Id == id.Value);
            }

            query = query.OrderBy(x => x.Id);

            int pageNumber = page ?? 1;
            int pagesize = 3;

            var studentVMQuery = query.Select(s => new StudentVM
            {
                Id = s.Id,
                Name = s.Name,
                ApplyDate = s.ApplyDate,
                RegistrationFee = s.RegistrationFee,
                IsActive = s.IsActive,
                Image = s.Image,
                Department = s.Department,
                Universities = s.Universities.ToList() 
            });

            var pagedModel = studentVMQuery.ToPagedList(pageNumber, pagesize);

            return View(pagedModel);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        public ActionResult Create()
        {
            return View(new StudentVM
            {
                DepartmentList = GetDeptlist(),
                Universities = new List<University>() 
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(StudentVM vm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var s = new Student
                    {
                        Id = vm.Id,
                        Name = vm.Name,
                        ApplyDate = vm.ApplyDate,
                        RegistrationFee = vm.RegistrationFee,
                        IsActive = vm.IsActive,
                        DepartmentId = vm.DepartmentId,
                        Universities = new List<University>()
                    };

                    if (vm.Photo != null && vm.Photo.ContentLength > 0)
                    {
                        string fn = Path.GetFileNameWithoutExtension(vm.Photo.FileName) + "_" + DateTime.Now.Ticks + Path.GetExtension(vm.Photo.FileName);
                        string folderPath = Server.MapPath("~/Images");

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        string path = Path.Combine(folderPath, fn);
                        vm.Photo.SaveAs(path);
                        s.Image = "/Images/" + fn;
                    }

                    if (vm.Universities != null)
                    {
                        foreach (var univer in vm.Universities.Where(x => !string.IsNullOrWhiteSpace(x.UniName)))
                        {
                            s.Universities.Add(new University
                            {
                                UniName = univer.UniName,
                                SubjectName = univer.SubjectName,
                                SubjectCredit = univer.SubjectCredit,
                                Duration = univer.Duration,
                            });
                        }
                    }

                    db.Students.Add(s);
                    db.SaveChanges();

                    if (Request.IsAjaxRequest())
                        return PartialView("_success");

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Data Not Save!! " + ex.Message);
                    if (Request.IsAjaxRequest())
                        return PartialView("_error");
                }
            }

            vm.DepartmentList = GetDeptlist(vm.DepartmentId);
            return View(vm);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var s = db.Students.Include("Universities").FirstOrDefault(x=>x.Id == id);

            if (s == null)
            {
                return HttpNotFound();
            }

            return View(new StudentVM
            {
                Id = s.Id,
                Name = s.Name,
                ApplyDate = s.ApplyDate,
                RegistrationFee = s.RegistrationFee,
                IsActive = s.IsActive,
                Image = s.Image,
                DepartmentId = s.DepartmentId,
                Universities = s.Universities.ToList(),
                DepartmentList = GetDeptlist(s.DepartmentId)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(StudentVM vm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var s = db.Students.Include("Universities").FirstOrDefault( x=> x.Id == vm.Id);
                    if(s == null)
                    {
                        HttpNotFound();
                    }
                    s.Name = vm.Name;
                    s.ApplyDate = vm.ApplyDate;
                    s.RegistrationFee = vm.RegistrationFee;
                    s.IsActive = vm.IsActive;
                    s.DepartmentId = vm.DepartmentId;
                    if (vm.Photo != null && vm.Photo.ContentLength > 0)
                    {
                        string fn = Path.GetFileNameWithoutExtension(vm.Photo.FileName) + "_" + DateTime.Now.Ticks + Path.GetExtension(vm.Photo.FileName);
                        string folderPath = Server.MapPath("~/Images");

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }
                        string path = Path.Combine(folderPath, fn);
                        vm.Photo.SaveAs(path);
                        s.Image = "/Images/" + fn;
                    }

                    if( vm.Universities != null && vm.Universities.Count > 0)
                    {
                        db.Universities.RemoveRange(s.Universities);
                    }

                    if (vm.Universities != null)
                    {
                        foreach (var univer in vm.Universities.Where(x => !string.IsNullOrWhiteSpace(x.UniName)))
                        {
                            s.Universities.Add(new University
                            {
                                UniName = univer.UniName,
                                SubjectName = univer.SubjectName,
                                SubjectCredit = univer.SubjectCredit,
                                Duration = univer.Duration,
                            });
                        }
                    }
                    db.Entry(s).State = EntityState.Modified;
                    db.SaveChanges();
                    if (Request.IsAjaxRequest())
                        return PartialView("_success");
                    return RedirectToAction("Index");
                }
                catch(Exception ex)
                {
                    ModelState.AddModelError("", "Data Not Save!! " + ex.Message);
                    if (Request.IsAjaxRequest())
                        return PartialView("_error");
                }
            }

            vm.DepartmentList = GetDeptlist(vm.DepartmentId);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult btnAjaxDelete(int id)
        {
            try
            {
                Student student = db.Students.Find(id);
                if (student != null)
                {
                    var universities = db.Universities.Where(u => u.StudentId == id).ToList();
                    db.Universities.RemoveRange(universities);

                    db.Students.Remove(student);
                    db.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false });
            }
            catch
            {
                return Json(new { success = false });
            }
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Student student = db.Students.Find(id);
            db.Students.Remove(student);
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