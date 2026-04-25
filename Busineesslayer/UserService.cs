using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PickleonProjectSolution.SignUp.Models.Request;
using PickleonProjectSolution.SignUp.Models.Response;
using PickleonProjectSolution.Profile.Model;
using PickleonProjectSolution.GetProfile;
using Supabase;
using PickleonProjectSolution.Constants;

namespace PickleonProjectSolution.Busineesslayer
{
    public class UserService : IUserService
    {
        private readonly string _connectionString;
        private readonly ILogger<UserService> _logger;
        private readonly Client _supaBase;
        public UserService(IConfiguration configuration, ILogger<UserService> logger)
        {
            _logger = logger;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;

            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                _logger.LogError("Connection string 'DefaultConnection' not configured.");
                throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
            }
        }

        public string ConnectionString => _connectionString;

        public async Task<SignUpResponse> CreateUserAsync(SignUpRequest request)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));

            var response = new SignUpResponse();

            try
            {
                await using var conn = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(StoredProcedures.ManageUsers, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Input Parameters
                cmd.Parameters.Add(new SqlParameter("@Mode", SqlDbType.VarChar, 10)
                {
                    Value = "INSERT"
                });

                cmd.Parameters.Add(new SqlParameter("@Email_Id", SqlDbType.NVarChar, 255)
                {
                    Value = request.Email_Id ?? (object)DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.NVarChar, -1)
                {
                    Value = request.Password ?? (object)DBNull.Value
                });

                // Output Parameters
                var userIdParam = new SqlParameter("@UserId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };

                var messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 500)
                {
                    Direction = ParameterDirection.Output
                };

                cmd.Parameters.Add(userIdParam);
                cmd.Parameters.Add(messageParam);

                await conn.OpenAsync().ConfigureAwait(false);

                await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);

                // Read Output Values
                response.User_Id = userIdParam.Value?.ToString();
                response.Email_Id = request.Email_Id;
                response.Message = messageParam.Value?.ToString() ?? "No message returned";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user in database.");
                response.Message = $"Error creating user: {ex.Message}";
            }

            return response;
        }

        #region Private Methods
        private static DateTime? ToNullableDateTime(object? value)
        {
            if (value == null || value == DBNull.Value) return null;

            switch (value)
            {
                case DateTime dt:
                    return dt;
                case DateTimeOffset dto:
                    // preserve instant in time; return UTC DateTime
                    return dto.UtcDateTime;
                case string s when DateTime.TryParse(s, out var parsed):
                    return parsed;
                default:
                    try
                    {
                        // last-resort conversion (handles numeric OLE/COM etc.)
                        return Convert.ToDateTime(value);
                    }
                    catch
                    {
                        return null;
                    }
            }
        }
        #endregion

    }
}
