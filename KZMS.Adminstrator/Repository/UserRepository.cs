using KZMS.Adminstrator.Model;
using KZMS.Adminstrator.Model.Dashboard;
using KZMS.DataAccess.SqlDatabaseAccess;
using System.Data;

namespace KZMS.Adminstrator.Repository
{
    public class UserRepository : IUserRepository
    {

        private readonly ISqlDataAccess _db;

        public UserRepository(ISqlDataAccess db)
        {
            _db = db;
        }

        public async Task<bool> AddUser(User user)
        {
            try
            {
                await _db.SaveData("sp_create_user", new {user.FirstName, user.LastName, user.Initials, user.Title, user.Gender, user.Occupation, user.Phone, user.Email, user.Password, Picture = user.Picture});
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> UpdateUser(User user)
        {
            try
            {

                await _db.SaveData("sp_update_user", new 
                { 
                  user.UserID,
                  user.FirstName,
                  user.LastName,
                  user.Email,
                  user.Phone,
                  user.Gender,
                  user.Occupation,
                  user.Initials,
                  user.Title,
                  user.Picture
                
                
                });

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> DeleteUser(int id)
        {
            try
            {
                await _db.SaveData("sp_delete_user", new { UserID = id });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<User> GetByIdAsync(int id)
        {
            IEnumerable<User> result = await _db.GetData<User, dynamic>("sp_get_user", new { UserID = id });
            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            string query = "sp_get_employees";
            return await _db.GetData<User, dynamic>(query, new { });
        }
        public async Task<bool> CreateConsumable(Consumables consumables)
        {
            try
            {
                await _db.SaveData("sp_Add_Consumable", new { consumables.Name, consumables.Description, consumables.Type, consumables.CurrentStock,consumables.StockReceived });
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> AddConsumables(Consumables consumables)
        {
            try
            {
                await _db.SaveData("sp_Add_Consumable", new { consumables.Name, consumables.Type,consumables.Description,consumables.StockReceived});
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> UpdateConsumables(Consumables consumables)
        {
            try
            {

                await _db.SaveData("sp_update_consumable", new
                {
                    consumables.ConsumablesID,
                    consumables.CurrentStock


                });

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IEnumerable<Consumables>> GetAllConsumables()
        {
            string query = "sp_get_consumables";
            return await _db.GetData<Consumables, dynamic>(query, new { });
        }

        public async Task<Consumables> GetConsumableByID(int id)
        {
            IEnumerable<Consumables> result = await _db.GetData<Consumables, dynamic>("sp_get_consumablebyid", new { ConsumablesID = id });
            return result.FirstOrDefault();
        }

        public async Task<bool> AddMedication(Medication medication)
        {
            try
            {
                await _db.SaveData("sp_create_medication", new { medication.MedicationName, medication.DrugCode, medication.Type,medication.Description,medication.StockReceived ,medication.CurrentStock});
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IEnumerable<Medication>> GetAllMedication()
        {
            string query = "sp_getMedication";
            return await _db.GetData<Medication, dynamic>(query, new { });
        }

       

        public async Task<List<TotalOccupation>> GetTotalOccupations()
        {

            try
            {
                IEnumerable<TotalOccupation> totalOccupations = await _db.GetData<TotalOccupation, dynamic>("sp_AdminDashboardTotalOccupation", new { });
                return totalOccupations.ToList();
            }catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<Medication> GetMedicationByID(int id)
        {
            IEnumerable<Medication> result = await _db.GetData<Medication, dynamic>("sp_get_MedicationByID", new { MedicationID = id });
            return result.FirstOrDefault();
        }
        public async Task<bool> UpdateMedication(Medication medication)
        {
            try
            {

                await _db.SaveData("sp_update_medication", new
                {

                    medication.MedicationID,
                    medication.CurrentStock
                });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> AddAllergy(Allergies allergies)
        {
            try
            {
                await _db.SaveData("sp_create_allergy", new { allergies.AllergyName, allergies.Type,allergies.Symptoms,allergies.Treatment });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> UpdateAllergy(Allergies allergies)
        {
            try
            {

                await _db.SaveData("sp_update_allergy", new
                {
                   allergies.AllergyID,
                   allergies.AllergyName,
                   allergies.Type,
                   allergies.Symptoms,
                   allergies.Treatment
                });

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IEnumerable<Allergies>> GetAllAllergies()
        {
            string query = "sp_get_allergies";
            return await _db.GetData<Allergies, dynamic>(query, new { });
        }
        public async Task<Allergies> GetAllergiesByID(int id)
        {
            IEnumerable<Allergies> result = await _db.GetData<Allergies, dynamic>("sp_get_allergybyid", new { AllergyID = id });
            return result.FirstOrDefault();
        }


        public async Task<bool> AddWard(Wards wards)
        {
            try
            {
                await _db.SaveData("sp_create_ward", new { wards.WardName,wards.WardType, wards.CurrentCapacity,wards.MaximumCapacity});
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> UpdateWard(Wards wards)
        {
            try
            {

                await _db.SaveData("sp_update_ward", new
                {
                    wards.WardID,
                    wards.CurrentCapacity,
                });

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IEnumerable<Wards>> GetAllWards()
        {
            string query = "sp_get_wards";
            return await _db.GetData<Wards, dynamic>(query, new { });
        }
        public async Task<Wards> GetWardByID(int id)
        {
            IEnumerable<Wards> result = await _db.GetData<Wards, dynamic>("sp_get_wardbyid", new { WardID = id });
            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<WardsCapacityViewModel>> GetCapacityDataAsync()
        {
            try
            {
                var sql = "GetCapacityData"; // Name of the stored procedure
                var result = await _db.GetData<Wards, dynamic>(sql, new { });

                return result.Select(c =>
                {
                    // Log the values before the calculation
                    Console.WriteLine($"WardType: {c.WardType}, CurrentCapacity: {c.CurrentCapacity}, MaximumCapacity: {c.MaximumCapacity}");

                    // Calculate Percentage
                    double percentage = (c.MaximumCapacity > 0)
                                        ? (c.CurrentCapacity * 100.0 / c.MaximumCapacity)
                                        : 50; // Return 0 if MaximumCapacity is 0

                    return new WardsCapacityViewModel
                    {
                        WardType = c.WardType,
                        CurrentCapacity = c.CurrentCapacity,
                        MaximumCapacity = c.MaximumCapacity,
                        Percentage = percentage
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                // Log exception if necessary
                Console.WriteLine($"Exception: {ex.Message}");
                return Enumerable.Empty<WardsCapacityViewModel>(); // Return an empty list on error
            }
        }



        public async Task<IEnumerable<MedicalConditions>> GetAllMedicalConditions()
        {
            string query = "sp_get_AllMedicalConditions";
            return await _db.GetData<MedicalConditions, dynamic>(query, new { });
        }

        public async Task<IEnumerable<WardCapacity>> GetWardCapacityByType()
        {
            var query = @"
        SELECT 
            WardType,
            SUM(CurrentCapacity) AS TotalCurrentCapacity,
            SUM(MaximumCapacity) AS TotalMaximumCapacity
        FROM 
            tblWards
        GROUP BY 
            WardType";

            try
            {
                return await _db.GetData<WardCapacity, dynamic>(query, new { });
            }
            catch (Exception ex)
            {
                return Enumerable.Empty<WardCapacity>();
            }
        }

        public async Task<bool> AddMedicalCondition(MedicalConditions medicalConditions)
        {
            try
            {
                await _db.SaveData("sp_create_MedicalCondition", new { medicalConditions.ConditionName, medicalConditions.Type, medicalConditions.Symptoms, medicalConditions.Treatment });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<MedicalConditions> GetMedicalConditionByID(int id)
        {
            IEnumerable<MedicalConditions> result = await _db.GetData<MedicalConditions, dynamic>("sp_get_MedicalConditionByID", new { ConditionID = id });
            return result.FirstOrDefault();
        }


        public async Task<bool> UpdateMedicalCondition(MedicalConditions medicalConditions)
        {
            try
            {

                await _db.SaveData("sp_update_MedicalCondition", new
                {
                    medicalConditions.ConditionID,
                    medicalConditions.Symptoms,
                    medicalConditions.Treatment
                });

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<IEnumerable<ConsumablesViewModel>> ConsumablesLevels()
        {
            try
            {
                var sql = "sp_ConsumbalesStockLevels"; // Name of the stored procedure
                var result = await _db.GetData<ConsumablesViewModel, dynamic>(sql, new { });

                return result.Select(c =>
                {
                    // Log the values before the calculation
                    Console.WriteLine($"Type: {c.Type}, CurrentStock: {c.CurrentStock}, StockReceived: {c.StockReceived}");

                    // Calculate Percentage
                    double percentage = (c.StockReceived > 0)
                                        ? (c.CurrentStock * 100.0 / c.StockReceived)
                                        : 50; // Return 0 if MaximumCapacity is 0

                    return new ConsumablesViewModel
                    {
                        Type = c.Type,
                        CurrentStock = c.CurrentStock,
                        StockReceived = c.StockReceived,
                        Percentage = percentage
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                // Log exception if necessary
                Console.WriteLine($"Exception: {ex.Message}");
                return Enumerable.Empty<ConsumablesViewModel>(); // Return an empty list on error
            }
        }

        public async Task<IEnumerable<MedicationViewModel>> MedicationLevels()
        {
            try
            {
                var sql = "sp_Medication_StockLevels"; // Name of the stored procedure
                var result = await _db.GetData<MedicationViewModel, dynamic>(sql, new { });

                return result.Select(c =>
                {
                    // Log the values before the calculation
                    Console.WriteLine($"Type: {c.Type}, CurrentStock: {c.CurrentStock}, StockReceived: {c.StockReceived}");

                    // Calculate Percentage
                    double percentage = (c.StockReceived > 0)
                                        ? (c.CurrentStock * 100.0 / c.StockReceived)
                                        : 50; // Return 0 if MaximumCapacity is 0

                    return new MedicationViewModel
                    {
                        Type = c.Type,
                        CurrentStock = c.CurrentStock,
                        StockReceived = c.StockReceived,
                        Percentage = percentage
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                // Log exception if necessary
                Console.WriteLine($"Exception: {ex.Message}");
                return Enumerable.Empty<MedicationViewModel>(); // Return an empty list on error
            }
        }

        public async Task<IEnumerable<TypeCountViewModel>> GetTypeCounts()
        {
            try
            {
                var sql = "sp_GetAllergyCounts"; // Name of the stored procedure
                var result = await _db.GetData<TypeCountViewModel, dynamic>(sql, new { });

                return result.Select(c =>
                {
                    // Log the values before returning
                    Console.WriteLine($"Type: {c.Type}, Count: {c.Count}");

                    return new TypeCountViewModel
                    {
                        Type = c.Type,
                        Count = c.Count
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                // Log exception if necessary
                Console.WriteLine($"Exception: {ex.Message}");
                return Enumerable.Empty<TypeCountViewModel>(); // Return an empty list on error
            }
        }

        public async Task<IEnumerable<Allergies>> GetAllergyCountsAsync()
        {
            try
            {
                var sql = "GetAllergyCounts"; // Name of the stored procedure
                var result = await _db.GetData<Allergies, dynamic>(sql, new { });

                return result.Select(a =>
                {
                    // Log the values for debugging
                    Console.WriteLine($"AllergyType: {a.Type}, Count: {a.Count}");

                    return new Allergies
                    {
                        Type = a.Type,
                        Count = a.Count
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                // Log exception if necessary
                Console.WriteLine($"Exception: {ex.Message}");
                return Enumerable.Empty<Allergies>(); // Return an empty list on error
            }
        }

        public async Task<IEnumerable<MedicalConditions>> GetMedicalConditionsCountsAsync()
        {
            try
            {
                var sql = "GetMedicalConditionsCounts"; // Name of the stored procedure
                var result = await _db.GetData<MedicalConditions, dynamic>(sql, new { });

                return result.Select(a =>
                {
                    // Log the values for debugging
                    Console.WriteLine($"AllergyType: {a.Type}, Count: {a.Count}");

                    return new MedicalConditions
                    {
                        Type = a.Type,
                        Count = a.Count
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                // Log exception if necessary
                Console.WriteLine($"Exception: {ex.Message}");
                return Enumerable.Empty<MedicalConditions>(); // Return an empty list on error
            }
        }

        public async Task<IEnumerable<EmployeeOccupation>> GetActiveEmployeesByOccupationAsync()
        {
            try
            {
                var sql = "GetActiveEmployeesByOccupation"; // Name of the stored procedure
                var result = await _db.GetData<EmployeeOccupation,dynamic>(sql, new {});

                return result.Select(a =>
                {
                    // Log the values for debugging
                    Console.WriteLine($"Occupation: {a.Occupation}, ActiveCount: {a.ActiveCount}, Percentage: {a.Percentage}");

                    return new EmployeeOccupation
                    {
                        Occupation = a.Occupation,
                        ActiveCount = a.ActiveCount,
                        Percentage = a.Percentage
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                // Log exception if necessary
                Console.WriteLine($"Exception: {ex.Message}");
                return Enumerable.Empty<EmployeeOccupation>(); // Return an empty list on error
            }
        }

        public async Task<bool> AddBusinessInfo(BusinessInfo businessInfo)
        {
            try
            {
                await _db.SaveData("sp_Add_BusinessInfo", new { businessInfo.BusinessName, businessInfo.About, businessInfo.Service, businessInfo.Employees });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IEnumerable<BusinessInfo>> GetAllBusinessInfo()
        {
            string query = "sp_get_businessInfo";
            return await _db.GetData<BusinessInfo, dynamic>(query, new { });
        }

        public async Task<BusinessInfo> GetBusinessInfoByID(int id)
        {
            IEnumerable<BusinessInfo> result = await _db.GetData<BusinessInfo, dynamic>("sp_get_BusinessInfoByID", new { BusinessID = id });
            return result.FirstOrDefault();
        }

        public async Task<bool> UpdateBusinessInfo(BusinessInfo businessInfo)
        {
            try
            {

                await _db.SaveData("sp_Update_BusinessInfo", new
                {
                    businessInfo.BusinessID,
                    businessInfo.BusinessName,
                    businessInfo.About,
                    businessInfo.Service,
                    businessInfo.Employees
                });

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //public async Task<bool> AddSettings(Settings settings)
        //{
        //    try
        //    {
        //        await _db.SaveData("sp_add_settings", new { settings.BusinessName, settings.Address, settings.Phone, settings.Slogan, settings.Logo });
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }
        //}


        //public async Task<Settings> GetSettingsByID(int id)
        //{
        //    IEnumerable<Settings> result = await _db.GetData<Settings, dynamic>("sp_getsettingsbyid", new { SettingsID = id });
        //    return result.FirstOrDefault();
        //}

        //public async Task<bool> UpdateSettings(Settings settings)
        //{
        //    try
        //    {

        //        await _db.SaveData("sp_update_settings", new
        //        {
        //            settings.BusinessName,
        //            settings.Address,
        //            settings.Phone,
        //            settings.Slogan,
        //            settings.Logo

        //        });

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }


        //}

        //public async Task<string> GetAddress()
        //{
        //    Settings settings = await _db.GetSettingsByID();
        //    string address = settings.Address;
        //    return address;
        //}
        //public async Task<string> GetBusinessName(int id)
        //{
        //    Settings settings = await _db.GetSettingsByID();
        //    string businessName = settings.BusinessName;
        //    return businessName;
        //}
        //public async Task<string> GetSlogan(int id)
        //{
        //    Settings settings = await _db.GetSettingsByID();
        //    string slogan = settings.Slogan;
        //    return slogan;
        //}
        //public async Task<string> GetPhone(int id)
        //{
        //    Settings settings = await _db.GetData(GetSettingsByID);
        //    string phone = settings.Phone;
        //    return phone;
        //}

        //public async Task<string> GetLogo(int id)
        //{
        //    Settings settings = await _db.GetSettingsByID();
        //    string imageBase64 = Convert.ToBase64String(settings.Logo);
        //    return imageBase64;
        //}
    }

}






