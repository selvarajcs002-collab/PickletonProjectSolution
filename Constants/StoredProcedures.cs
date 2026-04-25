namespace PickleonProjectSolution.Constants
{
    public static class StoredProcedures
    {
        public const string ManageUsers = "dbo.sp_manage_users";
        public const string ValidateUserLogin = "dbo.sp_validate_user_login";
        public const string ManageProfiles = "dbo.sp_manage_profiles";
        public const string GetProfileByUserId = "dbo.sp_GetProfileByUserId";
        public const string SaveUserProfile = "dbo.sp_save_user_profile";
        public const string InsertUserImages = "dbo.sp_InsertUserImages";
        public const string InsertUserAdditionalImage = "dbo.sp_insert_user_additional_image";
        public const string ManagePosts = "dbo.sp_manage_posts";
    }
}
