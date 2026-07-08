using System;

namespace nvrplugin.Driver
{
    /// <summary>
    /// GUIDs and constants identifying the NVR Embarqué MIP Driver Framework driver.
    /// These are distinct from the plugin GUIDs declared in <see cref="nvrpluginDefinition"/>,
    /// since the driver runs as a separate DriverFramework process launched by the Recording Server.
    /// </summary>
    internal static class nvrpluginDriverConstants
    {
        internal static readonly Guid DriverId = new Guid("f1a2b3c4-d5e6-4f70-8192-a3b4c5d6e7f8");
        internal const string DriverName = "NVR Embarqué Driver";
        internal const string DriverGroupName = "NVR Embarqué";
        internal const string DriverManufacturer = "MilestoneDev";
        internal const string DriverVersion = "1.0.0.0";
        internal static readonly Guid SupportedProductId = new Guid("a1b2c3d4-e5f6-4708-9192-a3b4c5d6e7f9");
        internal const string SupportedProductName = "NVR Embarqué";

        // Item.Properties keys shared with nvrplugin.Admin.nvrpluginItemManager
        internal const string PropertyIPAddress = "IPAddress";
        internal const string PropertyPort = "Port";
        internal const string PropertyUsername = "Username";
        internal const string PropertyPassword = "Password";
        internal const string PropertyChannelCount = "ChannelCount";
        internal const string PropertyRtspUrlPattern = "RtspUrlPattern";
        internal const string PropertyHttpApiBaseUrl = "HttpApiBaseUrl";
    }
}
