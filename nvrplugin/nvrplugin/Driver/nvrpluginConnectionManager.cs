using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using VideoOS.Platform.DriverFramework;
using VideoOS.Platform.DriverFramework.Data.Settings;
using VideoOS.Platform.DriverFramework.Managers;

namespace nvrplugin.Driver
{
    /// <summary>
    /// Manages the connection/session between the driver process and the NVR embarqué.
    /// [MANDATORY manager - see VideoOS.Platform.DriverFramework.Managers.ConnectionManager]
    /// </summary>
    public class nvrpluginConnectionManager : ConnectionManager
    {
        private NvrConnection _connection;

        public nvrpluginConnectionManager(Container container) : base(container)
        {
        }

        /// <summary>
        /// Exposes the active connection so other managers (Configuration/Stream/Playback)
        /// can share the same authenticated session.
        /// </summary>
        public NvrConnection Connection => _connection;

        /// <summary>
        /// Custom hardware settings (ChannelCount, RtspUrlPattern, HttpApiBaseUrl) as configured
        /// in the Management Client, delivered by the framework at connect time.
        /// </summary>
        public IReadOnlyDictionary<string, string> HardwareSettings { get; private set; }
            = new Dictionary<string, string>();

        public override void Connect(Uri uri, string userName, SecureString password, ICollection<HardwareSetting> hardwareSettings)
        {
            HardwareSettings = hardwareSettings?.ToDictionary(s => s.Key, s => s.Value)
                ?? new Dictionary<string, string>();

            string plainPassword = ToPlainString(password);

            HardwareSettings.TryGetValue(nvrpluginDriverConstants.PropertyHttpApiBaseUrl, out var httpApiBaseUrl);
            HardwareSettings.TryGetValue(nvrpluginDriverConstants.PropertyRtspUrlPattern, out var rtspUrlPattern);

            _connection = new NvrConnection(uri.Host, uri.Port, userName, plainPassword, httpApiBaseUrl, rtspUrlPattern);
            _connection.Authenticate();
        }

        public override void Close()
        {
            _connection?.Dispose();
            _connection = null;
        }

        public override bool IsConnected => _connection?.Ping() ?? false;

        private static string ToPlainString(SecureString secureString)
        {
            if (secureString == null)
                return null;

            IntPtr unmanagedString = IntPtr.Zero;
            try
            {
                unmanagedString = Marshal.SecureStringToGlobalAllocUnicode(secureString);
                return Marshal.PtrToStringUni(unmanagedString);
            }
            finally
            {
                if (unmanagedString != IntPtr.Zero)
                    Marshal.ZeroFreeGlobalAllocUnicode(unmanagedString);
            }
        }
    }
}
