using SkillBarter.Models;

namespace SkillBarter.Helpers
{
    public static class SessionState
    {
        public static User? CurrentUser { get; set; }
        public static bool IsLoggedIn => CurrentUser != null;

        public static void Logout() => CurrentUser = null;

        public static void Reload()
        {
            if (CurrentUser == null) return;
            var fresh = Services.AuthenticationService.GetById(CurrentUser.Id);
            if (fresh != null) CurrentUser = fresh;
        }
    }
}