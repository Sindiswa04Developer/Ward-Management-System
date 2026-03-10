using KZMS.Adminstrator.Model;
using KZMS.Adminstrator.Model.Dashboard;
using KZMS.Adminstrator.Repository;
using KZMS.Doctor.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KZMS.UI.Models;
using KZMS.STOCKMANAGER.Models;

namespace KZMS.UI.Controllers
{

    [Authorize(Roles = "Admin")]
    public class AdministratorController : Controller
    {

        private readonly IUserRepository _userRepository;

        public AdministratorController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AdminDashboard()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Employees()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var users = await _userRepository.GetAllAsync();

            if (users == null)
            {
                users = new List<User>(); // Return an empty list if null
            }

            return PartialView("_Employees", users); // Return a partial view
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee(User user, IFormFile file)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                byte[] fileData = null;
                if (file != null && file.Length > 0)
                {
                    using (var ms = new MemoryStream())
                    {
                        await file.CopyToAsync(ms);
                        fileData = ms.ToArray();
                    }
                    user.Picture = fileData;
                }
                bool addUser = await _userRepository.AddUser(user);

                if (addUser)
                {
                    TempData["msg"] = "Employee Successfully Added";
					TempData["msgType"] = "success";
					return RedirectToAction(nameof(Employees));
                }
                else
                {
                    TempData["msg"] = "Couldn't Add Employee";
                    return View(user);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(user);
            }

        }

        public async Task<IActionResult> CapacityOverview()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var capacityData = await _userRepository.GetCapacityDataAsync();
            return View(capacityData);
        }

        public IActionResult Welcome()
        {
            return View();
        }

        public IActionResult Consumables()
        {
            return PartialView(); // Partial view for consumables
        }

        public IActionResult Medication()
        {
            return PartialView(); // Partial view for medication
        }

        public IActionResult Allergies()
        {
            return PartialView(); // Partial view for allergies
        }

        public IActionResult MedicalConditions()
        {
            return PartialView(); // Partial view for medicalconditions
        }


        [HttpPost]

        public async Task<List<object>> TotalOccupation()
        {
            List<object> data = new List<object>();
            List<TotalOccupation> output = await _userRepository.GetTotalOccupations();
            var occupation = output.Select(x => x.Occupation).ToList();
            var totals = output.Select(x => x.Total).ToList();
            data.Add(occupation);
            data.Add(totals);
            return data;
        }
        public IActionResult Add()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Add(User user, IFormFile file)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;

            try
            {
                byte[] fileData = null;
                if (file != null && file.Length > 0)
                {
                    using (var ms = new MemoryStream())
                    {
                        await file.CopyToAsync(ms);
                        fileData = ms.ToArray();
                    }
                    user.Picture = fileData;
                }

                bool addUser = await _userRepository.AddUser(user);

                if (addUser)
                {
                    TempData["msg"] = "Employee Successfully Added";
                    TempData["msgType"] = "success"; 
                    return RedirectToAction(nameof(DisplayAll));
                }
                else
                {
                    TempData["msg"] = "Couldn't Add Employee";
                    TempData["msgType"] = "error";
                    return View(user);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                TempData["msgType"] = "error"; 
                return View(user);
            }
        }


        public async Task<IActionResult> EditUser(int id)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var user = await _userRepository.GetByIdAsync(id);
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(User user, IFormFile file)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            User employee = await _userRepository.GetByIdAsync(user.UserID);
            byte[] fileData = null;

            if (file != null && file.Length != 0)
            {
                using (var ms = new MemoryStream())
                {
                    await file.CopyToAsync(ms);
                    fileData = ms.ToArray();
                }
                user.Picture = fileData;
            }
            else
            {
                user.Picture = employee.Picture;
            }

            EM mss = new EM
            {
                user = user
            };


            if (ModelState.IsValid)
            {
                await _userRepository.UpdateUser(user);
                TempData["msg"] = "Employee Successfully Updated";
				TempData["msgType"] = "success";
				return RedirectToAction(nameof(DisplayAll));
            }

            return View(user);

        }
        public async Task<IActionResult> DisplayAll()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var users = await _userRepository.GetAllAsync();
            return View(users);
        }

        public async Task<IActionResult> Delete(int id)
        {
            bool deleteResult = await _userRepository.DeleteUser(id);
            if (deleteResult)
            {
                TempData["msg"] = "Employee Deleted Successfully!";
                TempData["msgType"] = "success";
            }
            else
            {
                TempData["msg"] = "Consumable Couldn't be Added";
            }
            return RedirectToAction(nameof(Employees));
        }

        public IActionResult AddConsumables()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddConsumables(Adminstrator.Model.Consumables consumables)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                bool addConsumable = await _userRepository.AddConsumables(consumables);

                if (addConsumable)
                {
                    TempData["msg"] = "Consumable Successfully Added";
					TempData["msgType"] = "success";
					return RedirectToAction(nameof(GetAllConsumables));
                }
                else
                {
                    TempData["msg"] = "Consumable Coudnt be Added";
                    return View(consumables);
                }


            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(consumables);
            }
        }
        [HttpGet]
        public async Task<IActionResult> EditConsumable(int id)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var consumables = await _userRepository.GetConsumableByID(id);
            return View(consumables);
        }

        [HttpPost]
        public async Task<IActionResult> EditConsumable(Adminstrator.Model.Consumables consumables)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                if (!ModelState.IsValid)
                {

                    bool updateRecord = await _userRepository.UpdateConsumables(consumables);

                    if (updateRecord)
                    {
                        TempData["msg"] = "Consumable Successfully Updated";
						
						TempData["msgType"] = "success";
						return RedirectToAction(nameof(GetAllConsumables));
                    }
                    else
                    {

                        TempData["msg"] = "Could not update consumable";
                        return View(consumables);
                    }
                }
            }

            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong!!";
            }



            return View(consumables);
        }

        public async Task<IActionResult> GetAllConsumables()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var consumables = await _userRepository.GetAllConsumables();
            return View(consumables);
        }

        public IActionResult AddMedication()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddMedication(Medication medication)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                bool addMedication = await _userRepository.AddMedication(medication);

                if (addMedication)
                {
                    TempData["msg"] = "Medication Successfully Added";
					TempData["msgType"] = "success";
					return RedirectToAction(nameof(GetAllMedication));
                }
                else
                {
                    TempData["msg"] = "Coudnt Add Medication";
                    return View(medication);
                }


            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(medication);
            }
        }
        [HttpGet]
        public async Task<IActionResult> EditMedication(int id)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var medication = await _userRepository.GetMedicationByID(id);
            return View(medication);
        }
        [HttpPost]
        public async Task<IActionResult> EditMedication(Medication medication)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                
                   
                bool updateRecord = await _userRepository.UpdateMedication(medication);

                if (updateRecord)
                {
                    TempData["msg"] = "Medication Successfully Updated";
					TempData["msgType"] = "success";
					return RedirectToAction(nameof(GetAllMedication));

                }
                else
                {
                    TempData["msg"] = "Could not update medication";
                    return View(medication);
                }
            }

            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong!!";
                return View(medication);
            }
           
        }

        public async Task<IActionResult> GetAllMedication()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var medication = await _userRepository.GetAllMedication();
            return View(medication);
        }

        public IActionResult AddAllergy()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddAllergy(Allergies allergies)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                bool addAllergy = await _userRepository.AddAllergy(allergies);

                if (addAllergy)
                {
                    TempData["msg"] = "Allergy Successfully Added";
					TempData["msgType"] = "success";
					return RedirectToAction(nameof(GetAllAllergies));
                }
                else
                {
                    TempData["msg"] = "Coudnt add allergy";
                    return View(allergies);
                }


            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(allergies);
            }
        }
        public async Task<IActionResult> EditAllergy(int id)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var allergies = await _userRepository.GetAllergiesByID(id);
            return View(allergies);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAllergy(Allergies allergies)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
               
              

                    bool updateRecord = await _userRepository.UpdateAllergy(allergies);

                    if (updateRecord)
                    {
                        TempData["msg"] = "Allergy Successfully Updated";
					    TempData["msgType"] = "success";
					return RedirectToAction(nameof(GetAllAllergies));
                    }
                    else
                    {

                        TempData["msg"] = "Could not update";
                        return View(allergies);
                    }
                
            }

            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong!!";
            }



            return View(allergies);
        }
        public async Task<IActionResult> GetAllAllergies()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var allergies = await _userRepository.GetAllAllergies();
            return View(allergies);
        }

        public IActionResult AddWard()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddWard(Wards wards)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                bool addAllergy = await _userRepository.AddWard(wards);

                if (addAllergy)
                {
                    TempData["msg"] = "Ward Successfully Added";
					TempData["msgType"] = "success";
					return RedirectToAction(nameof(GetAllWards));
                }
                else
                {
                    TempData["msg"] = "Coudnt add Ward";
                    return View(wards);
                }


            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(wards);
            }
        }
        public async Task<IActionResult> EditWard(int id)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var wards = await _userRepository.GetWardByID(id);
            return View(wards);
        }

        [HttpPost]
        public async Task<IActionResult> EditWard(Wards wards)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                if (!ModelState.IsValid)
                {

                    bool updateRecord = await _userRepository.UpdateWard(wards);

                    if (updateRecord)
                    {
                        TempData["msg"] = "Ward Successfully Updated";
						TempData["msgType"] = "success";
						return RedirectToAction(nameof(GetAllWards));
                    }
                    else
                    {

                        TempData["msg"] = "Could not update";
                        return View(wards);
                    }
                }
            }

            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong!!";
            }



            return View(wards);

        }
        public async Task<IActionResult> GetAllWards()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var wards = await _userRepository.GetAllWards();
            return View(wards);
        }

        public async Task<IActionResult> AllMedicalConditions()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var allergies = await _userRepository.GetAllAllergies();
            return View(allergies);
        }
        public async Task<IActionResult> GetAllMedicalConditions()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var medicalConditions = await _userRepository.GetAllMedicalConditions();
            return View(medicalConditions);
        }

        //public async Task<ActionResult> WardCapacityChartAsync()
        //{
        //    var wardCapacities = (await GetWardCapacityByType()).Select(w => new WardCapacity);
        //    var chartData = wardCapacities.Select(wc => new
        //    {
        //        label = wc.WardType,
        //        value = wc.PercentageCapacity
        //    });

        //    return View(chartData);
        //}

        private async Task<IEnumerable<object>> GetWardCapacityByType()
        {
            throw new NotImplementedException();
        }

        public async Task<IActionResult> AddMedicalCondition(MedicalConditions medicalConditions)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                bool addAllergy = await _userRepository.AddMedicalCondition(medicalConditions);

                if (addAllergy)
                {
                    TempData["msg"] = "Medical Condition Successfully Added";
					TempData["msgType"] = "success";
					return RedirectToAction(nameof(GetAllMedicalConditions));
                }
                else
                {
                    TempData["msg"] = "Unsuccessfully Added";
                    return View(medicalConditions);
                }


            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(medicalConditions);
            }
        }

        public async Task<IActionResult> UpdateMedicalCondition(int id)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var medicalconditions = await _userRepository.GetMedicalConditionByID(id);
            return View(medicalconditions);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateMedicalCondition(MedicalConditions medicalConditions)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                if (!ModelState.IsValid)
                {

                    bool updateRecord = await _userRepository.UpdateMedicalCondition(medicalConditions);

                    if (updateRecord)
                    {
                        TempData["msg"] = "Medical Condition Successfully Updated";
						TempData["msgType"] = "success";
						return RedirectToAction(nameof(GetAllMedicalConditions));
                    }
                    else
                    {

                        TempData["msg"] = "Could not update";
                        return View(medicalConditions);
                    }
                }
            }

            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong!!";
            }



            return View(medicalConditions);
        }

        public async Task<IActionResult>ConsumablesLevels()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var consumableslevels = await _userRepository.ConsumablesLevels();
            return View(consumableslevels);
        }

        public async Task<IActionResult> MedicationLevels()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var medicationlevels = await _userRepository.MedicationLevels();
            return View(medicationlevels);
        }

        public async Task<IActionResult> GetAllergyTypeCounts()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var typeCounts = await _userRepository.GetTypeCounts();
            return View(typeCounts);
        }

        public async Task<IActionResult> AllergyChart()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;

            var allergyCounts = await _userRepository.GetAllergyCountsAsync();
            var labels = allergyCounts.Select(a => a.Type).ToArray();
            var counts = allergyCounts.Select(a => a.Count).ToArray();

            ViewBag.Labels = labels;
            ViewBag.Counts = counts;

            return View();
        }

        public async Task<IActionResult> MedicalConditionsChart()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;

            var allergyCounts = await _userRepository.GetMedicalConditionsCountsAsync();
            var labels = allergyCounts.Select(a => a.Type).ToArray();
            var counts = allergyCounts.Select(a => a.Count).ToArray();

            ViewBag.Labels = labels;
            ViewBag.Counts = counts;

            return View();
        }

        public async Task<IActionResult> CombinedReport()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;

            // Fetching data for all charts
            var allergyCounts = await _userRepository.GetAllergyCountsAsync();
            ViewBag.AllergyLabels = allergyCounts.Select(a => a.Type).ToArray();
            ViewBag.AllergyCounts = allergyCounts.Select(a => a.Count).ToArray();

            var medicalConditionsCounts = await _userRepository.GetMedicalConditionsCountsAsync();
            ViewBag.ConditionLabels = medicalConditionsCounts.Select(a => a.Type).ToArray();
            ViewBag.ConditionCounts = medicalConditionsCounts.Select(a => a.Count).ToArray();

            var capacityData = await _userRepository.GetCapacityDataAsync();
            ViewBag.CapacityLabels = capacityData.Select(c => c.WardType).ToArray();
            ViewBag.CapacityCounts = capacityData.Select(c => c.Percentage).ToArray();

            var consumablesLevels = await _userRepository.ConsumablesLevels();
            ViewBag.ConsumableLabels = consumablesLevels.Select(c => c.Type).ToArray();
            ViewBag.ConsumableCounts = consumablesLevels.Select(c => c.Percentage).ToArray();

            var medicationLevels = await _userRepository.MedicationLevels();
            ViewBag.MedicationLabels = medicationLevels.Select(m => m.Type).ToArray();
            ViewBag.MedicationCounts = medicationLevels.Select(m => m.Percentage).ToArray();

            return View();
        }

        public async Task<ActionResult> ActiveEmployeesByOccupation()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var data = await _userRepository.GetActiveEmployeesByOccupationAsync();
            return View(data);
        }

        public async Task<IActionResult> AddBusinessInfo(BusinessInfo businessInfo)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                bool addBusinessInfo = await _userRepository.AddBusinessInfo(businessInfo);

                if (addBusinessInfo)
                {
                    TempData["msg"] = "Business Info Successfully Added";
                    TempData["msgType"] = "success";
                    return RedirectToAction(nameof(GetAllBusinessInfo));
                }
                else
                {
                    TempData["msg"] = "Coudn't Add Businness Info";
                    return View(businessInfo);
                }


            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(businessInfo);
            }
        }

        public async Task<IActionResult> GetAllBusinessInfo()
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var businessinfo = await _userRepository.GetAllBusinessInfo();
            return View(businessinfo);
        }

        public async Task<IActionResult> UpdateBusinessInfo(int id)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            var businessinfo = await _userRepository.GetBusinessInfoByID(id);
            return View(businessinfo);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateBusinessInfo(BusinessInfo businessInfo)
        {
            ViewBag.UseWhiteBackground = true;
            ViewBag.ShowWelcomeMessage = false;
            try
            {
                if (ModelState.IsValid)
                {

                    bool updateRecord = await _userRepository.UpdateBusinessInfo(businessInfo);

                    if (updateRecord)
                    {
                        TempData["msg"] = "Business info Successfully Updated";
                        TempData["msgType"] = "success";
                        return RedirectToAction(nameof(GetAllBusinessInfo));
                    }
                    else
                    {

                        TempData["msg"] = "Could not update Business Info";
                        return View(businessInfo);
                    }
                }
            }

            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong!!";
            }



            return View(businessInfo);
        }

    //    public async Task<IActionResult> AddSettings()
    //    {

    //        return View();
    //    }

    //    [HttpPost]
    //    public async Task<IActionResult> AddSettings(Settings settings)
    //    {
    //        try
    //        {
    //            if (ModelState.IsValid)
    //            {

    //                bool addInstruction = await _userRepository.AddSettings(settings);

    //                if (addInstruction)
    //                {
    //                    TempData["msg"] = "Successfully Added";
    //                    return RedirectToAction(nameof(GetSettings));
    //                }


    //            }
    //            else
    //            {
                   
    //                TempData["msg"] = "Unsuccessfully Added";
    //                return View(settings);
    //            }

    //        }
    //        catch (Exception ex)
    //        {
    //            TempData["msg"] = $"An error occurred: {ex.Message}";
    //            return View(settings);
    //        }
    //        return View(settings);
    //    }

    //    public async Task<IActionResult> GetSettings(int id)
    //    {
           
    //        var businessinfo = await _userRepository.GetSettingsByID(id);
    //        return View(businessinfo);
    //    }
    }

}