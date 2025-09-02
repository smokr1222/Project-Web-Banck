using full_project_banck_web.Models;
using full_project_banck_web.rebostry.base1;
using fullprojectbanckweb.Migrations;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.Intrinsics.X86;

namespace full_project_banck_web.Controllers
{
    public class accuntController : Controller
    {
        private readonly Idatahelbercs<Models.accunt> acc;
        public accuntController(Idatahelbercs<Models.accunt> _acc)
        {
            acc = _acc;
        }
        





        public IActionResult manegeTousers(int? id)
        {
            var find = acc.findbyid(id);
            return View(find);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult manegeTousers(int id, users user)
        {

            if (user != null)
            {
                acc.withdrwo(id, user.balens);
                return RedirectToAction("mnue_manegeTousers");
            }
            else
            {
                return View();
            }
        }





        public IActionResult create_user()
        {
            if (!acc.parshel_shoese(2, HomeController.user3))
            {
                return View("massegeforpermstion","Home");
            }
            else
            {
                return View();
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult create_user(Models.accunt creat)
        {

            int sum = acc.sum_permstion(creat);
            creat.permission = sum;
            acc.add(creat);
            return RedirectToAction("mnue_manegeTousers");
        }




        public IActionResult deleteuser(int? id)
        {
            if (!acc.parshel_shoese(4, HomeController.user3))
            {
                return View("massegeforpermstion");
            }
            else
            {
                var find = acc.findbyid(id);

                return View(find);
            }
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult deleteuser(int id)
        {


            acc.delete(id);
            return RedirectToAction("mnue_manegeTousers");


        }



        public IActionResult mnue_manegeTousers()
        {
            if (!acc.parshel_shoese(64, HomeController.user3))
            {
                return View("massegeforpermstion","Home");
            }
            return View(acc.getviwe());
        }

















    }
}
