using KZMS.Adminstrator.Model;
using KZMS.SisterNurse.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace KZMS.SisterNurse.Repository
{
    public interface ISisterNurseRepository
    {

        Task<bool> AddVitals(RecordVitals vitals);
        Task<bool> addInstructions(AddInstructions instructions);
        Task<bool> addPatientTreatment(Treatment treatment);


        Task<bool> UpdateInstructions(AddInstructions instructions);
        Task<bool> DeleteAsync(int id);
        Task<AddInstructions> GetInstructions(int ID);
        Task<IEnumerable<AddInstructions>> GetAllAsync();
        Task<IEnumerable<Treatment>> GetAllTreatments();

        Task<RecordVitals> ValidateUser(string username, string password);
        Task<IEnumerable<Patient>> GetAllPatientNames();
        Task<IEnumerable<User>> GetAllNurseNames();
        Task<IEnumerable<Medications>> GetAllMedicationNames();
        Task<IEnumerable<Medications>> GetAllMedicationCode();

    }
}
