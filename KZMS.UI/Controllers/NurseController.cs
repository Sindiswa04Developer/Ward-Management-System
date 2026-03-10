using KZMS.Auth.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using KZMS.DataAccess.SqlDatabaseAccess;
using KZMS.Nurse.Repository;
using KZMS.Nurse.Models;
using KZMS.Nurse.Models.Dashboard;
using KZMS.Doctor.Model.Dashboard;
using KZMS.Doctor.Model;
using Rotativa.AspNetCore;



namespace KZMS.UI.Controllers
{
    public class NurseController : Controller
    {
        private readonly INurseRepository _nurse;
        public NurseController(INurseRepository nurse)
        {
            _nurse = nurse;
        }
        //REPORTS




        public async Task<ActionResult> Index()
        {
            NurseCalculation prescription = new NurseCalculation()
            {
                TotalPatientsTreated = await _nurse.GetTreatmentNumber(),
                TotalInstruction = await _nurse.GetInstructionNumber(),
                Vitals = await _nurse.GetVitals(),
                //TotalVisit = await _doctorRepository.GetVisitNumber(),
            };
            return View(prescription);
        }
        public async Task<List<object>> TotalInstructionByDate()
        {
            List<object> data = new List<object>();
            List<TotalntructionByDate> output = await _nurse.GetTotalInstructionByDate();
            var Date = output.Select(x => x.Date).ToList();
            var totals = output.Select(x => x.Total).ToList();
            data.Add(Date);
            data.Add(totals);
            return data;
        }

        public async Task<List<object>> TotalTreatmentsByDate()
        {
            List<object> data = new List<object>();
            List<TotalTreatmentByDate> output = await _nurse.GetTotalTreatmentByDate();
            var Date = output.Select(x => x.Date).ToList();
            var totals = output.Select(x => x.Total).ToList();
            data.Add(Date);
            data.Add(totals);
            return data;
        }

        public async Task<List<object>> TotalVitalsPerNurse()
        {
            List<object> data = new List<object>();
            List<TotalVitalsPerNurse> output = await _nurse.GetTotalVitalsPerNurse();
            var scriptManagerID = output.Select(x => x.nurseID).ToList();
            var totals = output.Select(x => x.Total).ToList();
            data.Add(scriptManagerID);
            data.Add(totals);
            return data;
        }

        //adding instructions and verify with the database and the stored procedures


        public async Task<IActionResult> Instructions()
        {
            await PopulatePatientNames();
            await PopulateNurseNames();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Instructions(AddInstructions Instructions)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await PopulatePatientNames();
                    await PopulateNurseNames();

                    bool addInstruction = await _nurse.addInstructions(Instructions);

                    if (addInstruction)
                    {
                        TempData["msg"] = "Successfully Added";
                        return RedirectToAction(nameof(Instructions));
                    }


                }
                else
                {

                    await PopulatePatientNames();
                    await PopulateNurseNames();
                    TempData["msg"] = "Unsuccessfully Added";
                    return View(Instructions);
                }

            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(Instructions);
            }
            return View(Instructions);
        }

        //to display all the instructions might change it though
        public async Task<IActionResult> DisplayAll()
        {
            var instructions = await _nurse.GetAllAsync();
            return View(instructions);
        }
        //view the instructions

        //public async Task<IActionResult> ViewInstructions()
        //{
        //	var instructions = await _nurse.GetAllAsync();
        //	return View(instructions);
        //}

        [HttpGet]
        public async Task<IActionResult> ViewInstructions(int id)
        {
            //var instruction = await _nurse.GetInstructions();
            
            var viewInstructions = await _nurse.GetInstructions(id);

            return View(viewInstructions);
        }



        public async Task PopulatePatientNames()
        {
            var patients = await _nurse.GetAllPatientNames();
            IEnumerable<SelectListItem> patientList = patients.Select(i => new SelectListItem
            {
                Text = $"{i.FirstName} {i.lastName}",
                Value = i.patientID.ToString()
            });

            ViewBag.PatientList = patientList;
        }

        public async Task PopulateNurseNames()
        {
            var nurses = await _nurse.GetAllNurseNames();
            IEnumerable<SelectListItem> NurseList = nurses.Select(i => new SelectListItem
            {
                Text = $"{i.FirstName} {i.LastName}",
                Value = i.UserID.ToString()
            });

            ViewBag.NurseList = NurseList;
        }
        public async Task PopulateMedicationName()
        {
            var medication = await _nurse.GetAllMedicationNames();
            IEnumerable<SelectListItem> medicationName = medication.OrderBy(i => i.medicationName).Select(i => new SelectListItem
            {
                Text = $"{i.medicationName}",
                Value = i.medicationID.ToString()
            });

            ViewBag.medicationName = medicationName;


        }
        public async Task PopulateMedicationCode()
        {
            var medications = await _nurse.GetAllMedicationCode();
            IEnumerable<SelectListItem> medicationCode = medications.OrderBy(i => i.drugCode).Select(i => new SelectListItem
            {
                Text = $"{i.drugCode}",
                Value = i.medicationID.ToString()
            });

            ViewBag.medicationCode = medicationCode;


        }

        //treatment

        public async Task<IActionResult> TreatPatient()
        {
            await PopulatePatientNames();
            await PopulateMedicationName();
            await PopulateNurseNames();
            await PopulateMedicationCode();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> TreatPatient(Treatment TreatPatient)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await PopulatePatientNames();
                    await PopulateNurseNames();
                    await PopulateMedicationName();
                    await PopulateMedicationCode();



                    bool loadInstructions = await _nurse.addPatientTreatment(TreatPatient);
                    if (loadInstructions)
                    {
                        TempData["msg"] = "Successfylly Added";
                        return RedirectToAction(nameof(TreatPatient));
                    }
                }
                else
                {
                    await PopulatePatientNames();
                    await PopulateNurseNames();
                    await PopulateMedicationName();
                    await PopulateMedicationCode();

                    TempData["msg"] = "Successfylly Added";
                    return View(TreatPatient);
                }
                return View(TreatPatient);
            }
            catch (Exception ex)
            {

                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(TreatPatient);
            }
            return View(TreatPatient);

        }
        public async Task<IActionResult> DisplayAllTreatment()
        {
            var treatment = await _nurse.GetAllTreatments();
            return View(treatment);
        }
        // add vitals

        public async Task<IActionResult> RecordVitals()
        {

            await PopulatePatientNames();
            await PopulateNurseNames();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RecordVitals(RecordVitals RecordVitals)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await PopulatePatientNames();
                    await PopulateNurseNames();




                    bool loadInstructions = await _nurse.AddVitals(RecordVitals);
                    if (loadInstructions)
                    {
                        TempData["msg"] = "Successfylly Added";
                        return RedirectToAction(nameof(RecordVitals));
                    }
                }
                else
                {
                    await PopulatePatientNames();
                    await PopulateNurseNames();


                    TempData["msg"] = "Successfylly Added";
                    return View(RecordVitals);
                }
                return View(RecordVitals);
            }
            catch (Exception ex)
            {

                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(RecordVitals);
            }


        }


        //PDF REPORTS

        public async Task<IActionResult> instructionsPDF()
        {
            // Fetch the list of prescriptions
            var instructions = await _nurse.GetAllAsync();

            //if (prescriptions == null || !prescriptions.Any())
            //{
            //    return NotFound(); // Handle the case where no data is returned
            //}

            //// Prepare the model for the view
            //var model = new SendPrescription
            //{
            //    prescriptions = prescriptions.ToList() // Convert to list and set to model
            //};

            // Generate PDF with Rotativa
            return new ViewAsPdf("instructionsPDF", instructions) // The view 'PrescriptionPDF' must exist in your Views folder
            {
                FileName = "instructionsPDF.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
                CustomSwitches = "--disable-smart-shrinking"
            };



        }
    }
}
