using KZMS.Adminstrator.Model;
using KZMS.WardAdmin.Models;
using KZMS.WardAdmin.Models.Dashboard;

namespace KZMS.WardAdmin.WardAdminRepository
{
    public interface IWardAdminRepository
    {
        Task<bool> AddPatientFolder(PatientFolder folder);
        Task<bool> DeletePatientFolder(int PatientFolderID);
        Task<IEnumerable<PatientFolder>> GetAllPatientFolder();
        Task<PatientFolder> GetByIdAsync(int PatientFolderID);
        Task<bool> UpdateAsync(PatientFolder folder);
        Task<IEnumerable<Medication>> GetAllMedicationNames();
        Task<IEnumerable<Allergies>> GetAllAllergyNames();
        Task<IEnumerable<MedicalConditions>> GetAllConditionsNames();
        ///

        Task<bool> AssignDoctor(Assignment assignment);
     
        Task<IEnumerable<User>> GetAllDoctorNames();
       
        //Task<bool> UpdateAsync(Assignment assign);
        Task<IEnumerable<Assignment>> GetAllAssignments();
        Task<bool> UpdateAsync(Assignment assign);

        //
        Task<IEnumerable<User>> GetAllAvailableDoctors();
        //
        Task<bool> AddBed(Bed bed);
        Task<bool> EditBed(Bed bed);
        Task<Bed> GetBedByID(int id);
        Task<IEnumerable<Bed>> GetAllAsync();
        Task<bool> DeleteBed(int BedID);
        Task<bool> UpdateAsync(Bed bed);
        Task<IEnumerable<Wards>> GetAllWardNames();
        Task<IEnumerable<Bed>> GetAllBed();


        
        Task<IEnumerable<PatientFolder>> GetPatients();


        //
        Task<List<TotalPatientsAdmittedByDateTime>> GetTotalPatientsAdmittedByDate();
        Task<int?> GetTotalAvailableDoctors();
        //Task<int?> GetTotalBeds(Bed bed);
    }
}