using KZMS.Adminstrator.Model;
using KZMS.Doctor.Model;
using KZMS.Doctor.Model.Dashboard;
using KZMS.Doctor.Repository;
using KZMS.UI.Services;
using KZMS.WardAdmin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rotativa.AspNetCore;
using System;
using System.Security.Claims;


namespace KZMS.UI.Controllers
{

    [Authorize (Roles = "Doctor")]
    public class DoctorController : Controller
    {
        private readonly int UserID;
        private readonly IUserInfoService _service;
        private readonly IDoctorRepository _doctorRepository;

        public DoctorController( IUserInfoService service, IDoctorRepository doctorRepository)
        {
            _service = service;
            UserID = _service.GetLoggedInUser();
            _doctorRepository = doctorRepository;
        }

        public async Task<ActionResult> Index()
        {



            PrescriptionCalculation prescription = new PrescriptionCalculation()
            {
                TotalPrescription = await _doctorRepository.GetPrescriptionNumber(),
                TotalInstruction = await _doctorRepository.GetInstructionNumber(),
                PrescriptionForwarded = await _doctorRepository.GetForwardedPrescriptions(),
                TotalVisit = await _doctorRepository.GetVisitNumber(),
            };
            return View(prescription);

        }
        public async Task<List<object>> TotalPrescriptionByDate()
        {
            List<object> data = new List<object>();
            List<TotalPrescriptionByDate> output = await _doctorRepository.GetTotalPrescriptionByDate();
            var Date = output.Select(x => x.Date).ToList();
            var totals = output.Select(x => x.Total).ToList();
            data.Add(Date);
            data.Add(totals);
            return data;
        }
        public async Task<List<object>> TotalInstructionByDate()
        {
            List<object> data = new List<object>();
            List<TotalnstructionByDate> output = await _doctorRepository.GetTotalInstructionByDate();
            var Date = output.Select(x => x.Date).ToList();
            var totals = output.Select(x => x.Total).ToList();
            data.Add(Date);
            data.Add(totals);
            return data;
        }

        public async Task<List<object>> TotalPrescriptionPerScriptManager()
        {
            List<object> data = new List<object>();
            List<TotalPrescriptionPerScriptManager> output = await _doctorRepository.GetTotalPrescriptionPerScriptManager();
            var scriptManagerID = output.Select(x => x.ScriptManagerID).ToList();
            var totals = output.Select(x => x.Total).ToList();
            data.Add(scriptManagerID);
            data.Add(totals);
            return data;
        }

        public async Task<List<object>> TotalPrescriptionPerPatient()
        {
            List<object> data = new List<object>();
            List<TotalPrescriptionPerPatient> output = await _doctorRepository.GetTotalPrescriptionPerPatient();
            var patientID = output.Select(x => x.PatientID).ToList();
            var totals = output.Select(x => x.Total).ToList();
            data.Add(patientID);
            data.Add(totals);
            return data;
        }

        public async Task<IActionResult> PrescriptionPDF()
        {
            // Fetch the list of prescriptions
            var prescriptions = await _doctorRepository.GetPrescription();

            if (prescriptions == null || !prescriptions.Any())
            {
                return NotFound(); // Handle the case where no data is returned
            }

            // Prepare the model for the view
            var model = new SendPrescription
            {
                prescriptions = prescriptions.ToList() // Convert to list and set to model
            };

            // Generate PDF with Rotativa
            return new ViewAsPdf("PrescriptionPDF", model) // The view 'PrescriptionPDF' must exist in your Views folder
            {
                FileName = "PrescriptionPDF.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
                CustomSwitches = "--disable-smart-shrinking"
            };
        }


        public async Task<IActionResult> AddInstruction()
        {
            await PopulatePatientNames();
            await PopulateNurseNames();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddInstruction(NurseInstructions instructions)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await PopulatePatientNames();
                    await PopulateNurseNames();

                    bool addInstruction = await _doctorRepository.AddInstruction(instructions);

                    if (addInstruction)
                    {
                        TempData["msg"] = "Successfully Added";
                        return RedirectToAction(nameof(GetInstructions));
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

        [HttpGet]
        public async Task<IActionResult> EditInstruction(int id)
        {

            await PopulatePatientNames();
            await PopulateNurseNames();
            SendInstructions sendInstructions = new SendInstructions()
            {
                NurseInstructions = await _doctorRepository.GetInstructionByID(id),
                Patient = await _doctorRepository.GetPatientByID(id),
                User = await _doctorRepository.GetNurseByID(id),
            };
            return View(sendInstructions);


        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditInstruction(NurseInstructions nurseInstructions, int id)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    await PopulatePatientNames();
                    await PopulateNurseNames();

                    bool updateRecord = await _doctorRepository.UpdateInstructions(nurseInstructions);

                    if (updateRecord)
                    {
                        TempData["msg"] = "Successfully Updated";
                        return RedirectToAction(nameof(GetInstructions));
                    }
                    else
                    {
                        await PopulatePatientNames();
                        await PopulateNurseNames();
                        SendInstructions sendInstruction = new SendInstructions()
                        {
                            NurseInstructions = await _doctorRepository.GetInstructionByID(nurseInstructions.NurseInstructionID),
                            Patient = new Patient(),
                            User = new User()
                        };
                        TempData["msg"] = "Could not update";
                        return View(sendInstruction);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong!!";
            }
            return View(nurseInstructions);
        }
        public async Task<IActionResult> GetInstructions()
        {
            SendInstructions sendInstructions = new SendInstructions()
            {
                instructions = await _doctorRepository.GetAll(),
                Patient = new Patient(),
                User = new User(),
                NurseInstructions = new NurseInstructions(),
            };

            return View(sendInstructions);
        }

        public async Task<IActionResult> DeleteInstruction(int id)
        {
            var deleteResult = await _doctorRepository.DeleteInstruction(id);
            return RedirectToAction(nameof(GetInstructions));
        }

        public async Task<IActionResult> AddPrescription()
        {
            await PopulatePatientNames();
            await PopulateScriptManagerNames();
            await PopulateDoctorNames();
            await PopulateMedicationNames();

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> AddPrescription(Prescription prescription)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await PopulatePatientNames();
                    await PopulateScriptManagerNames();
                    await PopulateDoctorNames();
                    await PopulateMedicationNames();
                    bool addPrescription = await _doctorRepository.AddPrescription(prescription);

                    if (addPrescription)
                    {
                        TempData["msg"] = "Successfully Added";
                        return RedirectToAction(nameof(GetPrescription));
                    }


                }
                else
                {

                    await PopulatePatientNames();
                    await PopulateScriptManagerNames();
                    await PopulateDoctorNames();
                    await PopulateMedicationNames();
                    TempData["msg"] = "Unsuccessfully Added";
                    return View(prescription);
                }

            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(prescription);
            }
            return View(prescription);
        }

        [HttpGet]
        public async Task<IActionResult> EditPrescription(int id)
        {
            //await _doctorRepository.GetPrescriptionByID(prescription.PrescriptionID);
            await PopulatePatientNames();
            await PopulateScriptManagerNames();
            await PopulateMedicationNames();
            SendPrescription sendPrescription = new SendPrescription()
            {
                Prescription = await _doctorRepository.GetPrescriptionByID(id),
                Patient = await _doctorRepository.GetPatientByID(id),
                User = await _doctorRepository.GetScriptManagerByID(id),
                Medication = await _doctorRepository.GetMedicationByID(id),
            };
            return View(sendPrescription);


        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPrescription(Prescription prescription, int id)
        {
            try

            {

                if (ModelState.IsValid)
                {
                    await PopulatePatientNames();
                    await PopulateScriptManagerNames();
                    await PopulateMedicationNames();

                    bool updateRecord = await _doctorRepository.UpdatePrescription(prescription);

                    if (updateRecord)
                    {
                        TempData["msg"] = "Successfully Updated";
                        return RedirectToAction(nameof(GetPrescription));
                    }
                    else
                    {
                        await PopulatePatientNames();
                        await PopulateScriptManagerNames();
                        await PopulateMedicationNames();
                        SendPrescription sendPrescription = new SendPrescription()
                        {
                            Prescription = await _doctorRepository.GetPrescriptionByID(prescription.PrescriptionID),
                            Patient = new Patient(),
                            User = new User(),
                            Medication = new Medication(),
                        };
                        TempData["msg"] = "Could not update";
                        return View(sendPrescription);
                    }
                }
            }

            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong!!";
            }



            return View(prescription);
        }

        public async Task<IActionResult> GetPrescription()
        {
            SendPrescription sendPrescription = new SendPrescription()
            {
                prescriptions = await _doctorRepository.GetPrescription(),
                Patient = new Patient(),
                User = new User(),
                Prescription = new Prescription(),
                Medication = new Medication(),
            };

            return View(sendPrescription);
        }

        public async Task<IActionResult> DeletePrescription(int id)
        {
            var deleteResult = await _doctorRepository.DeletePrescription(id);
            return RedirectToAction(nameof(GetPrescription));
        }
        public async Task<IActionResult> AddVisit()
        {
            await PopulatePatientNames();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddVisit(Visit visit)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await PopulatePatientNames();
                    bool addPrescription = await _doctorRepository.AddVisit(visit);

                    if (addPrescription)
                    {
                        TempData["msg"] = "Successfully Added";
                        return RedirectToAction(nameof(GetVisit));
                    }


                }
                else
                {

                    await PopulatePatientNames();
                    TempData["msg"] = "Unsuccessfully Added";
                    return View(visit);
                }

            }
            catch (Exception ex)
            {
                TempData["msg"] = $"An error occurred: {ex.Message}";
                return View(visit);
            }
            return View(visit);
            
        }


        [HttpGet]
        public async Task<IActionResult> EditVisit(int id)
        {
            await PopulatePatientNames();
            PatientVisit patientVisit = new PatientVisit()
            {

                Visit = await _doctorRepository.GetVisitByID(id),
                Patient = await _doctorRepository.GetPatientByID(id),


            };

            return View(patientVisit);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditVisit(Visit visit, int id)
        {
            try

            {

                if (ModelState.IsValid)
                {
                    await PopulatePatientNames();

                    bool updateRecord = await _doctorRepository.UpdateVisit(visit);

                    if (updateRecord)
                    {
                        TempData["msg"] = "Successfully Updated";
                        return RedirectToAction(nameof(GetVisit));
                    }
                    else
                    {
                        await PopulatePatientNames();
                        PatientVisit patientVisit = new PatientVisit()
                        {
                            Visit = await _doctorRepository.GetVisitByID(id),
                            Patient = new Patient()


                        };
                        TempData["msg"] = "Could not update";
                        return View(patientVisit);
                    }
                }
            }

            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong!!";
            }



            return View(visit);
        }

        public async Task<IActionResult> GetVisit()
        {
            PatientVisit patientVisit = new PatientVisit()
            {
                 visits = await _doctorRepository.GetVisit(),
                Patient = new Patient(),
                Visit = new Visit() 
            };
            
            return View(patientVisit);
        }

        public async Task<IActionResult> DeleteVisit(int id)
        {
            var deleteResult = await _doctorRepository.DeleteVisit(id);
            return RedirectToAction(nameof(GetVisit));
        }

        public async Task<IActionResult> GetAllPatientFiles()
        {
            var folder = await _doctorRepository.GetAllPatientFolder();
            return View(folder);
        }
       
        public async Task PopulatePatientNames()
        {
            var patients = await _doctorRepository.GetAllPatientNames();
            IEnumerable<SelectListItem> patientList = patients.Select(i => new SelectListItem
            {
                Text = $"{i.FirstName} {i.LastName}",
                Value = i.PatientID.ToString()
            });

            ViewBag.PatientList = patientList;


        }

        public async Task PopulateDoctorNames()
        {
            var doctors = await _doctorRepository.GetAllDoctorNames();
            IEnumerable<SelectListItem> DoctorList = doctors.Select(i => new SelectListItem
            {
                Text = $"{i.FirstName} {i.LastName}",
                Value = i.UserID.ToString()
            });

            ViewBag.DoctorList = DoctorList;


        }

        public async Task PopulateMedicationNames()
        {
            var medication = await _doctorRepository.GetAllMedicationNames();
            IEnumerable<SelectListItem> MedicationList = medication.Select(i => new SelectListItem
            {
                Text = i.MedicationName,
                Value = i.MedicationID.ToString()
            });

            ViewBag.MedicationList = MedicationList;


        }

        public async Task PopulateNurseNames()
        {
            var nurses = await _doctorRepository.GetAllNurseNames();
            IEnumerable<SelectListItem> NurseList = nurses.Select(i => new SelectListItem
            {
                Text = $"{i.FirstName} {i.LastName}",
                Value = i.UserID.ToString()
            });

            ViewBag.NurseList = NurseList;


        }

        public async Task PopulateScriptManagerNames()
        {
            var scriptmanager = await _doctorRepository.GetAllScriptManagerNames();
            IEnumerable<SelectListItem> ScriptManagerList = scriptmanager.Select(i => new SelectListItem
            {
                Text = $"{i.FirstName} {i.LastName}",
                Value = i.UserID.ToString()
            });

            ViewBag.ScriptManagerList = ScriptManagerList;


        }






    }
}
