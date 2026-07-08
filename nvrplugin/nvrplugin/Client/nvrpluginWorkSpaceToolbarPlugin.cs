using System;
using System.Collections.Generic;
using VideoOS.Platform;
using VideoOS.Platform.Client;

namespace nvrplugin.Client
{
    internal class nvrpluginWorkSpaceToolbarPluginInstance : WorkSpaceToolbarPluginInstance
    {
        private Item _window;

        public nvrpluginWorkSpaceToolbarPluginInstance()
        {
        }

        public override void Init(Item window)
        {
            _window = window;

            Title = "NVR";
        }

        public override void Activate()
        {
            // Here you should put whatever action that should be executed when the toolbar button is pressed
        }

        public override void Close()
        {
        }

    }

    internal class nvrpluginWorkSpaceToolbarPlugin : WorkSpaceToolbarPlugin
    {
        public nvrpluginWorkSpaceToolbarPlugin()
        {
        }

        public override Guid Id
        {
            get { return nvrpluginDefinition.nvrpluginWorkSpaceToolbarPluginId; }
        }

        public override string Name
        {
            get { return "NVR"; }
        }

        public override void Init()
        {
            WorkSpaceToolbarPlaceDefinition.WorkSpaceIds = new List<Guid>() { ClientControl.LiveBuildInWorkSpaceId, ClientControl.PlaybackBuildInWorkSpaceId, nvrpluginDefinition.nvrpluginWorkSpacePluginId };
            WorkSpaceToolbarPlaceDefinition.WorkSpaceStates = new List<WorkSpaceState>() { WorkSpaceState.Normal };
        }

        public override void Close()
        {
        }

        public override WorkSpaceToolbarPluginInstance GenerateWorkSpaceToolbarPluginInstance()
        {
            return new nvrpluginWorkSpaceToolbarPluginInstance();
        }
    }
}
