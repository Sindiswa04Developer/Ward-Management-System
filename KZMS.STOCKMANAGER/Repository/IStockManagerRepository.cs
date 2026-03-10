using KZMS.Adminstrator.Model;
using KZMS.STOCKMANAGER.Models;
using Consumables = KZMS.STOCKMANAGER.Models.Consumables;
using ConsumablesViewModel = KZMS.STOCKMANAGER.Models.ConsumablesViewModel;

namespace KZMS.STOCKMANAGER.Repository
{
    public interface IStockManagerRepository
    {
        Task<IEnumerable<Consumables>> GetAllConsumables();
        Task<IEnumerable<ConsumablesViewModel>> ConsumablesLevels();
        Task<bool> UpdateConsumables(Consumables consumables);
        Task<Consumables> GetConsumableByID(int id);
        Task<IEnumerable<Consumables>> Consumables();
        Task<bool> RequestOrder(Consumables consumables);
        Task<IEnumerable<Consumables>> GetOrders();
        Task<IEnumerable<User>> GetAllStockManagerNames();

        //Task<IEnumerable<Consumables>> WeeklyStockTaking();

    }
}
