using KZMS.Adminstrator.Model;
using KZMS.Nurse.Models;
using KZMS.Nurse.Models.Dashboard;


namespace KZMS.Nurse.Repository
{
    public interface INurseRepository
    {

        Task<bool> AddVitals(RecordVitals vitals);
        Task<bool> addInstructions(AddInstructions instructions);
        Task<bool> addPatientTreatment(Treatment treatment);


        Task<bool> UpdateInstructions(AddInstructions instructions);
        Task<bool> DeleteAsync(int id);
        Task<AddInstructions> GetInstructions( int id);
        Task<IEnumerable<AddInstructions>> GetAllAsync();
        Task<IEnumerable<Treatment>> GetAllTreatments();

        Task<RecordVitals> ValidateUser(string username, string password);
        Task<IEnumerable<Patient>> GetAllPatientNames();
        Task<IEnumerable<User>> GetAllNurseNames();
		Task<IEnumerable<Medications>> GetAllMedicationNames();
		Task<IEnumerable<Medications>> GetAllMedicationCode();
        //REPORTS
        Task<int?> GetInstructionNumber();
        Task<int?> GetTreatmentNumber();
        Task<int?> GetVitals();
        Task<List<TotalntructionByDate>> GetTotalInstructionByDate();
        Task<List<TotalTreatmentByDate>> GetTotalTreatmentByDate();
        Task<List<TotalVitalsPerNurse>> GetTotalVitalsPerNurse();


        //PDF REPORT




    }
}
