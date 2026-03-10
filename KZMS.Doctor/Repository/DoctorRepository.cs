using KZMS.Adminstrator.Model;
using KZMS.DataAccess.SqlDatabaseAccess;
using KZMS.Doctor.Model;
using KZMS.WardAdmin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

using KZMS.ScriptManagement.Model;
using File = KZMS.WardAdmin.Models.File;
using KZMS.Doctor.Model.Dashboard;

namespace KZMS.Doctor.Repository
{
    public class DoctorRepository:IDoctorRepository
    {
        private readonly ISqlDataAccess _db;

        public DoctorRepository(ISqlDataAccess db)
        {
            _db = db;
        }

   

        public async Task<bool> AddInstruction(NurseInstructions instructions)
        {
            try
            {
                await _db.SaveData("sp_nurseInstructions", new { instructions.PatientID, instructions.NurseID, instructions.Date, instructions.Description });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> UpdateInstructions(NurseInstructions instructions)
        {
            try
            {

                await _db.SaveData("sp_update_nurseinstructions", new
                {
                    instructions.NurseInstructionID,
                    instructions.PatientID,
                    instructions.NurseID,
                    instructions.Date,
                    instructions.Description,



                });

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IEnumerable<Instructions>> GetAll()
        {
            string query = "sp_get_nurseInstructions";
            return await _db.GetData<Instructions, dynamic>(query, new { });
        }

        public async Task<NurseInstructions> GetInstructionByID(int id)
        {
            IEnumerable<NurseInstructions> result = await _db.GetData<NurseInstructions, dynamic>("sp_get_nurseinstructionbyid", new { NurseInstructionID = id });
            return result.FirstOrDefault();
        }

        public async Task<bool> DeleteInstruction(int id)
        {
            try
            {
                await _db.SaveData("sp_delete_nurseinstructions", new { NurseInstructionID = id });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> AddPrescription(Prescription prescription)
        {
            try
            {
                await _db.SaveData("sp_prescription", new { prescription.PatientID, prescription.ScriptManagerID,prescription.MedicationID ,prescription.Description, prescription.DoctorID, prescription.Date });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> UpdatePrescription(Prescription prescription)
        {
            try
            {

                await _db.SaveData("sp_update_prescription", new
                {
                    prescription.PrescriptionID,
                    prescription.PatientID,
                    prescription.ScriptManagerID,
                    prescription.MedicationID,
                    prescription.Description,
                    prescription.Date


                });

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<IEnumerable<AllPrescriptions>> GetPrescription()
        {
            string query = "sp_get_prescription";
            return await _db.GetData<AllPrescriptions, dynamic>(query, new { });
        }

        public async Task<Prescription> GetPrescriptionByID(int id)
        {
            IEnumerable<Prescription> result = await _db.GetData<Prescription, dynamic>("sp_get_prescriptionbyid", new { PrescriptionID = id });
            return result.FirstOrDefault();
        }

        public async Task<bool> DeletePrescription(int id)
        {
            try
            {
                await _db.SaveData("sp_delete_prescription", new { PrescriptionID = id });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> AddVisit(Visit visit)
        {
            try
            {
                await _db.SaveData("sp_create_visit", new { visit.PatientID, visit.Date });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> UpdateVisit(Visit visit)
        {
            try
            {

                await _db.SaveData("sp_update_visit", new
                {
                   visit.VisitID,
                   visit.PatientID,
                   visit.Date


                });

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IEnumerable<AllPatientVisit>> GetVisit()
        {
            string query = "sp_get_visit";
            return await _db.GetData<AllPatientVisit, dynamic>(query, new { });
        }

        public async Task<Visit> GetVisitByID(int id)
        {
            IEnumerable<Visit> result = await _db.GetData<Visit, dynamic>("sp_get_visitbyid", new { VisitID = id });
            return result.FirstOrDefault();
        }

        public async Task<bool> DeleteVisit(int id)
        {
            try
            {
                await _db.SaveData("sp_delete_visit", new { VisitID = id });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IEnumerable<Patient>> GetAllPatientNames()
        {
            var query = "sp_PatientNames";
            return await _db.GetData<Patient, dynamic>(query, new { });
        }

        public async Task<IEnumerable<User>> GetAllDoctorNames()
        {
            var query = "sp_AllDoctorNames";
            return await _db.GetData<User, dynamic>(query, new { });
        }

        public async Task<IEnumerable<User>> GetAllScriptManagerNames()
        {
            var query = "sp_AllScriptManagerNames";
            return await _db.GetData<User, dynamic>(query, new { });
        }

        public async Task<IEnumerable<User>> GetAllNurseNames()
        {
            var query = "sp_AllNurseNames";
            return await _db.GetData<User, dynamic>(query, new { });
        }

        public async Task<IEnumerable<Medication>> GetAllMedicationNames()
        {
            var query = "sp_GetAllMedicationNames";
            return await _db.GetData<Medication, dynamic>(query, new { });
        }

        //public async Task<IEnumerable<File>> GetAllPatientFiles()
        //{
        //    var query = "sp_get_AllpatientFile";
        //    return await _db.GetData<File, dynamic>(query, new { });
        //}
        public async Task<IEnumerable<PatientFolder>> GetAllPatientFolder()
        {
            string query = "sp_Get_PatientFolder";
            return await _db.GetData<PatientFolder, dynamic>(query, new { });
        }

        public async Task<PatientFolder> GetByIdAsync(int PatientFolderID)
        {
            IEnumerable<PatientFolder> result = await _db.GetData<PatientFolder, dynamic>("sp_get_PatientFolderById", new { PatientFolderID = PatientFolderID });
            return result.FirstOrDefault();
        }

        public async Task<Patient> GetPatientByID(int id)
        {
            IEnumerable<Patient> result = await _db.GetData<Patient, dynamic>("sp_get_patientbyid", new { PatientID = id });
            return result.FirstOrDefault();
        }

        public async Task<User> GetScriptManagerByID(int id)
        {
            IEnumerable<User> result = await _db.GetData<User, dynamic>("sp_get_scriptManagerbyid", new { ScriptManagerID = id });
            return result.FirstOrDefault();
        }
        public async Task<User> GetNurseByID(int id)
        {
            IEnumerable<User> result = await _db.GetData<User, dynamic>("sp_get_nursebyid", new { NurseID = id });
            return result.FirstOrDefault();
        }

        public async Task<Medication> GetMedicationByID(int id)
        {
            IEnumerable<Medication> result = await _db.GetData<Medication, dynamic>("sp_get_MedicationByID", new { MedicationID = id });
            return result.FirstOrDefault();
        }

        public async Task<List<TotalPrescriptionByDate>> GetTotalPrescriptionByDate()
        {

            try
            {
                IEnumerable<TotalPrescriptionByDate> totalPrescriptionByDate = await _db.GetData<TotalPrescriptionByDate, dynamic>("sp_DoctorDashboardPrescriptionByDate", new { });
                return totalPrescriptionByDate.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<TotalnstructionByDate>> GetTotalInstructionByDate()
        {
            try
            {
                IEnumerable<TotalnstructionByDate> totalPrescriptionByDate = await _db.GetData<TotalnstructionByDate, dynamic>("sp_DoctorDashboardInstructionsByDate", new { });
                return totalPrescriptionByDate.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<TotalPrescriptionPerScriptManager>> GetTotalPrescriptionPerScriptManager()
        {

            try
            {
                IEnumerable<TotalPrescriptionPerScriptManager> totalPrescriptionPerScriptManager = await _db.GetData<TotalPrescriptionPerScriptManager, dynamic>("sp_DoctorDashboardPrescriptionByScriptManager", new { });
                return totalPrescriptionPerScriptManager.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<List<TotalPrescriptionPerPatient>> GetTotalPrescriptionPerPatient()
        {

            try
            {
                IEnumerable<TotalPrescriptionPerPatient> totalPrescriptionPerPatient = await _db.GetData<TotalPrescriptionPerPatient, dynamic>("sp_DoctorDashboardPrescriptionByPatient", new { });
                return totalPrescriptionPerPatient.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<int?> GetPrescriptionNumber()
        {
            string query = "sp_DoctorDashboardTotalPrescriptions";
            var results = await _db.GetData<int, dynamic>(query, new { });
            return results.FirstOrDefault();
        }

        public async Task<int?> GetInstructionNumber()
        {
            string query = "sp_DoctorDashboardTotalInstructions";
            var results = await _db.GetData<int, dynamic>(query, new { });
            return results.FirstOrDefault();
        }

        public async Task<int?> GetForwardedPrescriptions()
        {
            string query = "sp_DoctorDashboardForwardedPrescriptions";
            var results = await _db.GetData<int, dynamic>(query, new { });
            return results.FirstOrDefault();
        }

        public async Task<int?> GetVisitNumber()
        {
            string query = "sp_DoctorDashboardTotalVisits";
            var results = await _db.GetData<int, dynamic>(query, new { });
            return results.FirstOrDefault();
        }
    }
}

    

