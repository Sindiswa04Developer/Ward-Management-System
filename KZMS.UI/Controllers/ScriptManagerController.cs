using KZMS.Adminstrator.Model;
using KZMS.Auth.Model;
using KZMS.Doctor.Model;
using KZMS.SCRIPTMANAGER.Model;
using KZMS.SCRIPTMANAGER.Repository;
using KZMS.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Prescription = KZMS.SCRIPTMANAGER.Model.Prescription;

namespace KZMS.UI.Controllers
{
    public class ScriptManagerController : Controller
    {
        private readonly IScriptManagerRepository _ScriptManagerRepository;

        public ScriptManagerController(IScriptManagerRepository scriptManagerRepository)
        {
            _ScriptManagerRepository = scriptManagerRepository;
        }

        public async Task <IActionResult>ScriptManagerDashboard()
        {
            
            var pendingPrescriptionsCount = await _ScriptManagerRepository.GetPendingPrescriptionsCount();
            HttpContext.Session.SetInt32("PendingPrescriptions", pendingPrescriptionsCount);
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetPendingPrescriptionsCount()
        {
            
            var pendingPrescriptionsCount = await _ScriptManagerRepository.GetPendingPrescriptionsCount();
            return Json(pendingPrescriptionsCount);
        }

        public async Task<IActionResult> GetAllPrescriptions()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var allprescriptions = await _ScriptManagerRepository.GetAllPrescriptions();
            return View(allprescriptions);
        }


        public async Task<IActionResult> ApprovePrescription(int id)
        {
            // Retrieve the prescription by ID
            var prescription = await _ScriptManagerRepository.GetPrescriptionByID(id);

            if (prescription == null)
            {
                TempData["msg"] = "Prescription not found.";
                TempData["msgType"] = "error"; // Set the message type
                return RedirectToAction(nameof(GetAllPrescriptions));
            }

            // Set the status and date before calling the repository
            prescription.Status = "Approved"; // Default status for approval
            prescription.DateProcessed = DateTime.Now; // Set the current date and time

            // Call the repository to approve the prescription
            bool isApproved = await _ScriptManagerRepository.ApprovePrescription(prescription);

            if (isApproved)
            {
                TempData["msg"] = "Prescription Approved";
                TempData["msgType"] = "success"; // Set the message type
            }
            else
            {
                TempData["msg"] = "Failed to approve prescription";
                TempData["msgType"] = "error"; // Set the message type
            }

            return RedirectToAction(nameof(GetAllPrescriptions));
        }




        public async Task<IActionResult> DeclinePrescription(int id)
        {
            // Retrieve the prescription by ID
            var prescription = await _ScriptManagerRepository.GetPrescriptionByID(id);

            if (prescription == null)
            {
                TempData["msg"] = "Prescription not found.";
                TempData["msgType"] = "error"; // Set the message type
                return RedirectToAction(nameof(GetAllPrescriptions));
            }

            // Set the status and date before calling the repository
            prescription.Status = "Declined"; // Default status for decline
            prescription.DateProcessed = DateTime.Now; // Set the current date and time

            // Call the repository to decline the prescription
            bool isDeclined = await _ScriptManagerRepository.DeclinePrescription(prescription);

            if (isDeclined)
            {
                TempData["msg"] = "Prescription Declined";
                TempData["msgType"] = "success"; // Set the message type
            }
            else
            {
                TempData["msg"] = "Failed to decline prescription";
                TempData["msgType"] = "error"; // Set the message type
            }

            return RedirectToAction(nameof(GetAllPrescriptions));
        }



        [HttpGet]

        public async Task<IActionResult> GetAllProcessedPrescriptions()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var processedprescriptions = await _ScriptManagerRepository.GetAllProcessedPrescriptions();
            return View(processedprescriptions);
        }

        public async Task<IActionResult> GetDeliveries()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var deliveries = await _ScriptManagerRepository.GetDeliveries();
            return View(deliveries);
        }



        public async Task<IActionResult> RecordDelivery(Delivery delivery)
        {
            await GetAllWards();
            await GetAllMedication();
            await GetScriptManagerNames();
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;

            try
            {
                bool recordDelivery = await _ScriptManagerRepository.RecordDelivery(delivery);

                if (recordDelivery)
                {
                    TempData["msg"] = "Delivery Successfully Recorded";
                    TempData["msgType"] = "success"; // Set the message type
                    return RedirectToAction(nameof(GetDeliveries));
                }
                else
                {
                    TempData["msg"] = "Coudn't Record Delivery";
                    TempData["msgType"] = "error"; // Set the message type
                    return View(delivery);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                TempData["msgType"] = "error"; // Set the message type
                return View(delivery);
            }
        }


        public async Task<IActionResult> GetAllWards()
        {
            var wards = await _ScriptManagerRepository.GetAllWards();
            IEnumerable<SelectListItem> wardlist = wards.Select(i => new SelectListItem
            {
                Text = i.WardName,
                Value = i.WardID.ToString()
            });

            ViewBag.Wardslist = wardlist; // Use the wardlist here

            return View(); // Ensure to return a view
        }


        public async Task GetAllMedication()
        {
            var medication = await _ScriptManagerRepository.GetAllMedication();
            IEnumerable<SelectListItem> medications = medication.Select(i => new SelectListItem
            {
                Text = $"{i.MedicationName}",
                Value = i.MedicationID.ToString()
            });
            ViewBag.Medicationlist = medications;
        }

        public async Task GetScriptManagerNames()
        {
            var scriptmanager = await _ScriptManagerRepository.GetAllScriptManagerNames();
            IEnumerable<SelectListItem> ScriptManagerList = scriptmanager.Select(i => new SelectListItem
            {
                Text = $"{i.FirstName} {i.LastName}",
                Value = i.UserID.ToString()
            });

            ViewBag.ScriptManagerList = ScriptManagerList;
        }


        public async Task<ActionResult> PrescriptionCounts()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var prescriptionCounts = await _ScriptManagerRepository.GetPrescriptionCountsAsync();

            // Pass the Prescription model directly to the view
            return View(prescriptionCounts);
        }
    }
}
