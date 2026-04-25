using Supabase;
using System.Data;
using System.Data.SqlClient;
using PickleonProjectSolution.Constants;

namespace PickleonProjectSolution.Busineesslayer
{
    public class UserProfileImageService
    {
        private readonly Client _supabase;
        private readonly string _connectionString;

        public UserProfileImageService(Client supabase, IConfiguration configuration)
        {
            _supabase = supabase;
            _connectionString = configuration.GetConnectionString("DefaultConnection"); 
        }

        public async Task<object> UploadImages(long userId, IFormFile profileImage, IFormFile backgroundImage)
        {
            string profile_bucket = "Profile_Image_Bucket";
            string background_bucket = "Background_image_Bucket";

            // Upload Profile Image
            var profileUrl = await UploadToSupabase(profileImage, profile_bucket, "profile");

            // Upload Background Image
            var backgroundUrl = await UploadToSupabase(backgroundImage, background_bucket, "background");

            // Save URLs in DB
            return await SaveUrlsToDatabase(userId, profileUrl, backgroundUrl);
        }

        private async Task<string> UploadToSupabase(IFormFile file, string bucket, string folder)
        {
            using var stream = file.OpenReadStream();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);

            byte[] fileBytes = memoryStream.ToArray();

            string filePath = $"{folder}/{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            await _supabase.Storage
                .From(bucket)
                .Upload(fileBytes, filePath);

            return _supabase.Storage
                .From(bucket)
                .GetPublicUrl(filePath);
        }

        private async Task<object> SaveUrlsToDatabase(long userId, string profileUrl, string backgroundUrl)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(StoredProcedures.InsertUserImages, con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@user_id", userId);
            cmd.Parameters.AddWithValue("@profile_image_url", profileUrl);
            cmd.Parameters.AddWithValue("@background_image_url", backgroundUrl);

            await con.OpenAsync();

            SqlDataReader reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new
                {
                    user_id = reader["user_id"],
                    profile_image_url = reader["profile_image_url"],
                    background_image_url = reader["background_image_url"]
                };
            }

            return null;
        }

        public async Task<List<object>> UploadAdditionalImages(long userId, List<IFormFile> files)
        {
            string bucket = "Profile_Image_Bucket";
            List<string> imageUrls = new List<string>();

            foreach (var file in files)
            {
                using var stream = file.OpenReadStream();
                using var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);

                byte[] fileBytes = memoryStream.ToArray();

                string filePath = $"gallery/{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

                await _supabase.Storage
                    .From(bucket)
                    .Upload(fileBytes, filePath);

                var url = _supabase.Storage
                    .From(bucket)
                    .GetPublicUrl(filePath);

                imageUrls.Add(url);
            }

            // Prepare DataTable for TVP
            DataTable table = new DataTable();
            table.Columns.Add("add_image_url", typeof(string));

            foreach (var url in imageUrls)
            {
                table.Rows.Add(url);
            }

            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(StoredProcedures.InsertUserAdditionalImage, con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@user_id", userId);

            SqlParameter tvpParam = cmd.Parameters.AddWithValue("@image_urls", table);
            tvpParam.SqlDbType = SqlDbType.Structured;
            tvpParam.TypeName = "ImageUrlTableType";

            await con.OpenAsync();

            List<object> result = new List<object>();

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(new
                {
                    user_id = reader["user_id"],
                    add_image_url = reader["add_image_url"],
                    uploaded_at = reader["uploaded_at"]
                });
            }

            return result;
        }
    }
}