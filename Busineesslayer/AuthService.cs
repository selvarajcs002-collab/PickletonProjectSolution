using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PickleonProjectSolution.Profile.GetProfileModel;
using System;
using PickleonProjectSolution.Constants;
using System.Data;

public class AuthService
{
    private readonly IConfiguration _configuration;

    public AuthService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public LoginResponse ValidateLogin(string email, string password)
    {
        LoginResponse response = new LoginResponse();

        string? connStr = _configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connStr))
        {
            response.Status = 0;
            response.Message = "Connection string not found.";
            return response;
        }

        using (SqlConnection con = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(StoredProcedures.ValidateUserLogin, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Email_Id", email);
                cmd.Parameters.AddWithValue("@PasswordHash", password);

                SqlParameter userIdParam = new SqlParameter("@UserId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter isValidParam = new SqlParameter("@IsValid", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 500) { Direction = ParameterDirection.Output };

                cmd.Parameters.Add(userIdParam);
                cmd.Parameters.Add(isValidParam);
                cmd.Parameters.Add(messageParam);

                con.Open();
                cmd.ExecuteNonQuery();

                response.UserId = userIdParam.Value != DBNull.Value ? Convert.ToInt32(userIdParam.Value) : (int?)null;
                response.Status = isValidParam.Value != DBNull.Value ? Convert.ToInt32(isValidParam.Value) : 0;
                response.Message = messageParam.Value?.ToString() ?? "No message returned";
            }
        }

        return response;
    }
}