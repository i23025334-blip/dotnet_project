using Microsoft.AspNetCore.Mvc;
using XYZ_Fruit__prototype_.Models;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using static XYZ_Fruit__prototype_.Models.DB;

namespace XYZ_Fruit__prototype_.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;


        [HttpPost]
        public ActionResult Add(Product product)
        {
            DB std = null;
            try
            {
                std = new DB();
                if (std.connect() == true)
                {
                    std.create(product);
                }
                else
                    return View("Error");
            }
            catch (Exception ex)
            {
                return View("Error");
            }
            finally
            {
                std.disconnect();
            }
            return RedirectToAction("Product");
        }


        public ActionResult EditProduct(int id)
        {
            DB std = null;
            Product product = null;
            try
            {
                std = new DB();
                if (std.connect() == true)
                {
                    product = std.read(id);
                }
                else
                    return View("Error");
            }
            catch (Exception ex)
            {
                return View("Error");
            }
            finally
            {
                std.disconnect();
            }
            return View(product);
        }


        public ActionResult Update(Product product)
        {
            DB std = null;
            try
            {
                std = new DB();
                if (std.connect() == true)
                {
                    std.update(product);
                }
                else
                    return View("Error");
            }
            catch (Exception ex)
            {
                return View("Error");
            }
            finally
            {
                std.disconnect();
            }

            return RedirectToAction("Product");
        }

        [HttpPost]
        public ActionResult Delete(Product product)
        {
            DB std = null;
            try
            {
                std = new DB();
                if (std.connect() == true)
                {
                    std.delete(product.id);
                }
                else
                    return View("Error");
            }
            catch (Exception ex)
            {
                return View("Error");
            }
            finally
            {
                std.disconnect();
            }
            return RedirectToAction("Product");
        }

        public ActionResult Product()
        {
            DB? std = null;
            List<Product>? productList = null;
            try
            {
                std = new DB();
                if (std.connect() == true)
                {
                    productList = std.read();
                }
                else
                    return View("Error");
            }
            catch (Exception ex)
            {
                return View("Error");
            }
            finally
            {
                if (std != null) std.disconnect();
            }
            if (productList != null)
                return View(productList);
            else
                return View();
        }


        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public class AuthenticationService
        {
            private UserService userService = new();

            public bool AuthenticateUser(string username, string password)
            {
                return userService.AuthenticateUser(username, password);
            }
        }

        public IActionResult Login(string username, string password)
        {
            AuthenticationService authService = new AuthenticationService();
            if (authService.AuthenticateUser(username, password))
            {
                return RedirectToAction("Product");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid username or password.";
                return View("Login");
            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
