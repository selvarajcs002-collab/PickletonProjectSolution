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
                await using var cmd = new SqlCommand("sp_manage_users", conn)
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

        public async Task<FullProfileResponse> CreateFullProfileAsync(FullProfileRequest request)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));

            var response = new FullProfileResponse();

            try
            {
                await using var conn = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand("sp_manage_profiles", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // ?? Mode
                cmd.Parameters.Add(new SqlParameter("@Mode", SqlDbType.VarChar, 10)
                {
                    Value = "INSERT"
                });

                // ?? Input Parameters (Mapped correctly to your table)
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int)
                {
                    Value = request.Sign_up_id
                });

                cmd.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 255)
                {
                    Value = (object?)request.UserName ?? DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@Age", SqlDbType.NVarChar, 50)
                {
                    Value = (object?)request.Age?.ToString() ?? DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@Gender", SqlDbType.NVarChar, 50)
                {
                    Value = (object?)request.Gender ?? DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@PlayingLevel", SqlDbType.NVarChar, 50)
                {
                    Value = (object?)request.Playing_level ?? DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@Location", SqlDbType.NVarChar, 255)
                {
                    Value = (object?)request.Location ?? DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@StartedPlayingMonth", SqlDbType.NVarChar, 50)
                {
                    Value = (object?)request.Playing_since ?? DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@DuprLink", SqlDbType.NVarChar, -1)
                {
                    Value = (object?)request.DUPR_profile_link ?? DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@FavoriteCourts", SqlDbType.NVarChar, -1)
                {
                    Value = (object?)request.Often_seen_playing ?? DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@PlayStyle", SqlDbType.NVarChar, 100)
                {
                    Value = (object?)request.Power_hand ?? DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@PreferredType", SqlDbType.NVarChar, 100)
                {
                    Value = (object?)request.Back_hand ?? DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@SelectedSkills", SqlDbType.NVarChar, -1)
                {
                    Value = (object?)request.Skills ?? DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@Highlights", SqlDbType.NVarChar, -1)
                {
                    Value = (object?)request.About ?? DBNull.Value
                });

                // ?? OUTPUT Parameters
                var profileIdParam = new SqlParameter("@OutProfileId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };

                var messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 500)
                {
                    Direction = ParameterDirection.Output
                };

                cmd.Parameters.Add(profileIdParam);
                cmd.Parameters.Add(messageParam);

                await conn.OpenAsync().ConfigureAwait(false);

                await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);

                // ?? Read Output
                response.Sign_up_id = request.Sign_up_id;

                response.Message = messageParam.Value?.ToString() ?? "Profile created";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating full profile in database.");
                response.Message = $"Error creating profile: {ex.Message}";
            }

            return response;
        }

        public async Task<GetProfileResponse?> GetFullProfileBySignUpId(long signUpId)
        {
            if (signUpId <= 0)
                throw new ArgumentOutOfRangeException(nameof(signUpId));

            GetProfileResponse? profile = null;

            try
            {
                using var conn = new SqlConnection(_connectionString);

                using var cmd = new SqlCommand("sp_GetFullProfileBySignUpId", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("@Sign_up_id", SqlDbType.BigInt).Value = signUpId;

                await conn.OpenAsync();

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    if (profile == null)
                    {
                        profile = new GetProfileResponse
                        {
                            SignUpId = HasColumn(reader, "SignUpId") && reader["SignUpId"] != DBNull.Value
                                ? Convert.ToInt32(reader["SignUpId"])
                                : 0,

                            Email_ID = HasColumn(reader, "email_ID")
                                ? reader["email_ID"]?.ToString()
                                : null,

                            User_id = HasColumn(reader, "User_id") && reader["User_id"] != DBNull.Value
                                ? (int?)Convert.ToInt32(reader["User_id"])
                                : null,

                            UserName = HasColumn(reader, "userName")
                                ? reader["userName"]?.ToString()
                                : null,

                            Age = HasColumn(reader, "Age") && reader["Age"] != DBNull.Value
                                ? (int?)Convert.ToInt32(reader["Age"])
                                : null,

                            Gender = HasColumn(reader, "Gender")
                                ? reader["Gender"]?.ToString()
                                : null,

                            Playing_level = HasColumn(reader, "Playing_level")
                                ? reader["Playing_level"]?.ToString()
                                : null,

                            Location = HasColumn(reader, "Location")
                                ? reader["Location"]?.ToString()
                                : null,

                            Playing_since = HasColumn(reader, "Playing_since")
                                ? reader["Playing_since"]?.ToString()
                                : null,

                            Power_hand = HasColumn(reader, "Power_hand")
                                ? reader["Power_hand"]?.ToString()
                                : null,

                            Back_hand = HasColumn(reader, "Back_hand")
                                ? reader["Back_hand"]?.ToString()
                                : null,

                            DUPR_profile_link = HasColumn(reader, "DUPR_profile_link")
                                ? reader["DUPR_profile_link"]?.ToString()
                                : null,

                            Often_seen_playing = HasColumn(reader, "Often_seen_playing")
                                ? reader["Often_seen_playing"]?.ToString()
                                : null,

                            About = HasColumn(reader, "About")
                                ? reader["About"]?.ToString()
                                : null,

                            Skills = HasColumn(reader, "Skills")
                                ? reader["Skills"]?.ToString()
                                : null,

                            Coach_name = HasColumn(reader, "Coach_name")
                                ? reader["Coach_name"]?.ToString()
                                : null,

                            Club = HasColumn(reader, "Club")
                                ? reader["Club"]?.ToString()
                                : null,

                            Training_location = HasColumn(reader, "Training_location")
                                ? reader["Training_location"]?.ToString()
                                : null,

                            Equipment = HasColumn(reader, "Equipment")
                                ? reader["Equipment"]?.ToString()
                                : null,

                            Tournament_name = HasColumn(reader, "Tournament_name")
                                ? reader["Tournament_name"]?.ToString()
                                : null,

                            Category = HasColumn(reader, "Category")
                                ? reader["Category"]?.ToString()
                                : null,

                            Year = HasColumn(reader, "Year") && reader["Year"] != DBNull.Value
                                ? (int?)Convert.ToInt32(reader["Year"])
                                : null,

                            Result = HasColumn(reader, "Result")
                                ? reader["Result"]?.ToString()
                                : null,

                            ProfileImageUrl = HasColumn(reader, "ProfileImageURL") && reader["ProfileImageURL"] != DBNull.Value
                                ? reader["ProfileImageURL"].ToString()
                                : null,

                            BackgroundImageUrl = HasColumn(reader, "BackgroundImageURL") && reader["BackgroundImageURL"] != DBNull.Value
                                ? reader["BackgroundImageURL"].ToString()
                                : null
                        };
                    }

                    if (HasColumn(reader, "AdditionalImageURL") &&
                        reader["AdditionalImageURL"] != DBNull.Value)
                    {
                        var imageUrl = reader["AdditionalImageURL"].ToString();

                        if (!string.IsNullOrEmpty(imageUrl) &&
                            !profile.AdditionalImageUrls.Contains(imageUrl))
                        {
                            profile.AdditionalImageUrls.Add(imageUrl);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error executing sp_GetFullProfileBySignUpId for Sign_up_id={SignUpId}",
                    signUpId);

                return null;
            }

            return profile;
        }

        public async Task<ProfileSaveResponse> SaveUserProfileAsync(OnboardingProfileRequest request)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));

            var response = new ProfileSaveResponse();

            try
            {
                await using var conn = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand("sp_save_user_profile", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = request.UserId });
                cmd.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 255) { Value = (object?)request.FullName ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PlayingLevel", SqlDbType.NVarChar, 100) { Value = (object?)request.PlayingLevel ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PlayingSinceMonth", SqlDbType.NVarChar, 50) { Value = (object?)request.PlayingSinceMonth ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PlayingSinceYear", SqlDbType.NVarChar, 50) { Value = (object?)request.PlayingSinceYear ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PowerHand", SqlDbType.NVarChar, 50) { Value = (object?)request.PowerHand ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@BackHand", SqlDbType.NVarChar, 50) { Value = (object?)request.BackHand ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@ClubName", SqlDbType.NVarChar, 255) { Value = (object?)request.ClubName ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@CoverImageUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.CoverImageUrl ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@ProfileImageUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.ProfileImageUrl ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@YearBorn", SqlDbType.NVarChar, 50) { Value = (object?)request.YearBorn ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Gender", SqlDbType.NVarChar, 50) { Value = (object?)request.Gender ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Location", SqlDbType.NVarChar, 255) { Value = (object?)request.Location ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@DuprLink", SqlDbType.NVarChar, -1) { Value = (object?)request.DuprLink ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PlayingImageUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.PlayingImageUrl ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PlayingVideoUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.PlayingVideoUrl ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@NetPlayImageUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.NetPlayImageUrl ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@ExtraImageUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.ExtraImageUrl ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@About", SqlDbType.NVarChar, -1) { Value = (object?)request.About ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Skills", SqlDbType.NVarChar, -1) { Value = (object?)request.Skills ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Equipment", SqlDbType.NVarChar, 255) { Value = (object?)request.Equipment ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@CoachName", SqlDbType.NVarChar, 255) { Value = (object?)request.CoachName ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@TrainingLocation", SqlDbType.NVarChar, 255) { Value = (object?)request.TrainingLocation ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@TournamentName", SqlDbType.NVarChar, 255) { Value = (object?)request.TournamentName ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Category", SqlDbType.NVarChar, 100) { Value = (object?)request.Category ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Year", SqlDbType.NVarChar, 50) { Value = (object?)request.Year ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Result", SqlDbType.NVarChar, 100) { Value = (object?)request.Result ?? DBNull.Value });

                await conn.OpenAsync().ConfigureAwait(false);

                using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);
                if (await reader.ReadAsync().ConfigureAwait(false))
                {
                    response.Status = Convert.ToInt32(reader["Status"]);
                    response.Message = reader["Message"]?.ToString();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving onboarding profile for UserId: {UserId}", request.UserId);
                response.Status = 0;
                response.Message = $"Error: {ex.Message}";
            }

            return response;
        }

        private static bool HasColumn(SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }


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

    }
}