using KZMS.Auth.Model;
using KZMS.DataAccess.SqlDatabaseAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Auth.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ISqlDataAccess _db;
        public AuthRepository(ISqlDataAccess db)
        {
            _db = db;
        }
        public async Task <Employee> ValidateUser(Login login)
        {
            try
            {
                IEnumerable<Employee> employee = await _db.GetData<Employee, dynamic>("sp_ValidateUser",new {

                    login.Email,
                    login.Password

                });

                return employee.FirstOrDefault();
            }
            catch 
            {
                return null;
            }
        }

        public async Task<Employee> GetLoggedByID(int id)
        {
            try
            {
                IEnumerable<Employee> employees = await _db.GetData<Employee, dynamic>("sp_GetLoggedByID", new
                {
                    UserID = id
                });

                return employees.FirstOrDefault();
            }
            catch (Exception ex)
            {
              return null; 
            }
        }

        public async Task<Employee> FindByName(string email)
        {
            try
            {
                IEnumerable<Employee> employees = await _db.GetData<Employee, dynamic>("sp_FindByEmail", new
                {
                    Email = email
                });

                return employees.FirstOrDefault();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<bool> RemovePassword(int id)
        {
            try
            {
                // Call SaveData to execute the stored procedure and get the number of rows affected
                var rowsAffected = await _db.SaveData("sp_RemovePassword", new { UserID = id });
                return rowsAffected > 0;  // Return true if at least one row was affected
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return false;
            }
        }



        public async Task<bool> ChangePassword(int id, string password)
        {
            try
            {
                // Log before calling the stored procedure
                Console.WriteLine($"Attempting to change password for UserID: {id}");

                var rowsAffected = await _db.SaveData("sp_ChangePassword", new { UserID = id, Password = password });

                // Log after the stored procedure call
                Console.WriteLine($"Rows affected: {rowsAffected}");

                return rowsAffected > 0;  // Return true if at least one row was affected
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                Console.WriteLine($"Error in ChangePassword: {ex.Message}");
                return false;
            }
        }




    }
}
