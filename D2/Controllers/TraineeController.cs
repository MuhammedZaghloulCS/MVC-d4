using D2.Context;
using D2.Models;
using D2.ViewModels;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace D2.Controllers
{
    public class TraineeController : Controller
    {
        MyAppContext db=new MyAppContext();
        public IActionResult LastInquery()
        {
            var session=HttpContext.Session;
            var vm = new TraineeStatusViewModel
            {
                Name = session.GetString("tname"),
                Course = session.GetString("tcourse"),
                Degree = session.GetInt32("tdegree") ,
                Status = session.GetString("tstatus"),
                Color = session.GetString("tcolor"),
            };
            return View(vm);
        }

        public IActionResult Result(int id,int cid)
        {
            var trainee = db.trainees
                 .Include(t => t.CrsResults)
                     .ThenInclude(cr => cr.Course)
                 .FirstOrDefault(t => t.ID == id);

            if (trainee == null) return NotFound();
            Console.WriteLine(trainee.Name);
            var crsResult = trainee.CrsResults.FirstOrDefault(cr => cr.CrsId == cid);
            Console.WriteLine(crsResult.Degree);
            if (crsResult == null) return NotFound();

            string status = crsResult.Degree >= 50 ? "Pass" : "Fail";
            string color = crsResult.Degree >= 50 ? "table-success" : "table-danger";

           
            var vm = new TraineeStatusViewModel
            {
                Name = trainee.Name,
                Course = crsResult.Course.Name,
                Degree = crsResult.Degree,
                Status = status,
                Color = color
            };
            HttpContext.Session.SetString("tname", vm.Name);
            HttpContext.Session.SetString("tcourse", vm.Course);
            HttpContext.Session.SetInt32("tdegree", vm.Degree??0);
            HttpContext.Session.SetString("tstatus", vm.Status);
            HttpContext.Session.SetString("tcolor", vm.Color);
            return View(vm);
        }

    }
}
