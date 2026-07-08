using System;
using System.Collections.Generic;
using System.Security;
using VideoOS.Platform.DriverFramework;
using VideoOS.Platform.DriverFramework.Data.Settings;
using VideoOS.Platform.DriverFramework.Definitions;

namespace nvrplugin.Driver
{
    /// <summary>
    /// Container is abstract - a minimal concrete subclass is required so
    /// nvrpluginDriverDefinition.CreateContainer can instantiate one. Its protected
    /// constructor is only reachable through a derived class such as this one.
    /// </summary>
    internal class nvrpluginContainer : Container
    {
        public nvrpluginContainer(DriverDefinition definition) : base(definition)
        {
        }
    }

    /// <summary>
    /// Entry point for the NVR Embarqué MIP Driver Framework driver.
    /// Loaded by the Recording Server (in a dedicated DriverFramework process) via the
    /// accompanying nvrplugin.driver.def file.
    /// </summary>
    public class nvrpluginDriverDefinition : DriverDefinition
    {
        protected override DriverInfo CreateDriverInfo()
        {
            var supportedProducts = new List<ProductDefinition>
            {
                new ProductDefinition
                {
                    Id = nvrpluginDriverConstants.SupportedProductId,
                    Name = nvrpluginDriverConstants.SupportedProductName
                }
            };

            var driverInfo = new DriverInfo(
                nvrpluginDriverConstants.DriverId,
                nvrpluginDriverConstants.DriverName,
                nvrpluginDriverConstants.DriverGroupName,
                nvrpluginDriverConstants.DriverVersion,
                supportedProducts);

            return driverInfo;
        }

        protected override Container CreateContainer(Uri uri, string userName, SecureString password,
            ICollection<HardwareSetting> hardwareSettings)
        {
            var container = new nvrpluginContainer(this);

            var connectionManager = new nvrpluginConnectionManager(container);
            container.ConnectionManager = connectionManager;
            container.ConfigurationManager = new nvrpluginConfigurationManager(container);
            container.StreamManager = new nvrpluginStreamManager(container);
            container.PlaybackManager = new nvrpluginPlaybackManager(container);

            connectionManager.Connect(uri, userName, password, hardwareSettings);

            return container;
        }
    }
}
