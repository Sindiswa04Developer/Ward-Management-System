using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KZMS.Adminstrator.Model;
using KZMS.DataAccess.SqlDatabaseAccess;
using KZMS.Nurse.Models;
using KZMS.Nurse.Models.Dashboard;
using KZMS.Nurse.Repository;




namespace KZMS.Nurse.Repository
{
    public class NurseRepository : INurseRepository
    {
        private readonly ISqlDataAccess _nurse;

        public NurseRepository(ISqlDataAccess nurse)
        {
            _nurse = nurse;
        }
      


        public async Task<bool> AddVitals(RecordVitals vitals)
        {
			try
			{
				await _nurse.SaveData("sp_addVitals", new { vitals.weight, vitals.temperature, vitals.bloodPressure, vitals.sugarLevels, vitals.heartRate, vitals.painDegree, vitals.patientID, vitals.nurseID });
				return true;
			}
			catch (Exception ex)
			{
				return false;
			}

		}
		//stored procedure to add instructions
		public async Task<bool> addInstructions(AddInstructions instructions)
        {
            try
            {
                await _nurse.SaveData("sp_nurseInstructions", new { instructions.patientID, instructions.nurseID, instructions.date, instructions.description, });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> addPatientTreatment(Treatment treatment)
        {
            try
            {
                await _nurse.SaveData("sp_insertTreatment", new { treatment.Date, treatment.patientID,treatment.medicationID });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<AddInstructions>> GetAllAsync()
        {
            string query = "sp_selectAllInstructions";
            return await _nurse.GetData<AddInstructions, dynamic>(query, new { });
        }

        public async Task<IEnumerable<User>> GetAllNurseNames()
        {
            var query = "sp_AllNurseNames";
            return await _nurse.GetData<User, dynamic>(query, new { });
        }


        //stored procedure to add instructions

        public async Task<IEnumerable<Patient>> GetAllPatientNames()
        {

            var query = "sp_PatientNames";
            return await _nurse.GetData<Patient, dynamic>(query, new { });
        }
        //stored procedure to add instructions

        public async Task<IEnumerable<Treatment>> GetAllTreatments()
        {

            string query = "sp_selectAllTreatments";
            return await _nurse.GetData<Treatment, dynamic>(query, new { });
        }

        //public async Task<AddInstructions> GetInstructions()
        //{
        //    IEnumerable<AddInstructions> result = await _nurse.GetData<AddInstructions, dynamic>("sp_selectAllInstructions", new {  });
        //    return result.FirstOrDefault();
        //}

        public async Task<AddInstructions> GetInstructions(int id)
        {
            IEnumerable<AddInstructions> result = await _nurse.GetData<AddInstructions, dynamic>("sp_get_nurseinstructionbyid", new { NurseInstructionID = id });
            return result.FirstOrDefault();
        }

        public Task<bool> UpdateInstructions(AddInstructions instructions)
        {
            throw new NotImplementedException();
        }

        public Task<RecordVitals> ValidateUser(string username, string password)
        {
            throw new NotImplementedException();
        }

		public async Task<IEnumerable<Medications>> GetAllMedicationNames()
		{
			var query = "sp_getMedication";
			return await _nurse.GetData<Medications, dynamic>(query, new { });
		}
		public async Task<IEnumerable<Medications>> GetAllMedicationCode()
		{
			var query = "sp_getMedication";
			return await _nurse.GetData<Medications, dynamic>(query, new { });
		}

        //REPORT


        public async Task<int?> GetInstructionNumber()
        {
            string query = "sp_DoctorDashboardTotalInstructions";
            var results = await _nurse.GetData<int, dynamic>(query, new { });
            return results.FirstOrDefault();
        }

        public async Task<List<TotalntructionByDate>> GetTotalInstructionByDate()
        {
            try
            {
                IEnumerable<TotalntructionByDate> totalPrescriptionByDate = await _nurse.GetData<TotalntructionByDate, dynamic>("sp_DoctorDashboardInstructionsByDate", new { });
                return totalPrescriptionByDate.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<int?> GetTreatmentNumber()
        {
            //stored procedure update 
            string query = "sp_nurseDashboardTotalTreatment";
            var results = await _nurse.GetData<int, dynamic>(query, new { });
            return results.FirstOrDefault();

        }

        public async Task<List<TotalTreatmentByDate>> GetTotalTreatmentByDate()
        {
            //update store procedure sisi
            try
            {
                IEnumerable<TotalTreatmentByDate> totalPrescriptionByDate = await _nurse.GetData<TotalTreatmentByDate, dynamic>("sp_nurseDashboardTreatmentByDate", new { });
                return totalPrescriptionByDate.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<TotalVitalsPerNurse>> GetTotalVitalsPerNurse()
        {
            //updatestored procedure 

            try
            {
                IEnumerable<TotalVitalsPerNurse> totalPrescriptionPerScriptManager = await _nurse.GetData<TotalVitalsPerNurse, dynamic>("sp_nurseDashboardVitalsByNurse", new { });
                return totalPrescriptionPerScriptManager.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<int?> GetVitals()
        {
            //updatestored procedure 

            string query = "sp_nurseDashboardVitals";
            var results = await _nurse.GetData<int, dynamic>(query, new { });
            return results.FirstOrDefault();
        }

   
    }
}
