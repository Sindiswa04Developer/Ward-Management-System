using KZMS.UI.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using KZMS.Auth.Repository;
using KZMS.Auth.Model;
using KZMS.UI.Services;
using System.Web;

namespace KZMS.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAuthRepository _authRepository;
        private readonly IUserInfoService _service;
        public HomeController(ILogger<HomeController> logger,IAuthRepository authRepository,IUserInfoService service)
        {
            _logger = logger;
            _authRepository = authRepository;
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                string role =await _service.GetRole();
                if (role == "Admin")
                {
                    return RedirectToAction("AdminDashboard", "Administrator");
                }
                else if (role == "Doctor")
                {
                    return RedirectToAction("Index", "Doctor");
                }
                else if (role == "Ward Admin")
                {
                    return RedirectToAction("Index", "WardAdmin");
                }
                else if (role == "Script Manager")
                {
                    return RedirectToAction("ScriptManagerDashboard", "ScriptManager");
                }
                else if (role == "Stock Manager")
                {
                    return RedirectToAction("StockManagerDashboard", "StockManager");
                }
                else if (role == "Nurse")
                {
                    return RedirectToAction("Index", "Nurse");
                }
                else if (role == "Sister Nurse")
                {
                    return RedirectToAction("Index", "SisterNurse");
                }


            }
            return View();
        }

        public ActionResult Search(string query)
        {

            string encodedQuery = HttpUtility.UrlEncode(query);

            string externalUrl = " https://www.webmd.com/" + encodedQuery + "/default.htm";
            //string externalUrl = "https://www.webmd.com/search?query=" + encodedQuery+"";


            return Redirect(externalUrl);
        }
        public IActionResult ContactUs()
        {
            return View();
        }

        public IActionResult OurServices()
        {
            return View(); 
        }
        
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Login(string ReturnUrl = "/")
        {
           
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(Login login)
        {
           
                if (ModelState.IsValid)
                {
                    Employee employee = await _authRepository.ValidateUser(login);
                    if (employee == null)
                    {
                        // Display message for invalid login
                        ViewBag.Message = "Invalid username or password";
                        return View(login);
                    }
                    else
                    {
                    if (employee.Occupation == "Admin")
                    {
                        login.ReturnUrl = "/Administrator/AdminDashboard";
                    }
                    else if (employee.Occupation == "Doctor")
                    {
                        login.ReturnUrl = "/Doctor/Index";
                    }
                    else if (employee.Occupation == "Script Manager")
                        {
                        login.ReturnUrl = "/ScriptManager/ScriptManagerDashboard";
                    }
                    else if (employee.Occupation == "Stock Manager")
                    {
                        login.ReturnUrl = "/StockManager/StockManagerDashboard";
                    }
                    else if (employee.Occupation == "Nurse")
                    {
                        login.ReturnUrl = "/Nurse/Index";
                    }
                    else if (employee.Occupation == "Sister Nurse")
                    {
                        login.ReturnUrl = "/SisterNurse/Index";
                    }
                    else if (employee.Occupation == "Ward Admin")
                    {
                        login.ReturnUrl = "/WardAdmin/Index";
                    }
                    var claims = new List<Claim>() {
                new Claim(ClaimTypes.NameIdentifier, Convert.ToString(employee.UserID)),
                new Claim(ClaimTypes.Email, employee.Email),
                new Claim(ClaimTypes.Role, employee.Occupation),
            };

                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);

                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties()
                        {
                            IsPersistent = login.RememberLogin
                        });

                        // Use Redirect instead of RedirectToAction
                        //return Redirect(login.ReturnUrl);
                    return RedirectToAction(login.ReturnUrl.Split('/')[2], login.ReturnUrl.Split('/')[1]);
                    }
                }

                ViewBag.Message = "Invalid username or password";
                return View(login);
            
        }
        public async Task<IActionResult> Logout()
        {
            //SignOutAsync is Extension method for SignOut    
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            //Redirect to home page    
            return LocalRedirect("/");
        }
        public IActionResult VerifyEmail()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> VerifyEmail(VerifyEmail verifyEmail)
        {
            if (ModelState.IsValid)
            {
                var user = await _authRepository.FindByName(verifyEmail.Email);
                if (user == null)
                {
                    ModelState.AddModelError("", "Something is wrong");
                    return View(verifyEmail);
                }
                else
                {
                    return RedirectToAction("ChangePassword", "Home", new { Email = user.Email });
                }
                
            }
            return View(verifyEmail);
        }
        [HttpGet]
        public IActionResult ChangePassword(string Email)
        {
            if (string.IsNullOrEmpty(Email))
            {
                return RedirectToAction("VerifyEmail", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePassword changePassword)
        {
            if (!ModelState.IsValid)
            {
                // Find the user by their email
                var user = await _authRepository.FindByName(changePassword.Email);
                if (user != null)
                {
                    // Remove the current password
                    var passwordRemoved = await _authRepository.RemovePassword(user.UserID);
                    if (passwordRemoved)
                    {
                        // Change the password to the new one
                        var passwordChanged = await _authRepository.ChangePassword(user.UserID, changePassword.NewPassword);
                        if (passwordChanged)
                        {
                            return RedirectToAction("Login", "Home");
                        }
                        else
                        {
                            ModelState.AddModelError("", "Failed to change the password.");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to remove the current password.");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Email not found.");
                }
            }
            else
            {
                // Log validation errors if the model is invalid
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine(error.ErrorMessage);  // Log validation errors to the console
                }

                // Add a general error message
                ModelState.AddModelError("", "Something went wrong. Try again.");
            }

            return View(changePassword);  // Return the view with errors, if any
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

        public IActionResult Instagram()
        {
            string instagram = "https://www.instagram.com/";
            return Redirect(instagram);
        }

        public IActionResult Twitter()
        {
            string twitter = "https://x.com/";
            return Redirect(twitter);
        }

        public IActionResult Phone()
        {
            ViewBag.Phonenumber = "041 468 2350";
            return View();
        }

        public IActionResult Facebook()
        {
            string facebook = "https://www.facebook.com/?_rdr";
            return Redirect(facebook);
        }
    }
}
