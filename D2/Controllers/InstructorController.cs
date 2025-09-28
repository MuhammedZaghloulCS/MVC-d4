using D2.Context;
using D2.ViewModels;
using Microsoft.AspNetCore.Mvc;
using D2.Models;

namespace D2.Controllers
{
    public class InstructorController : Controller
    {

        
        MyAppContext db = new MyAppContext();
        public IActionResult Index()
        {
            var insts = db.instructors.ToList();
            return View(insts);
        }
        public IActionResult Details(int id)
        {
            var insts = db.instructors.FirstOrDefault(e => e.ID == id);
            return View(insts);
        }
   
        public IActionResult newInstructor (){
            var inst=new InstructorWithCourseAndDept();
            var courses=db.courses.ToList();
            var depts=db.departments.ToList();

            inst.Courses = courses;
            inst.Departments = depts;
            return View("newInstructor", inst);

        }


        public IActionResult SavedNewInst(InstructorWithCourseAndDept inst) {
            string[] ignoredProps = { "Departments", "Courses"};
            foreach (var prop in inst.GetType().GetProperties())
            {
                var value = prop.GetValue(inst);
                if (ignoredProps.Contains(prop.Name))
                    continue;
                if (value == null||inst.CrsId==0||inst.DeptId==0||inst.Salary==0)
                {
                    var courses = db.courses.ToList();
                    var depts = db.departments.ToList();

                    inst.Courses = courses;
                    inst.Departments = depts;
                    return View("newInstructor", inst);
                }
            }

            var newInst=new Instructor()
            {
                Name=inst.Name,
                Salary=inst.Salary,
                Image=inst.Image,
                Address=inst.Address,
                CrsId=inst.CrsId,
                DeptId=inst.DeptId
            };
            db.instructors.Add(newInst);
            db.SaveChanges();
            return RedirectToAction("index");
        }




    }
}
