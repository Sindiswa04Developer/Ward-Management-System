using KZMS.Adminstrator.Model;
using KZMS.SCRIPTMANAGER.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.SCRIPTMANAGER.Repository
{
    public interface IScriptManagerRepository
    {
        Task<IEnumerable<Prescription>> GetAllPrescriptions();
        Task<bool> ApprovePrescription(Prescription prescription);
        Task<bool> DeclinePrescription(Prescription prescription);
        Task<IEnumerable<Prescription>> GetAllProcessedPrescriptions();
        Task<IEnumerable<Delivery>> GetDeliveries();
        Task<bool> RecordDelivery(Delivery delivery);
        //Task<Prescription> GetPrescriptionByID(int id);
        Task<Prescription> GetPrescriptionByID(int id);
        Task<int> GetPendingPrescriptionsCount();
        Task<IEnumerable<KZMS.Adminstrator.Model.Wards>> GetAllWards();
        Task<IEnumerable<KZMS.Adminstrator.Model.Medication>> GetAllMedication();
        Task<IEnumerable<User>> GetAllScriptManagerNames();
        Task<Prescription> GetPrescriptionCountsAsync();
    }
}

