using full_project_banck_web.data;
using full_project_banck_web.Models;
using full_project_banck_web.rebostry.base1;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace full_project_banck_web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly Idatahelbercs<accunt> _acc;

        private readonly appdbcontext _db;

        private readonly Idatahelbercs<users> data;

        public HomeController(ILogger<HomeController> logger, Idatahelbercs<accunt> acc, appdbcontext db, Idatahelbercs<users> _data)
        {
            _logger = logger;
            _acc = acc;
             _db=db;
            data = _data;
        }

        public IActionResult Index()
        {
            return View(data.getviwe());
        }



        public IActionResult Privacy()
        {
            return View();
        }

      

        public IActionResult massegeforpermstion()
        {

            return View(_acc.geterrormasege());
        }


        public IActionResult employees(int? id)
        {
            //var find= _acc.findbyid(id);
            return View();
        }


        public static accunt user3;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult employees(accunt user)
        {

            foreach(var item in _db.accunt.ToList())
            {
                   if (user.username == item.username)
                   {
                        if (user.password==item.password)
                        {
                                
                               user3 = item;


                               return RedirectToAction("index");

                        }

                   }
            }
            
            return View();

        }



        public IActionResult mnuetransaction()
        {
            if (!_acc.parshel_shoese(32, user3))
            {
                return View("massegeforpermstion");
            }
            return View(data.getviwe());
        }





  













     



















        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
