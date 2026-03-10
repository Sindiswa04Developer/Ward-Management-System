using KZMS.STOCKMANAGER.Repository;
using KZMS.STOCKMANAGER.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using KZMS.Adminstrator.Model;
using KZMS.SCRIPTMANAGER.Model;
using Consumables = KZMS.STOCKMANAGER.Models.Consumables;

namespace KZMS.UI.Controllers
{
    public class StockManagerController : Controller
    {

        private readonly IStockManagerRepository _StockManagerRepository;

        public StockManagerController(IStockManagerRepository StockManagerRepository)
        {
            _StockManagerRepository = StockManagerRepository;
        }
        public IActionResult StockManagerDashboard()
        {
            return View("StockManagerDashboard");
        }
        public async Task<IActionResult> ConsumablesLevels()
        {
            ViewBag.ShowWelcomeMessage = false;
            ViewBag.UseWhiteBackground = true;
            var consumableslevels = await _StockManagerRepository.ConsumablesLevels();
            return View(consumableslevels);
        }

        public async Task<IActionResult> GetAllConsumables()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var consumables = await _StockManagerRepository.GetAllConsumables();
            return View(consumables);
        }

        public async Task<IActionResult> WeeklyStockTake()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var consumables = await _StockManagerRepository.GetAllConsumables();
            return View(consumables);
        }

		[HttpGet]
		public async Task<IActionResult> EditConsumable(int id)
		{
			ViewBag.UseWhiteBackground = true;
			ViewBag.ShowWelcomeMessage = false;
			var consumables = await _StockManagerRepository.GetConsumableByID(id);
			return View(consumables);
		}

        [HttpPost]
        public async Task<IActionResult> EditConsumable(Consumables consumables)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;

            try
            {
                if (!ModelState.IsValid)
                {
                    bool updateRecord = await _StockManagerRepository.UpdateConsumables(consumables);

                    if (updateRecord)
                    {
                        TempData["msg"] = "Consumable Successfully Updated";
                        TempData["msgType"] = "success";
                        return RedirectToAction(nameof(GetAllConsumables));
                    }
                    else
                    {
                        TempData["msg"] = "Could not update";
                        TempData["msgType"] = "error";
                        return View(consumables);
                    }
                }
                else
                {
                    TempData["msg"] = "Invalid data provided.";
                    TempData["msgType"] = "error";
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong: " + ex.Message;
                TempData["msgType"] = "error";
            }

            return View(consumables);
        }


        public async Task GetConsumables()
        {
            var consumable = await _StockManagerRepository.Consumables();
            IEnumerable<SelectListItem> ConsumableList = consumable.Select(i => new SelectListItem
            {
                Text = $"{i.Name}",
                Value = i.ConsumablesID.ToString()
            });

            ViewBag.ConsumableList = ConsumableList;
        }

        public async Task<IActionResult> GetOrders()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var orders = await _StockManagerRepository.GetOrders();
            return View(orders);
        }


        public async Task<IActionResult> RequestOrder(Consumables consumables)
        {
            await GetConsumables();
            await GetStockManagerNames();
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;

            try
            {
                bool request = await _StockManagerRepository.RequestOrder(consumables);

                if (request)
                {
                    TempData["msg"] = "Order Successfully Requested";
                    TempData["msgType"] = "success";
                    return RedirectToAction(nameof(GetOrders));
                }
                else
                {
                    TempData["msg"] = "Couldn't Request Order";
                    TempData["msgType"] = "error";
                    return View(consumables);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                TempData["msgType"] = "error";
                return View(consumables);
            }
        }


        public async Task GetStockManagerNames()
        {
            var stockmanager = await _StockManagerRepository.GetAllStockManagerNames();
            IEnumerable<SelectListItem> StockManagerList = stockmanager.Select(i => new SelectListItem
            {
                Text = $"{i.FirstName} {i.LastName}",
                Value = i.UserID.ToString()
            });

            ViewBag.StockManagerList = StockManagerList;
        }

    }
}
