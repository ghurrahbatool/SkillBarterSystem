using SkillBarter.Data;
using SkillBarter.Helpers;

namespace SkillBarter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // MUST be first — creates skillbarter.db and seeds data
            DatabaseInitializer.Initialize();

            ApplicationConfiguration.Initialize();
            Application.Run(new Forms.LoginForm());
        }
    }
}