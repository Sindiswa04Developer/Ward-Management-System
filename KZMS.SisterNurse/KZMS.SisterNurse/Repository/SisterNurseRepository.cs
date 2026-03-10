using KZMS.Adminstrator.Model;
using KZMS.DataAccess.SqlDatabaseAccess;
using KZMS.SisterNurse.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.SisterNurse.Repository
{
    public class SisterNurseRepository : ISisterNurseRepository
    {
        private readonly ISqlDataAccess _sisterNurse;

        public SisterNurseRepository(ISqlDataAccess sisterNurse)
        {
            _sisterNurse = sisterNurse;
        }
        public async Task<bool> addInstructions(AddInstructions instructions)
        {

            try
            {
                await _sisterNurse.SaveData("sp_nurseInstructions", new { instructions.patientID, instructions.nurseID, instructions.date, instructions.description, });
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
                await _sisterNurse.SaveData("sp_insertTreatment", new { treatment.Date, treatment.patientID, treatment.medicationID });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> AddVitals(RecordVitals vitals)
        {
            try
            {
                await _sisterNurse.SaveData("sp_addVitals", new { vitals.weight, vitals.temperature, vitals.bloodPressure, vitals.sugarLevels, vitals.heartRate, vitals.painDegree, vitals.patientID, vitals.nurseID });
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
            return await _sisterNurse.GetData<AddInstructions, dynamic>(query, new { });
        }

        public async Task<IEnumerable<Medications>> GetAllMedicationCode()
        {
            var query = "sp_getPrescribedMed";
            return await _sisterNurse.GetData<Medications, dynamic>(query, new { });
        }
    

        public async Task<IEnumerable<Medications>> GetAllMedicationNames()
        {
        var query = "sp_getPrescribedMed";
        return await _sisterNurse.GetData<Medications, dynamic>(query, new { });
        }


        public async Task<IEnumerable<User>> GetAllNurseNames()
        {
            var query = "sp_AllSisterNurseNames";
            return await _sisterNurse.GetData<User, dynamic>(query, new { });
        }

        public async Task<IEnumerable<Patient>> GetAllPatientNames()
        {
            var query = "sp_AllPatientNames";
            return await _sisterNurse.GetData<Patient, dynamic>(query, new { });
        }

        public async Task<IEnumerable<Treatment>> GetAllTreatments()
        {
            string query = "sp_selelctAllTreatments";
            return await _sisterNurse.GetData<Treatment, dynamic>(query, new { });
        }

        public Task<AddInstructions> GetInstructions(int ID)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateInstructions(AddInstructions instructions)
        {
            throw new NotImplementedException();
        }

        public Task<RecordVitals> ValidateUser(string username, string password)
        {
            throw new NotImplementedException();
        }
    }
}
