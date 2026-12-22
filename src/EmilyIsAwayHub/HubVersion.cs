namespace EmilyIsAwayHub
{
    public static class HubVersion
    {
        public const string Name = "Emily is Away Hub";
        public const string Version = "2.0.0";

        // How a version is spoken and shown: "2.0.0" -> "2.0", "2.1.0" -> "2.1", "2.1.3" unchanged.
        public static string Spoken(string version)
        {
            string[] parts = version.Split('.');
            return parts.Length == 3 && parts[2] == "0" ? parts[0] + "." + parts[1] : version;
        }
    }
}
