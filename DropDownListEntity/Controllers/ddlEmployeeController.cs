using DropDownListEntity;
using DropDownListEntity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace DropDownListEntity.Controllers
{
    public class ddlEmployeeController : Controller
    {
        DropDownListEntityEntities db = new DropDownListEntityEntities();
        public ActionResult Employeeform()
        {
            return View();
        }
        public void SaveData(tblemployee obj)
        {
            db.tblemployees.Add(obj);
            db.SaveChanges();
        } 
         
        public JsonResult getdata()
        {
                //var data = db.tblemployees.ToList();
                var data =  (from E in db.tblemployees 
                             join C in db.tblcountriezs on E.ecountry equals C.countryyid
                             join S in db.tblstates on E.estate equals S.stateid
                             join city in db.tblcitiezs on E.ecity equals city.cityid
                             select new {E.empid, E.ename,C.countryname, S.statename, city.cityname }

                             ).ToList();
                return Json(data, JsonRequestBehavior.AllowGet);
        }
        
        public void updateData(tblemployee obj)
        {
            db.Entry(obj).State = System.Data.Entity.EntityState.Modified;
            db.SaveChanges();

        }
        public void deleteData(int empid)
        {
            var data = db.tblemployees.Find(empid);
            db.tblemployees.Remove(data);
            db.SaveChanges();

        }
    
        public JsonResult editData(int empid) {


            //var data = db.tblemployees.Where(m=>m.empid==A).ToList();
            var data = (from E in db.tblemployees where E.empid == empid select E).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCountriesData()
        {


            //var data = db.tblemployees.ToList();
            var data = (from C in db.tblcountriezs select C).ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetStatesData(int Cid)
        {


            //var data = db.tblstates.Where(b =>b.countryyid == A).ToList();
            var data = (from S in db.tblstates where S.countryyid== Cid select S).ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCitiesData(int Sid)
        {


            //var data = db.tblcitiezs.Where(b => b.stateid == A).ToList();
            var data = (from city in db.tblcitiezs where city.stateid == Sid select city).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

    }
}

