namespace PickleonProjectSolution.Constants
{
    public static class StoredProcedures
    {
        public const string ManageUsers              = "dbo.sp_manage_users";
        public const string ValidateUserLogin        = "dbo.sp_validate_user_login";
        public const string ManageProfiles           = "dbo.sp_manage_profiles";
        public const string GetProfileByUserId       = "dbo.sp_GetProfileByUserId";
        public const string SaveUserProfile          = "dbo.sp_save_user_profile";
        public const string InsertUserImages         = "dbo.sp_InsertUserImages";
        public const string InsertUserAdditionalImage = "dbo.sp_insert_user_additional_image";
        public const string ManagePosts              = "dbo.sp_manage_posts";
        public const string ManagePostLikes          = "dbo.sp_manage_post_likes";
        public const string ManageHiddenPosts        = "dbo.sp_manage_hidden_posts";
        public const string ManagePinnedPosts        = "dbo.sp_manage_pinned_posts";
        public const string ManagePostComments       = "dbo.sp_manage_post_comments";
        public const string ManageQuestionAnswers    = "dbo.sp_manage_question_answers";
        public const string SearchUsers              = "dbo.sp_search_users";
        public const string ManageUserConnections    = "dbo.sp_manage_user_connections";
        public const string ManageNotifications      = "dbo.sp_manage_notifications";
        public const string CreateAppreciation       = "dbo.sp_CreateAppreciation";
    }
}
