using KZMS.Auth.Model;
using KZMS.Auth.Repository;
using KZMS.Adminstrator.Model;
using KZMS.Adminstrator.Repository;
    
using System.Security.Claims;

namespace KZMS.UI.Services
{
    public class UserInfoService : IUserInfoService
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAuthRepository _authRepository;
        private readonly IUserRepository _userRepository;



        public UserInfoService(IHttpContextAccessor httpContextAccessor, IAuthRepository authRepository, IUserRepository userRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _authRepository = authRepository;
            _userRepository = userRepository;
        }

        public int GetLoggedInUser()
        {
            var val = _httpContextAccessor.HttpContext.User.Claims
            .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            return int.Parse(val);
        }


        public async Task<string> GetRole()
        {
            Employee employee = await _authRepository.GetLoggedByID(GetLoggedInUser());
            string role = employee.Occupation;
            return role;
        }


        public async Task<string> GetPicture()
        {
            Employee employee = await _authRepository.GetLoggedByID(GetLoggedInUser());
            string imageBase64 = Convert.ToBase64String(employee.Picture);
            return imageBase64;
        }

        public async Task<string> GetFullName()
        {
            Employee employee = await _authRepository.GetLoggedByID(GetLoggedInUser());
            string employeeFullName = $"{employee.Initials} {employee.LastName}";
            return employeeFullName;
        }

        public async Task<string> GetTitle()
        {
            Employee employee = await _authRepository.GetLoggedByID(GetLoggedInUser());
            string title = employee.Title;
            return title;
        }

        //public async Task<string> GetAddress(int id)
        //{
        //    Settings settings = await _userRepository.GetSettingsByID(id);
        //    string address = settings.Address;
        //    return address;
        //}
        //public async Task<string> GetBusinessName(int id)
        //{
        //    Settings settings = await _userRepository.GetSettingsByID(id);
        //    string businessName = settings.BusinessName;
        //    return businessName;
        //}
        //public async Task<string> GetSlogan(int id)
        //{
        //    Settings settings = await _userRepository.GetSettingsByID(id);
        //    string slogan = settings.Slogan;
        //    return slogan;
        //}
        //public async Task<string> GetPhone(int id)
        //{
        //    Settings settings = await _userRepository.GetSettingsByID(id);
        //    string phone = settings.Phone;
        //    return phone;
        //}

        //public async Task<string> GetLogo(int id)
        //{
        //    Settings settings = await _userRepository.GetSettingsByID(id);
        //    string imageBase64 = Convert.ToBase64String(settings.Logo);
        //    return imageBase64;
        //}
    }
}
