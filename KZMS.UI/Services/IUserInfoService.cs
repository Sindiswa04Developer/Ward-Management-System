namespace KZMS.UI.Services
{
    public interface IUserInfoService
    {
        int GetLoggedInUser();
        Task<string> GetRole();

        Task<string> GetFullName();

        Task<string> GetPicture();

        Task<string> GetTitle();
        //Task<string> GetBusinessName(int id);
        //Task<string> GetLogo(int id);
        //Task<string> GetAddress(int id);
        //Task<string> GetSlogan(int id);
        //Task<string> GetPhone(int id);
    }
}