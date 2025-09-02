using full_project_banck_web.data;
using full_project_banck_web.Models;
using full_project_banck_web.rebostry.base1;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.Intrinsics.X86;
using full_project_banck_web.Controllers;

namespace full_project_banck_web.Controllers
{
    public class usersController : Controller
    {

        private readonly Idatahelbercs<users> data;
        private readonly Idatahelbercs<accunt> acc;
        private readonly appdbcontext db;

        public usersController(Idatahelbercs<users> _data, Idatahelbercs<accunt> _acc,appdbcontext _db)
        {
            data = _data;
            acc = _acc;
            db= _db;
            
        }
      




        public IActionResult Index()
        {
            return View(data.getviwe());
        }













        public IActionResult showclint()
        {


            if (!acc.parshel_shoese(1, HomeController.user3))
            {
                return View("massegeforpermstion","Home");
            }
            return View(data.getviwe());



        }









        public IActionResult diposet(int? id)
        {
            if (!acc.parshel_shoese(2, HomeController.user3))
            {
                return View("massegeforpermstion","Home");
            }
            var find = data.findbyid(id);
            return View(find);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult diposet(int id,users user)
        {

            if (user!=null)
            {
                data.diboset(id,user.balens);
                return RedirectToAction("mnuetransaction","Home");
            }
            else
            {
                return View();
            }
        }






        public IActionResult pagedipot(int? id)
        {

            var find = data.findbyid(id);
            return View(find);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult pagedipot(int id, users user)
        {

            if (user != null)
            {
                data.diboset(id, user.balens);
                return RedirectToAction("mnuetransaction", "Home");
            }
            else
            {
                return View();
            }
        }






        public IActionResult withdrwo1(int? id)
        {
            

            var find = data.findbyid(id);
            return View(find);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult withdrwo1(int id, users user)
        {

            if (user != null)
            {
                data.withdrwo(id, user.balens);
                return RedirectToAction("mnuetransaction", "Home");
            }
            else
            {
                return View();
            }
        }


        public IActionResult transection_mony()
        {

            return View();

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
       public IActionResult transection_mony(int num,int select,int transact)
        {


            ViewBag.transctiondoulr = acc.transaction_mony_doler(num,select, transact);
            return View();

        }








        public IActionResult create()
        {
            if (!acc.parshel_shoese(2, HomeController.user3))
            {
                return View("massegeforpermstion", "Home");
            }
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult create(users user)
        {

            if (ModelState.IsValid)
            {
                if (user.accuntnumber == data.checkaccunt())
                {
                    return RedirectToAction("showclint");
                }
                else
                {
                    data.add(user);
                    return RedirectToAction("showclint");
                }

            }

            return View();



        }



        public IActionResult update(int? id)
        {
            if (!acc.parshel_shoese(8, HomeController.user3))
            {
                return View("massegeforpermstion", "Home");
            }
            else
            {
                var find = data.findbyid(id);

                return View(find);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult update(users user)
        {

            if (ModelState.IsValid)
            {

                data.Edite(user);
                return RedirectToAction("showclint");
            }
            else
            {
                return View();
            }
        }








        public IActionResult delete(int? id)
        {

            if (!acc.parshel_shoese(4, HomeController.user3))
            {
                return View("massegeforpermstion", "Home");
            }
            else
            {
                var find = data.findbyid(id);
                return View(find);
            }


        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult delete(users user)
        {

            data.remove(user);
            return RedirectToAction("showclint" );


        }


















    }
}
