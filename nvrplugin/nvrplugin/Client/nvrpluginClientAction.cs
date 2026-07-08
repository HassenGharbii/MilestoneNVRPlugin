using System;
using System.Windows;
using System.Windows.Media.Imaging;
using VideoOS.Platform.Client;
using VideoOS.Platform.UI.Controls;

namespace nvrplugin.Client
{
    public class nvrpluginClientAction : ClientAction
    {
        public override Guid Id
        {
            get => nvrpluginDefinition.nvrpluginClientActionId;
        }

        public override string Name
        {
            get => "NVR Action";
        }

        public override VideoOSIconSourceBase Icon
        {
            get => nvrpluginDefinition.PluginIcon;
        }

        public override void Init()
        {
        }

        public override void Close()
        {
        }

        public override void Activated()
        {
            MessageBox.Show("NVR Action activated.");
        }
    }
}