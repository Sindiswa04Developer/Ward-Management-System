using KZMS.Adminstrator.Model;
using KZMS.Auth.Model;
using KZMS.DataAccess.SqlDatabaseAccess;
using KZMS.SCRIPTMANAGER.Model;

namespace KZMS.SCRIPTMANAGER.Repository
{
    public class ScriptManagerRepository:IScriptManagerRepository
    {
        private readonly ISqlDataAccess _db;

        public ScriptManagerRepository(ISqlDataAccess db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Prescription>> GetAllPrescriptions()
        {
            string query = "sp_Get_Prescriptions_To_Be_Processed";
            return await _db.GetData<Prescription, dynamic>(query, new { });
        }
        public async Task<bool> ApprovePrescription(Prescription prescription)
        {
            try
            {
               
                if (string.IsNullOrEmpty(prescription.Status))
                {
                    prescription.Status = "Approved"; 
                }

                if (prescription.DateProcessed == DateTime.MinValue)
                {
                    prescription.DateProcessed = DateTime.Now; 
                }

                
                var parameters = new
                {
                    prescription.PrescriptionID,
                    prescription.Status, 
                    prescription.DateProcessed
                };

                await _db.SaveData("sp_Approve_Prescription", parameters);
                return true;
            }
            catch (Exception ex)
            {
                
                return false;
            }
        }

        public async Task<bool> DeclinePrescription(Prescription prescription)
        {
            try
            {
                
                if (string.IsNullOrEmpty(prescription.Status))
                {
                    prescription.Status = "Declined"; 
                }

                if (prescription.DateProcessed == DateTime.MinValue)
                {
                    prescription.DateProcessed = DateTime.Now; 
                }

                
                var parameters = new
                {
                    prescription.PrescriptionID,
                    prescription.Status,         
                    prescription.DateProcessed    
                };

                await _db.SaveData("sp_Descline_Prescription", parameters);
                return true;
            }
            catch (Exception ex)
            {
                
                return false;
            }
        }

       
        public async Task<Prescription> GetPrescriptionByID(int id)
        {
            
            IEnumerable<Prescription> result = await _db.GetData<Prescription, dynamic>("sp_get_prescriptionbyid", new { PrescriptionID = id });
            return result.FirstOrDefault(); 
        }

        public async Task<IEnumerable<Prescription>> GetAllProcessedPrescriptions()
        {
            string query = "sp_Get_Processed_Prescriptions";
            return await _db.GetData<Prescription, dynamic>(query, new { });
        }
        public async Task<IEnumerable<Delivery>> GetDeliveries()
        {
            string query = "sp_Get_Deliveries";
            return await _db.GetData<Delivery, dynamic>(query, new { });
        }

        public async Task<bool> RecordDelivery(Delivery delivery)
        {
            try
            {
                await _db.SaveData("sp_Record_Deliveries", new {delivery.MedicationID,delivery.Quantity,delivery.ScriptManagerID,delivery.WardID,delivery.Date});
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<int> GetPendingPrescriptionsCount()
        {
           
            var result = await _db.GetData<int, dynamic>("sp_GetPendingPrescriptionsCount", new { });

            
            return result.FirstOrDefault();
        }


        public async Task<IEnumerable<Consumables>> WeeklyStockTaking()
        {
            string query = "sp_get_consumables";
            return await _db.GetData<Consumables, dynamic>(query, new { });
        }

        public async Task<IEnumerable<KZMS.Adminstrator.Model.Wards>> GetAllWards()
        {
            var query = "sp_get_wards";
            return await _db.GetData<KZMS.Adminstrator.Model.Wards, dynamic>(query, new { });
        }

        public async Task<IEnumerable<KZMS.Adminstrator.Model.Medication>> GetAllMedication()
        {
            var query = "sp_AllMedicationNames";
            return await _db.GetData<KZMS.Adminstrator.Model.Medication, dynamic>(query, new { });
        }

        public async Task<IEnumerable<User>> GetAllScriptManagerNames()
        {
            var query = "sp_AllScriptManagerNames";
            return await _db.GetData<User, dynamic>(query, new { });
        }

        public async Task<Prescription> GetPrescriptionCountsAsync()
        {
            var query = "sp_GetPrescriptionCounts"; // Name of your stored procedure

            try
            {
                var result = await _db.GetData<dynamic, dynamic>(query, new { });

                if (!result.Any())
                {
                    return new Prescription
                    {
                        ApprovedCount = 0,
                        DeclinedCount = 0,
                        ApprovedPercentage = 0,
                        DeclinedPercentage = 0
                    };
                }

                var prescriptionCounts = result.FirstOrDefault();
                int approvedCount = prescriptionCounts.ApprovedCount;
                int declinedCount = prescriptionCounts.DeclinedCount;

                // Calculate percentages
                double totalCount = approvedCount + declinedCount;
                double approvedPercentage = totalCount > 0 ? (approvedCount / totalCount) * 100 : 0;
                double declinedPercentage = totalCount > 0 ? (declinedCount / totalCount) * 100 : 0;

                return new Prescription
                {
                    ApprovedCount = approvedCount,
                    DeclinedCount = declinedCount,
                    ApprovedPercentage = approvedPercentage,
                    DeclinedPercentage = declinedPercentage
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                return new Prescription
                {
                    ApprovedCount = 0,
                    DeclinedCount = 0,
                    ApprovedPercentage = 0,
                    DeclinedPercentage = 0
                };
            }
        }





        //public async Task<Prescription> GetPrescriptionByID(int id)
        //{
        //    IEnumerable<Prescription> result = await _db.GetData<Prescription, dynamic>("sp_get_prescriptionbyid", new { PrescriptionID = id });
        //    return result.FirstOrDefault();



    }
}
