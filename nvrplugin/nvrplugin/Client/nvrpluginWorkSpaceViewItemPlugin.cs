using System;
using VideoOS.Platform.Client;
using VideoOS.Platform.UI.Controls;

namespace nvrplugin.Client
{
    public class nvrpluginWorkSpaceViewItemPlugin : ViewItemPlugin
    {
        public nvrpluginWorkSpaceViewItemPlugin()
        {
        }

        public override Guid Id
        {
            get { return nvrpluginDefinition.nvrpluginWorkSpaceViewItemPluginId; }
        }

        public override VideoOSIconSourceBase IconSource { get => nvrpluginDefinition.PluginIcon; protected set => base.IconSource = value; }

        public override string Name
        {
            get { return "NVR View Item"; }
        }

        public override bool HideSetupItem
        {
            get
            {
                return false;
            }
        }

        public override ViewItemManager GenerateViewItemManager()
        {
            return new nvrpluginWorkSpaceViewItemManager();
        }

        public override void Init()
        {
        }

        public override void Close()
        {
        }


    }
}
