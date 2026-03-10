using KZMS.Doctor.Model;
using KZMS.Doctor.Model.Dashboard;
using KZMS.WardAdmin.Models;
using KZMS.WardAdmin.Models.Dashboard;
using KZMS.WardAdmin.WardAdminRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rotativa.AspNetCore;

namespace KZMS.UI.Controllers
{
    public class WardAdminController : Controller
    {
        private readonly IWardAdminRepository _WardAdminRepository;

        public async Task< IActionResult> Index()
        {
            AvailableDoctorsTotal availableDoctors = new AvailableDoctorsTotal()
            {
                TotalDoctors = await _WardAdminRepository.GetTotalAvailableDoctors(),


            };
            return View(availableDoctors);
        }
        public WardAdminController(IWardAdminRepository WardAdminRepository)
        {
            _WardAdminRepository = WardAdminRepository;

        }

        public async Task<IActionResult> PatientsPDF()
        {
            // Fetch the list of prescriptions
            var patients = await _WardAdminRepository.GetAllPatientFolder();

         

            // Generate PDF with Rotativa
            return new ViewAsPdf("PatientsPDF", patients) // The view 'PrescriptionPDF' must exist in your Views folder
            {
                FileName = "PatientsPDF.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
                CustomSwitches = "--disable-smart-shrinking"
            };


        }
            public IActionResult DashboardAsync()
        {

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> AddPatientFolder()
        {

            await PopulateMedicationName();
            await PopulateAllergyName();
            await PopulateConditionName();
            await PopulateDoctorNames();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddPatientFolder(PatientFolder folder)
        {

            try
            {
                if (ModelState.IsValid)
                {
                    await PopulateMedicationName();
                    await PopulateAllergyName();
                    await PopulateConditionName();
                    await PopulateDoctorNames();


                    bool AddPatientFolder = await _WardAdminRepository.AddPatientFolder(folder);

                    if (AddPatientFolder)
                    {
                        TempData["msg"] = "Successfully Added";
                        return RedirectToAction(nameof(DisplayAll));
                    }
                    //



                }
                else
                {
                    await PopulateMedicationName();
                    await PopulateDoctorNames();
                    await PopulateAllergyName();
                    await PopulateConditionName();
                    TempData["msg"] = "Unsuccessfully Added";
                    return View(folder);
                }

                if (folder.ConditionID == null)
                    return View(folder);
                else { bool p = await _WardAdminRepository.AddPatientFolder(folder); }

               
            }
            catch (Exception ex)
            {
                TempData["message"] = "Something went wrong!!";
            }



            return RedirectToAction(nameof(DisplayAll));
        }

        [HttpGet]
        public async Task<IActionResult> EditPatientFolder(int id)
        {
            await PopulateMedicationName();
            await PopulateAllergyName();
            await PopulateConditionName();
            await PopulateDoctorNames();
            var folder = await _WardAdminRepository.GetByIdAsync(id);
           
            return View(folder);
        }

        [HttpPost]
        public async Task<IActionResult> EditPatientFolder(PatientFolder folder)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(folder);
                bool updateRecord = await _WardAdminRepository.UpdateAsync(folder);

                if (updateRecord)
                    TempData["message"] = "Successfully Added";
                else
                    TempData["message"] = "Not Added";
            }

            catch (Exception ex)
            {
                TempData["message"] = "Unsuccessful!!!!";

                await PopulateMedicationName();
                await PopulateAllergyName();
                await PopulateConditionName();
                await PopulateDoctorNames();
            }
            return RedirectToAction(nameof(DisplayAll));
        }

        public async Task<IActionResult> DisplayAll()
        {

            var folder = await _WardAdminRepository.GetAllPatientFolder();
            return View(folder);
         
        }



        //public async Task<IActionResult> DeletePatientFolder(int EmployeeId)
        //{
        //    var deleteResult = await _WardAdminRepository.DeletePatientFolder(EmployeeId);
        //    return RedirectToAction(nameof(DisplayAll));
        //}

        public async Task PopulateMedicationName()
        {
            var Medications = await _WardAdminRepository.GetAllMedicationNames();
            IEnumerable<SelectListItem> MedicationList = Medications.Select(i => new SelectListItem
            {
                Text = $"{i.MedicationName}",
                Value = i.MedicationID.ToString()
            });

            ViewBag.MedicationList = MedicationList;
        }
        public async Task PopulateAllergyName()
        {
            var Allergy = await _WardAdminRepository.GetAllAllergyNames();
            IEnumerable<SelectListItem> AllergyList = Allergy.Select(i => new SelectListItem
            {
                Text = $"{i.AllergyName}",
                Value = i.AllergyID.ToString()
            });

            ViewBag.AllergyList = AllergyList;
        }
        public async Task PopulateConditionName()
        {
            var Condition = await _WardAdminRepository.GetAllConditionsNames();
            IEnumerable<SelectListItem> ConditionList = Condition.Select(i => new SelectListItem
            {
                Text = $"{i.ConditionName}",
                Value = i.ConditionID.ToString()
            });

            ViewBag.ConditionList = ConditionList;
        }
      

        //AssognDoc

        public async Task<IActionResult> AssignDoctor()
        {


            await PopulateDoctorNames();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AssignDoctor(Assignment assignment)
        {

            try
            {
                if (ModelState.IsValid)
                {

                    await PopulateDoctorNames();



                    bool AssignPatient = await _WardAdminRepository.AssignDoctor(assignment);

                    if (AssignPatient)
                    {
                        TempData["msg"] = "Successfully Added";
                        return RedirectToAction(nameof(DisplayAll));
                    }


                }
                else
                {

                    await PopulateDoctorNames();

                    TempData["msg"] = "Unsuccessfully Added";
                    return View(assignment);
                }

                if (assignment.DoctorID == null)
                    return View(assignment);
                else { bool p = await _WardAdminRepository.AssignDoctor(assignment); }
            }
            catch (Exception ex)
            {
                TempData["message"] = "Something went wrong!!";
            }

            return RedirectToAction(nameof(DisplayAll));
        }




        public async Task PopulateDoctorNames()
        {
            var doctors = await _WardAdminRepository.GetAllDoctorNames();
            IEnumerable<SelectListItem> DoctorList = doctors.Select(i => new SelectListItem
            {
                Text = $"{i.FirstName} {i.LastName}",
                Value = i.UserID.ToString()
            });

            ViewBag.DoctorList = DoctorList;


        }

        //AVAILABLE DOCTORS

        public async Task<IActionResult> AvailableDoctors()
        {
            var users = await _WardAdminRepository.GetAllAvailableDoctors(); // Assuming this gets user data with the image
            return View(users);
        }
        //bed Availablity

        [HttpGet]
        public async Task<IActionResult> AddBed()
        {

            await PopulateWardNames();


            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddBed(Bed bed)
        {

            try
            {
                if (ModelState.IsValid)
                {
                    await PopulateWardNames();



                    bool AddBed = await _WardAdminRepository.AddBed(bed);

                    if (AddBed)
                    {
                        TempData["msg"] = "Successfully Added";
                        return RedirectToAction(nameof(DisplayBed));
                    }


                }
                else
                {

                    await PopulateWardNames();

                    TempData["msg"] = "Unsuccessfully Added";
                    return View(bed);
                }

                if (bed.BedID == null)
                    return View(bed);
                else { bool p = await _WardAdminRepository.AddBed(bed); }


            }
            catch (Exception ex)
            {
                TempData["message"] = "Something went wrong!!";
            }

            return RedirectToAction(nameof(DisplayBed));
        }


        public async Task<IActionResult> EditBed(int id)
        {
            await PopulateWardNames();
            var bed = await _WardAdminRepository.GetBedByID(id);

         
            return View(bed);
        }

        [HttpPost]
        public async Task<IActionResult> EditBed(Bed bed)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(bed);
                bool updateRecord = await _WardAdminRepository.EditBed(bed);

                if (updateRecord)
                    TempData["message"] = "Successfully Added";
                else
                    TempData["message"] = "Not Added";
            }

            catch (Exception ex)
            {
                TempData["message"] = "Unsuccessful!!!!";

                await PopulateWardNames();
            }
            return RedirectToAction(nameof(DisplayBed));
        }

        public async Task<IActionResult> DisplayBed()
        {
            var bed = await _WardAdminRepository.GetAllAsync();
            return View(bed);
        }

        public async Task<IActionResult> DeleteBed(int AssignmentId)
        {
            var deleteResult = await _WardAdminRepository.DeleteBed(AssignmentId);
            return RedirectToAction(nameof(DisplayBed));
        }

        public async Task PopulateWardNames()
        {
            var ward = await _WardAdminRepository.GetAllWardNames();
            IEnumerable<SelectListItem> WardList = ward.Select(i => new SelectListItem
            {
                Text = $"{i.WardName}",
                Value = i.WardID.ToString()
            });

            ViewBag.WardList = WardList;
        }
        //discharge
        public async Task<IActionResult> DisplayAllPatients()
        {
            var folder = await _WardAdminRepository.GetPatients();
            return View(folder);
        }

        public async Task<IActionResult> DeletePatientFolder(int id)
        {
            var deleteResult = await _WardAdminRepository.DeletePatientFolder(id);
            return RedirectToAction(nameof(DisplayAllPatients));
        }
        ///////
        ///

        public async Task<List<object>> TotalPatientsAdmittedByDateTime()
        {
            List<object> data = new List<object>();
            List<TotalPatientsAdmittedByDateTime> output = await _WardAdminRepository.GetTotalPatientsAdmittedByDate();
            var Date = output.Select(x => x.Admissiontime).ToList();
            var totals = output.Select(x => x.Total).ToList();
            data.Add(Date);
            data.Add(totals);
            return data;
        }
        ////
        //public async Task<List<object>> TotalBeds()
        //{
        //    List<object> BedTotal = new List<object>();
        //    List<TotalBeds> output = await _WardAdminRepository.GetTotalBeds();
        //}
        //////public async Task<List<object>> TotalBeds(Bed bed)
        //////{
        //////    List<object> status = new List<object>();
        //////    List<TotalBeds> output = await _WardAdminRepository.GetTotalBeds(bed);
        //////    var Status = output.Select(x => x.Status).ToList();
        //////    var totals = output.Select(x => x.Status).ToList();
        //////    status.Add(Status);
        //////    status.Add(totals);
        //////    return status;
        //////}

    }
}
