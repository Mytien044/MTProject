using MTProject.Debugging;

namespace MTProject
{
    public class MTProjectConsts
    {
        public const string LocalizationSourceName = "MTProject";

        public const string ConnectionStringName = "Default";

        public const bool MultiTenancyEnabled = true;


        /// <summary>
        /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
        /// </summary>
        public static readonly string DefaultPassPhrase =
            DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "b154aa4ee38e411dabc53667a8fcc85f";
    }
}
