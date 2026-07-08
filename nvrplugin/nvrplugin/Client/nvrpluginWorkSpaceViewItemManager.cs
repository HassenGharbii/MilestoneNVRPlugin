using VideoOS.Platform.Client;

namespace nvrplugin.Client
{
    public class nvrpluginWorkSpaceViewItemManager : ViewItemManager
    {
        public nvrpluginWorkSpaceViewItemManager() : base("nvrpluginWorkSpaceViewItemManager")
        {
        }

        public override ViewItemWpfUserControl GenerateViewItemWpfUserControl()
        {
            return new nvrpluginWorkSpaceViewItemWpfUserControl();
        }
    }
}
