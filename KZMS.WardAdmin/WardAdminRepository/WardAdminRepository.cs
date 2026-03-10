using KZMS.Adminstrator.Model;
using KZMS.DataAccess.SqlDatabaseAccess;
using KZMS.WardAdmin.Models;
using KZMS.WardAdmin.Models.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.WardAdmin.WardAdminRepository
{
    public class WardAdminRepository : IWardAdminRepository
    {
        private readonly ISqlDataAccess _db;

        public WardAdminRepository(ISqlDataAccess db)
        {
            _db = db;
        }
        public async Task<bool> AddPatientFolder(Models.PatientFolder folder)
        {
            try
            {

                await _db.SaveData("sp_Create_PatientFolder", new
                {
                    folder.PatientName,
                    folder.Surname,
                    folder.AdmissionTime,
                    folder.MedicationID,
                    folder.AllergyID,
                    folder.ConditionID,
                    folder.AdmissionStatus,
                    folder.DoctorID


                });
                return true;
            }

            catch (Exception ex)
            {
                return false;
            }
        }
        // create a stored procedure from here

        public async Task<bool> DeletePatientFolder(int PatientFolderID)
        {
            try
            {
                await _db.SaveData("sp_Delete_PatientFolder", new { PatientFolderID = PatientFolderID });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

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

        public async Task<bool> UpdateAsync(Models.PatientFolder folder)
        {
            try
            {

                await _db.SaveData("sp_update_PatientFolder", new
                {
                    folder.PatientFolderID,
                    folder.PatientName,
                    folder.Surname,
                    folder.AdmissionTime,
                    folder.MedicationID,
                    folder.AllergyID,
                    folder.ConditionID,
                    folder.DoctorID,
                    folder.AdmissionStatus,

                });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public async Task<IEnumerable<Medication>> GetAllMedicationAsync(string spName)
        {

            return await _db.GetData<Medication, dynamic>(spName, new { });
        }



        public async Task<IEnumerable<Allergies>> GetAllAllergyAsync(string spName)
        {
            return await _db.GetData<Allergies, dynamic>(spName, new { });
        }


        public async Task<IEnumerable<MedicalConditions>> GetAllConditionsAsync(string spName)
        {
            return await _db.GetData<MedicalConditions, dynamic>(spName, new { });
        }
        public Task<IEnumerable<Medication>> GetAllMedicationNames()
        {
            var query = "sp_AllMedicationNames";
            return _db.GetData<Medication, dynamic>(query, new { });
        }

        public Task<IEnumerable<Allergies>> GetAllAllergyNames()
        {
            var query = "sp_AllAllegyNames";
            return _db.GetData<Allergies, dynamic>(query, new { });
        }

        public Task<IEnumerable<MedicalConditions>> GetAllConditionsNames()
        {
            var query = "sp_AllConditionNames";
            return _db.GetData<MedicalConditions, dynamic>(query, new { });
        }
        //AssignDoctor

        public async Task<bool> AssignDoctor(Assignment assignment)
        {
            try
            {

                await _db.SaveData("sp_AssignPatient", new
                {

                    
                    assignment.DoctorID,

                });
                return true;
            }

            catch (Exception ex)
            {
                return false;
            }
        }



        public Task<IEnumerable<Assignment>> GetAllAssignments()
        {
            string query = "sp_get_AssignPatient";
            return _db.GetData<Assignment, dynamic>(query, new { });
        }
      
        public Task<IEnumerable<User>> GetAllDoctorNames()
        {
            var query = "sp_AllDoctorNames";
            return _db.GetData<User, dynamic>(query, new { });
        }

        public Task<bool> UpdateAsync(Assignment assign)
        {
            throw new NotImplementedException();
        }
        //Available Docs

        public Task<IEnumerable<User>> GetAllAvailableDoctors()
        {
            var query = "sp_AllDoctorNames";
            return _db.GetData<User, dynamic>(query, new { });
        }
        //bED Available

        public async Task<bool> AddBed(Bed bed)
        {
            try
            {

                await _db.SaveData("sp_create_Bed", new
                {

                    bed.Status,
                    bed.WardID

                });
                return true;
            }

            catch (Exception ex)
            {
                return false;
            }
        }
        // create a stored procedure from here

        public async Task<bool> EditBed(Bed bed)
        {
            try
            {

                await _db.SaveData("sp_update_Bed", new
                {
                    bed.BedID,
                    bed.WardID,
                    bed.Status,


                });

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<Bed> GetBedByID(int id)
        {
            IEnumerable<Bed> result = await _db.GetData<Bed, dynamic>("sp_getbedbyid", new {BedID = id });
            return result.FirstOrDefault();
        }

        public Task<IEnumerable<Bed>> GetAllAsync()
        {
            string query = "sp_get_Bed";
            return _db.GetData<Bed, dynamic>(query, new { });
        }
        public async Task<bool> DeleteBed(int BedID)
        {
            try
            {
                await _db.SaveData("sp_delete_Bed", new { BedID = BedID });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> UpdateAsync(Bed bed)
        {
            try
            {

                await _db.SaveData("sp_update_Bed", bed);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public Task<IEnumerable<Wards>> GetAllWardNames()
        {
            var query = "sp_AllWardNames";
            return _db.GetData<Wards, dynamic>(query, new { });
        }

        public Task<IEnumerable<Bed>> GetAllBed()
        {
            throw new NotImplementedException();
        }

        //dp
        public async Task<IEnumerable<PatientFolder>> GetPatients()
        {
            string query = "sp_Get_PatientFolder";
            return await _db.GetData<PatientFolder, dynamic>(query, new { });
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>

        public async Task<List<TotalPatientsAdmittedByDateTime>> GetTotalPatientsAdmittedByDate()
        {
            try
            {
                IEnumerable<TotalPatientsAdmittedByDateTime> totalPrescriptionByDate = await _db.GetData<TotalPatientsAdmittedByDateTime, dynamic>("sp_DoctorDashboardInstructionsByDate", new { });
                return totalPrescriptionByDate.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<int?> GetTotalAvailableDoctors()
        {
            string query = "sp_DoctorsAvailableTotal";
            var results = await _db.GetData<int, dynamic>(query, new { });
            return results.FirstOrDefault();
        }
        //////public async Task<int?> GetTotalBeds(Bed bed)
        //////{
        //////    string query = "sp_TotalBeds";
        //////    var results = await _db.GetData<int, dynamic>(query, new { });
        //////    return results.FirstOrDefault();
        //////}
    }
}
