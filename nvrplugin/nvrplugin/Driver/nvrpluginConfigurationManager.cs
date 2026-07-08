using System.Collections.Generic;
using VideoOS.Platform.DriverFramework;
using VideoOS.Platform.DriverFramework.Definitions;
using VideoOS.Platform.DriverFramework.Managers;

namespace nvrplugin.Driver
{
    /// <summary>
    /// Discovers the NVR embarqué channels and exposes them as Milestone camera devices.
    /// [MANDATORY manager - see VideoOS.Platform.DriverFramework.Managers.ConfigurationManager]
    /// </summary>
    public class nvrpluginConfigurationManager : ConfigurationManager
    {
        public nvrpluginConfigurationManager(Container container) : base(container)
        {
        }

        private nvrpluginConnectionManager ConnectionManager => (nvrpluginConnectionManager)Container.ConnectionManager;

        private NvrConnection Connection => ConnectionManager.Connection;

        /// <summary>
        /// Builds one CameraDeviceDefinition per channel reported by the NVR.
        /// </summary>
        protected override ICollection<DeviceDefinitionBase> BuildDevices()
        {
            var devices = new List<DeviceDefinitionBase>();

            int fallbackChannelCount = 1;
            ConnectionManager.HardwareSettings.TryGetValue(nvrpluginDriverConstants.PropertyChannelCount, out var channelCountValue);
            int.TryParse(channelCountValue, out fallbackChannelCount);
            if (fallbackChannelCount <= 0)
                fallbackChannelCount = 1;

            var channels = Connection?.GetChannels(fallbackChannelCount) ?? new List<NvrChannel>();

            foreach (var channel in channels)
            {
                var camera = new CameraDeviceDefinition
                {
                    DeviceId = channel.Id,
                    DisplayName = channel.Name,
                    Streams = new List<StreamDefinition>()
                };

                camera.Streams.Add(new StreamDefinition
                {
                    ReferenceId = "main",
                    DisplayName = "Main Stream",
                    RemotePlaybackSupport = true
                });

                devices.Add(camera);
            }

            return devices;
        }

        /// <summary>
        /// Returns general product information for the connected NVR. Best-effort defaults since
        /// the NVR embarqué API does not (yet) expose a dedicated endpoint for this.
        /// </summary>
        protected override ProductInformation FetchProductInformation()
        {
            return new ProductInformation
            {
                ProductId = nvrpluginDriverConstants.SupportedProductId,
                ProductName = nvrpluginDriverConstants.SupportedProductName,
                HardwareName = nvrpluginDriverConstants.SupportedProductName,
                FirmwareVersion = "Unknown"
            };
        }
    }
}
