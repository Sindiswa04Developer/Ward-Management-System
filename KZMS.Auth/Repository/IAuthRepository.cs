using KZMS.Auth.Model;
using System.Threading.Tasks;

namespace KZMS.Auth.Repository
{
    public interface IAuthRepository
    {

        Task<Employee> ValidateUser(Login login);

        Task<Employee> GetLoggedByID(int id);
        Task<Employee> FindByName(string email);
        Task<bool> RemovePassword(int id);
        Task<bool> ChangePassword(int id, string password);
    }
}