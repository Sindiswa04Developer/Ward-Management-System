using KZMS.Adminstrator.Model;
using KZMS.DataAccess.SqlDatabaseAccess;
using KZMS.STOCKMANAGER.Models;
using Consumables = KZMS.STOCKMANAGER.Models.Consumables;
using ConsumablesViewModel = KZMS.STOCKMANAGER.Models.ConsumablesViewModel;


namespace KZMS.STOCKMANAGER.Repository
{
    public class StockManagerRepository:IStockManagerRepository
    {
        private readonly ISqlDataAccess _db;

        public StockManagerRepository(ISqlDataAccess db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Consumables>> GetAllConsumables()
        {
            string query = "sp_get_consumables";
            return await _db.GetData<Consumables, dynamic>(query, new { });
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

		public async Task<Consumables> GetConsumableByID(int id)
		{
			IEnumerable<Consumables> result = await _db.GetData<Consumables, dynamic>("sp_get_consumablebyid", new { ConsumablesID = id });
			return result.FirstOrDefault();
		}

        public async Task<IEnumerable<Consumables>> Consumables()
        {
            string sql = "sp_get_consumables";
            return await _db.GetData<Consumables, dynamic>(sql, new { });
        }

        public async Task<bool> RequestOrder(Consumables consumables)
        {
            try
            {
                await _db.SaveData("sp_Request_Order", new {consumables.ConsumablesID, consumables.Quantity, consumables.StockManagerID, consumables.DateOrdered });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IEnumerable<Consumables>> GetOrders()
        {
            string query = "sp_Get_Orders";
            return await _db.GetData<Consumables, dynamic>(query, new { });
        }

        public async Task<IEnumerable<User>> GetAllStockManagerNames()
        {
            var query = "sp_All_StockManagers";
            return await _db.GetData<User, dynamic>(query, new { });
        }

    }
}
