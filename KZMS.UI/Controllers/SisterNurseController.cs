using KZMS.SisterNurse.Models;
using KZMS.SisterNurse.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KZMS.UI.Controllers
{
    public class SisterNurseController : Controller
    {
        private readonly ISisterNurseRepository _sisterNurse;
        public SisterNurseController(ISisterNurseRepository sisterNurse)
        {
            _sisterNurse = sisterNurse;
        }

        public IActionResult Index()
        {
            return View();
        }


        public async Task<IActionResult> Instructions()
        {
            await PopulatePatientNames();
            await PopulateNurseNames();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Instructions(AddInstructions instructions)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await PopulatePatientNames();
                    await PopulateNurseNames();

                    bool addInstruction = await _sisterNurse.addInstructions(instructions);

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
                    return View(instructions);
                }

            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(instructions);
            }
            return View(instructions);
        }
        public async Task<IActionResult> DisplayAll()
        {
            var instructions = await _sisterNurse.GetAllAsync();
            return View(instructions);
        }

        public async Task PopulatePatientNames()
        {
            var patients = await _sisterNurse.GetAllPatientNames();
            IEnumerable<SelectListItem> patientList = patients.Select(i => new SelectListItem
            {
                Text = $"{i.FirstName} {i.lastName}",
                Value = i.patientID.ToString()
            });

            ViewBag.PatientList = patientList;
        }

        //ADD VITALS

        public async Task<IActionResult> RecordVitals()
        {

            await PopulatePatientNames();
            await PopulateNurseNames();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RecordVitals(RecordVitals vitals)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await PopulatePatientNames();
                    await PopulateNurseNames();




                    bool loadInstructions = await _sisterNurse.AddVitals(vitals);
                    if (loadInstructions)
                    {
                        TempData["msg"] = "Successfylly Added";
                        return RedirectToAction(nameof(vitals));
                    }
                }
                else
                {
                    await PopulatePatientNames();
                    await PopulateNurseNames();


                    TempData["msg"] = "Successfylly Added";
                    return View(vitals);
                }
                return View(vitals);
            }
            catch (Exception ex)
            {

                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(vitals);
            }
            return View(vitals);

        }



        //we must get the sister nurse name not the normal nurse which is me  i added the stored procedure however cant test says theres errors sp_AllSisterNurseNames

        public async Task PopulateNurseNames()
        {
            var nurses = await _sisterNurse.GetAllNurseNames();
            IEnumerable<SelectListItem> NurseList = nurses.Select(i => new SelectListItem
            {
                Text = $"{i.FirstName} {i.LastName}",
                Value = i.UserID.ToString()
            });

            ViewBag.NurseList = NurseList;
        }
        public async Task PopulateMedicationName()
        {
            var medication = await _sisterNurse.GetAllMedicationNames();
            IEnumerable<SelectListItem> medicationName = medication.OrderBy(i => i.medicationName).Select(i => new SelectListItem
            {
                Text = $"{i.medicationName}",
                Value = i.medicationID.ToString()
            });

            ViewBag.medicationName = medicationName;


        }
        public async Task PopulateMedicationCode()
        {
            var medications = await _sisterNurse.GetAllMedicationCode();
            IEnumerable<SelectListItem> medicationCode = medications.OrderBy(i => i.drugCode).Select(i => new SelectListItem
            {
                Text = $"{i.drugCode}",
                Value = i.medicationID.ToString()
            });

            ViewBag.medicationCode = medicationCode;


        }

      


        //TREATMENT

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



                    bool loadInstructions = await _sisterNurse.addPatientTreatment(TreatPatient);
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
    }
}
