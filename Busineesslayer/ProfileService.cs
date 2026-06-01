using Microsoft.Data.SqlClient;
using PickleonProjectSolution.GetProfile;
using PickleonProjectSolution.Profile.Model;
using Supabase;
using System.Data;
using System.Text.Json;
using PickleonProjectSolution.Constants;

namespace PickleonProjectSolution.Busineesslayer
{
    public class ProfileService : IProfileService
    {
        private readonly string _connectionString;
        private readonly ILogger<ProfileService> _logger;
        private readonly Client _supaBase;
        public ProfileService(IConfiguration configuration, ILogger<ProfileService> logger)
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

        public async Task<FullProfileResponse> CreateFullProfileAsync(FullProfileRequest request)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));

            var response = new FullProfileResponse();

            try
            {
                await using var conn = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(StoredProcedures.ManageProfiles, conn)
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

        public async Task<GetProfileResponse?> GetFullProfileByUserId(int userId)
        {
            if (userId <= 0)
                throw new ArgumentOutOfRangeException(nameof(userId));

            GetProfileResponse? profile = null;

            try
            {
                using var conn = new SqlConnection(_connectionString);

                // SP: sp_GetProfileByUserId — fetches from UserProfiles (main table)
                // and LEFT JOINs: PlayingHistory, NotableTournaments,
                //                 user_profile_images, user_additional_images
                // All joins use user_id column (not sign_up_id)
                using var cmd = new SqlCommand(StoredProcedures.GetProfileByUserId, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                await conn.OpenAsync();

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    if (profile == null)
                    {
                        profile = new GetProfileResponse
                        {
                            SignUpId = HasColumn(reader, "SignUpId") && reader["SignUpId"] != DBNull.Value
                                ? ToNullableInt(reader["SignUpId"]) ?? 0
                                : 0,

                            Email_ID = HasColumn(reader, "email_ID")
                                ? reader["email_ID"]?.ToString()
                                : null,

                            User_id = HasColumn(reader, "User_id") && reader["User_id"] != DBNull.Value
                                ? ToNullableInt(reader["User_id"])
                                : null,

                            UserName = HasColumn(reader, "userName")
                                ? reader["userName"]?.ToString()
                                : null,

                            Age = HasColumn(reader, "Age") && reader["Age"] != DBNull.Value
                                ? ToNullableInt(reader["Age"])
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

                            // ── New Coach Fields ──
                            CoachingSince = HasColumn(reader, "Coaching_since")
                                ? reader["Coaching_since"]?.ToString()
                                : null,

                            OpenTo = HasColumn(reader, "Open_to")
                                ? reader["Open_to"]?.ToString()
                                : null,

                            CoachingTrainingLevel = HasColumn(reader, "Coaching_training_level")
                                ? reader["Coaching_training_level"]?.ToString()
                                : null,

                            CoachingLocation = HasColumn(reader, "Coaching_location")
                                ? reader["Coaching_location"]?.ToString()
                                : null,

                            CoachingSpecialisation = HasColumn(reader, "Coaching_specialisation")
                                ? reader["Coaching_specialisation"]?.ToString()
                                : null,

                            Certification = HasColumn(reader, "Certification")
                                ? reader["Certification"]?.ToString()
                                : null,

                            // NotableTournaments — JSON string built by SP subquery (FOR JSON PATH)
                            // The UI's about-player.tsx reads: JSON.parse(profile.Tournaments)
                            Tournaments = HasColumn(reader, "Tournaments") && reader["Tournaments"] != DBNull.Value
                                ? reader["Tournaments"].ToString()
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
                    "Error executing sp_GetProfileByUserId for UserId={UserId}",
                    userId);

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
                await using var cmd = new SqlCommand(StoredProcedures.SaveUserProfile, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // ── Identity ─────────────────────────────────────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = request.UserId });

                // ── Personal Info ─────────────────────────────────────────────────────────
                // Payload: "userName"  → model: FullName  → SP: @FullName
                cmd.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 255) { Value = (object?)request.FullName ?? DBNull.Value });

                // Payload: "Playing_level" → model: PlayingLevel → SP: @PlayingLevel
                cmd.Parameters.Add(new SqlParameter("@PlayingLevel", SqlDbType.NVarChar, 100) { Value = (object?)request.PlayingLevel ?? DBNull.Value });

                // Payload: "Playing_since" → model: PlayingSinceMonth → SP: @PlayingSinceMonth
                cmd.Parameters.Add(new SqlParameter("@PlayingSinceMonth", SqlDbType.NVarChar, 50) { Value = (object?)request.PlayingSinceMonth ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PlayingSinceYear", SqlDbType.NVarChar, 50) { Value = (object?)request.PlayingSinceYear ?? DBNull.Value });

                // Payload: "Power_hand" → model: PowerHand → SP: @PowerHand
                cmd.Parameters.Add(new SqlParameter("@PowerHand", SqlDbType.NVarChar, 50) { Value = (object?)request.PowerHand ?? DBNull.Value });

                // Payload: "Back_hand" → model: BackHand → SP: @BackHand
                cmd.Parameters.Add(new SqlParameter("@BackHand", SqlDbType.NVarChar, 50) { Value = (object?)request.BackHand ?? DBNull.Value });

                // Payload: "Club" → model: ClubName → SP: @ClubName
                cmd.Parameters.Add(new SqlParameter("@ClubName", SqlDbType.NVarChar, 255) { Value = (object?)request.ClubName ?? DBNull.Value });

                // ── Image URLs ────────────────────────────────────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@CoverImageUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.CoverImageUrl ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@ProfileImageUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.ProfileImageUrl ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PlayingImageUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.PlayingImageUrl ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PlayingVideoUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.PlayingVideoUrl ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@NetPlayImageUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.NetPlayImageUrl ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@ExtraImageUrl", SqlDbType.NVarChar, -1) { Value = (object?)request.ExtraImageUrl ?? DBNull.Value });

                // ── Demographics ──────────────────────────────────────────────────────────
                // Payload: "Age": 46   → model: Age (string) → SP: @YearBorn (nvarchar column)
                cmd.Parameters.Add(new SqlParameter("@YearBorn", SqlDbType.NVarChar, 50) { Value = (object?)request.Age ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Gender", SqlDbType.NVarChar, 50) { Value = (object?)request.Gender ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Location", SqlDbType.NVarChar, 255) { Value = (object?)request.Location ?? DBNull.Value });

                // Payload: "DUPR_profile_link" → model: DuprLink → SP: @DuprLink
                cmd.Parameters.Add(new SqlParameter("@DuprLink", SqlDbType.NVarChar, -1) { Value = (object?)request.DuprLink ?? DBNull.Value });

                // ── Bio & Skills ──────────────────────────────────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@About", SqlDbType.NVarChar, -1) { Value = (object?)request.About ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Skills", SqlDbType.NVarChar, -1) { Value = (object?)request.Skills ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Equipment", SqlDbType.NVarChar, 255) { Value = (object?)request.Equipment ?? DBNull.Value });

                // ── Coaching ──────────────────────────────────────────────────────────────
                // Payload: "Coach_name" → model: CoachName → SP: @CoachName
                cmd.Parameters.Add(new SqlParameter("@CoachName", SqlDbType.NVarChar, 255) { Value = (object?)request.CoachName ?? DBNull.Value });

                // Payload: "Training_location" → model: TrainingLocation → SP: @TrainingLocation
                cmd.Parameters.Add(new SqlParameter("@TrainingLocation", SqlDbType.NVarChar, 255) { Value = (object?)request.TrainingLocation ?? DBNull.Value });

                // ── New Coach Fields ──
                cmd.Parameters.Add(new SqlParameter("@CoachingSince", SqlDbType.NVarChar, 50) { Value = (object?)request.CoachingSince ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@OpenTo", SqlDbType.NVarChar, 100) { Value = (object?)request.OpenTo ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@CoachingTrainingLevel", SqlDbType.NVarChar, 255) { Value = (object?)request.CoachingTrainingLevel ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@CoachingLocation", SqlDbType.NVarChar, 255) { Value = (object?)request.CoachingLocation ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@CoachingSpecialisation", SqlDbType.NVarChar, -1) { Value = (object?)request.CoachingSpecialisation ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Certification", SqlDbType.NVarChar, 100) { Value = (object?)request.Certification ?? DBNull.Value });

                // ── Tournaments (multiple rows → NotableTournaments table) ──────────────
                // UI sends Tournaments as JSON.stringify(...) → arrives as a plain string.
                // Pass directly to @TournamentsJson — SP uses OPENJSON to parse it.
                cmd.Parameters.Add(new SqlParameter("@TournamentsJson", SqlDbType.NVarChar, -1)
                {
                    Value = !string.IsNullOrWhiteSpace(request.Tournaments)
                        ? (object)request.Tournaments
                        : DBNull.Value
                });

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


        #region Private Methods 
        private static bool HasColumn(SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static int? ToNullableInt(object? value)
        {
            if (value == null || value == DBNull.Value)
                return null;

            if (value is int intValue)
                return intValue;

            var raw = value.ToString();
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            return int.TryParse(raw, out var parsed) ? parsed : null;
        }
        #endregion
    }
}
