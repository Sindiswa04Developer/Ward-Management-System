using KZMS.Adminstrator.Model;
using KZMS.Adminstrator.Model.Dashboard;
using KZMS.Auth.Model;

namespace KZMS.Adminstrator.Repository
{
    public interface IUserRepository
    {
        Task<bool> AddUser(User user);
        Task<bool> UpdateUser(User user);
        Task<bool> DeleteUser(int id);
        Task<User> GetByIdAsync(int id);
        Task<IEnumerable<User>> GetAllAsync();
        Task<bool> AddConsumables(Consumables consumables);
        Task<bool> UpdateConsumables(Consumables consumables);
        Task<IEnumerable<Consumables>> GetAllConsumables();
        Task<Consumables> GetConsumableByID(int id);

        Task<bool> AddMedication(Medication medication);
        Task<IEnumerable<Medication>> GetAllMedication();
        Task<Medication> GetMedicationByID(int id);
        Task<bool> UpdateMedication(Medication medication);
        Task<bool> AddAllergy(Allergies allergies);
        Task<bool> UpdateAllergy(Allergies allergies);
        Task<IEnumerable<Allergies>> GetAllAllergies();
        Task<Allergies> GetAllergiesByID(int id);

         Task<List<TotalOccupation>> GetTotalOccupations();
        Task<bool> AddWard(Wards wards);
        Task<bool> UpdateWard(Wards wards);
        Task<IEnumerable<Wards>> GetAllWards();
        Task<Wards> GetWardByID(int id);
        Task<IEnumerable<WardsCapacityViewModel>> GetCapacityDataAsync();
        Task<IEnumerable<MedicalConditions>> GetAllMedicalConditions();
        Task<IEnumerable<WardCapacity>> GetWardCapacityByType();
        Task<bool> CreateConsumable(Consumables consumables);
        Task<bool> AddMedicalCondition(MedicalConditions medicalConditions);
        Task<MedicalConditions> GetMedicalConditionByID(int id);
        Task<bool> UpdateMedicalCondition(MedicalConditions medicalConditions);
        Task<IEnumerable<ConsumablesViewModel>> ConsumablesLevels();
        Task<IEnumerable<MedicationViewModel>> MedicationLevels();
        Task<IEnumerable<TypeCountViewModel>> GetTypeCounts();
        Task<IEnumerable<Allergies>> GetAllergyCountsAsync();
        Task<IEnumerable<MedicalConditions>> GetMedicalConditionsCountsAsync();
        Task<IEnumerable<EmployeeOccupation>> GetActiveEmployeesByOccupationAsync();
        Task<bool> AddBusinessInfo(BusinessInfo businessInfo);
        Task<IEnumerable<BusinessInfo>> GetAllBusinessInfo();
        Task<BusinessInfo> GetBusinessInfoByID(int id);
        Task<bool> UpdateBusinessInfo(BusinessInfo businessInfo);
        //Task<bool> AddSettings(Settings settings);
        //Task<Settings> GetSettingsByID(int id);

    }
}