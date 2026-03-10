using KZMS.Adminstrator.Model;
using KZMS.Doctor.Model;
using KZMS.Doctor.Model.Dashboard;
using KZMS.WardAdmin.Models;
using File = KZMS.WardAdmin.Models.File;


namespace KZMS.Doctor.Repository
{
    public interface IDoctorRepository
    {
        Task<bool> AddInstruction(NurseInstructions instructions);
        Task<bool> UpdateInstructions(NurseInstructions instructions);
        Task<IEnumerable<Instructions>> GetAll();
        Task<NurseInstructions> GetInstructionByID(int id);
        Task<bool> DeleteInstruction(int id);
        Task<bool> AddPrescription(Prescription prescription);
        Task<bool> UpdatePrescription(Prescription prescription);
        Task<IEnumerable<AllPrescriptions>> GetPrescription();
        Task<Prescription> GetPrescriptionByID(int id);
        Task<bool> DeletePrescription(int id);
        Task<bool> AddVisit(Visit visit);
        Task<bool> UpdateVisit(Visit visit);
        Task<Visit> GetVisitByID(int id);
        Task<IEnumerable<AllPatientVisit>> GetVisit();
        Task<bool> DeleteVisit(int id);
        Task<IEnumerable<Patient>> GetAllPatientNames();
        Task<IEnumerable<User>> GetAllDoctorNames();
        Task<IEnumerable<User>> GetAllScriptManagerNames();
        //Task<IEnumerable<File>> GetAllPatientFiles();
        Task<IEnumerable<PatientFolder>> GetAllPatientFolder();
        Task<PatientFolder> GetByIdAsync(int PatientFolderID);
        Task<IEnumerable<User>> GetAllNurseNames();
        Task<IEnumerable<Medication>> GetAllMedicationNames();
        Task<Patient> GetPatientByID(int id);
        Task<User> GetScriptManagerByID(int id);
        Task<User> GetNurseByID(int id);
        Task<Medication> GetMedicationByID(int id);
        Task<List<TotalPrescriptionByDate>> GetTotalPrescriptionByDate();
        Task<List<TotalPrescriptionPerScriptManager>> GetTotalPrescriptionPerScriptManager();
        Task<List<TotalPrescriptionPerPatient>> GetTotalPrescriptionPerPatient();
        Task<int?> GetPrescriptionNumber();
        Task<int?> GetInstructionNumber();
        Task<int?> GetForwardedPrescriptions();
        Task<int?> GetVisitNumber();
        Task<List<TotalnstructionByDate>> GetTotalInstructionByDate();


    }
}