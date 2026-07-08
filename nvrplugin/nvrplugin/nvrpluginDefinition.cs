using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using nvrplugin.Admin;
using nvrplugin.Background;
using nvrplugin.Client;
using VideoOS.Platform;
using VideoOS.Platform.Admin;
using VideoOS.Platform.Background;
using VideoOS.Platform.Client;
using VideoOS.Platform.UI.Controls;

namespace nvrplugin
{
    /// <summary>
    /// The PluginDefinition is the ‘entry’ point to any plugin.  
    /// This is the starting point for any plugin development and the class MUST be available for a plugin to be loaded.  
    /// Several PluginDefinitions are allowed to be available within one DLL.
    /// Here the references to all other plugin known objects and classes are defined.
    /// The class is an abstract class where all implemented methods and properties need to be declared with override.
    /// The class is constructed when the environment is loading the DLL.
    /// </summary>
    public class nvrpluginDefinition : PluginDefinition
    {
        private static readonly Image _treeNodeImage;
        private static readonly VideoOSIconSourceBase _pluginIcon;
        private static readonly Image _topTreeNodeImage;

        internal static readonly Uri DummyImagePackUri;

        internal static Guid nvrpluginPluginId = new Guid("96c5598e-a1fa-4a6f-b87d-c112ce1500aa");
        internal static Guid nvrpluginKind = new Guid("50b7ec30-00f3-499a-9c87-12c84d98ae48");
        internal static Guid nvrpluginSidePanel = new Guid("a70149db-034c-48d3-93b3-4d6404c51b51");
        internal static Guid nvrpluginViewItemPlugin = new Guid("70025605-ff00-4a41-9b9f-f4eeb4764145");
        internal static Guid nvrpluginSettingsPanel = new Guid("b38c77bb-0e1b-44b5-ab15-8d11f6594299");
        internal static Guid nvrpluginBackgroundPlugin = new Guid("d9c8d310-262a-4d15-be08-47c0790e2d72");
        internal static Guid nvrpluginWorkSpacePluginId = new Guid("82cac01f-847d-4904-a7de-2ebbbe5670c8");
        internal static Guid nvrpluginWorkSpaceViewItemPluginId = new Guid("da97b264-aea5-4852-acc5-0baa36577c77");
        internal static Guid nvrpluginTabPluginId = new Guid("be4eaa40-a991-4fdc-80e1-ecf13808c17c");
        internal static Guid nvrpluginViewLayoutId = new Guid("de23110d-6d81-44a3-bd4a-965eb8d5d1b7");
        // IMPORTANT! Due to shortcoming in Visual Studio template the below cannot be automatically replaced with proper unique GUIDs, so you will have to do it yourself
        internal static Guid nvrpluginWorkSpaceToolbarPluginId = new Guid("7a1b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d");
        internal static Guid nvrpluginViewItemToolbarPluginId = new Guid("8b2c4d5e-6f7a-4b8c-9d0e-1f2a3b4c5d6e");
        internal static Guid nvrpluginToolsOptionDialogPluginId = new Guid("9c3d5e6f-7a8b-4c9d-0e1f-2a3b4c5d6e7f");
        internal static Guid nvrpluginClientActionId = new Guid("ad4e6f7a-8b9c-4d0e-1f2a-3b4c5d6e7f80");
        internal static Guid nvrpluginClientActionGroupId = new Guid("be5f7a8b-9c0d-4e1f-2a3b-4c5d6e7f8091");

        #region Private fields

        private UserControl _treeNodeInofUserControl;

        //
        // Note that all the plugin are constructed during application start, and the constructors
        // should only contain code that references their own dll, e.g. resource load.

        private List<BackgroundPlugin> _backgroundPlugins = new List<BackgroundPlugin>();
        private Collection<SettingsPanelPlugin> _settingsPanelPlugins = new Collection<SettingsPanelPlugin>();
        private List<ViewItemPlugin> _viewItemPlugins = new List<ViewItemPlugin>();
        private List<ItemNode> _itemNodes = new List<ItemNode>();
        private List<SidePanelPlugin> _sidePanelPlugins = new List<SidePanelPlugin>();
        private List<String> _messageIdStrings = new List<string>();
        private List<SecurityAction> _securityActions = new List<SecurityAction>
        {
            new SecurityAction("GENERIC_READ", "View NVR Devices"),
            new SecurityAction("GENERIC_WRITE", "Manage NVR Devices")
        };
        private List<WorkSpacePlugin> _workSpacePlugins = new List<WorkSpacePlugin>();
        private List<TabPlugin> _tabPlugins = new List<TabPlugin>();
        private List<ViewItemToolbarPlugin> _viewItemToolbarPlugins = new List<ViewItemToolbarPlugin>();
        private List<WorkSpaceToolbarPlugin> _workSpaceToolbarPlugins = new List<WorkSpaceToolbarPlugin>();
        private List<ViewLayout> _viewLayouts = new List<ViewLayout> { new nvrpluginViewLayout() };
        private List<ToolsOptionsDialogPlugin> _toolsOptionsDialogPlugins = new List<ToolsOptionsDialogPlugin>();
        private List<ClientActionGroup> _clientActionGroups = new List<ClientActionGroup>();

        #endregion

        #region Initialization

        /// <summary>
        /// Load resources 
        /// </summary>
        static nvrpluginDefinition()
        {
            _topTreeNodeImage = Properties.Resources.Server;
            DummyImagePackUri = new Uri(string.Format($"pack://application:,,,/{Assembly.GetExecutingAssembly().GetName().Name};component/Resources/DummyItem.png"));
            _pluginIcon = new VideoOSIconUriSource() { Uri = DummyImagePackUri };
            _treeNodeImage = ResourceToImage(DummyImagePackUri);
        }

        /// <summary>
        /// WPF requires resources to be stored with Build Action=Resource, which unfortunately cannot easily be read for WinForms controls, so we use this small
        /// utility method
        /// </summary>
        /// <param name="imageUri">Pack URI pointing to the image <seealso cref="https://learn.microsoft.com/en-us/dotnet/desktop/wpf/app-development/pack-uris-in-wpf"/></param>
        /// <returns></returns>
        private static Image ResourceToImage(Uri imageUri)
        {
            var bitmapImage = new BitmapImage(imageUri);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmapImage));
            using (var stream = new MemoryStream())
            {
                encoder.Save(stream);
                stream.Flush();
                return new Bitmap(stream);
            }
        }

        /// <summary>
        /// Get the icon for the plugin in WPF format
        /// </summary>
        internal static VideoOSIconSourceBase PluginIcon => _pluginIcon;

        /// <summary>
        /// Get the icon for the plugin in WinForms format
        /// </summary>
        internal static Image TreeNodeImage => _treeNodeImage;

        #endregion

        /// <summary>
        /// This method is called when the environment is up and running.
        /// Registration of Messages via RegisterReceiver can be done at this point.
        /// </summary>
        public override void Init()
        {
            // Populate all relevant lists with your plugins etc.
            var nvrItemNode = new ItemNode(nvrpluginKind, Guid.Empty,
                                         "NVR Device", _treeNodeImage,
                                         "NVR Devices", _treeNodeImage,
                                         Category.Text, true,
                                         ItemsAllowed.Many,
                                         new nvrpluginItemManager(nvrpluginKind),
                                         null
                                         );
            nvrItemNode.SecurityActions = new List<SecurityAction>
            {
                new SecurityAction("GENERIC_READ", "View NVR Device"),
                new SecurityAction("GENERIC_WRITE", "Manage NVR Device")
            };
            _itemNodes.Add(nvrItemNode);
            if (EnvironmentManager.Instance.EnvironmentType == EnvironmentType.SmartClient)
            {
                _workSpacePlugins.Add(new nvrpluginWorkSpacePlugin());
                _sidePanelPlugins.Add(new nvrpluginSidePanelPlugin());
                _viewItemPlugins.Add(new nvrpluginViewItemPlugin());
                _viewItemPlugins.Add(new nvrpluginWorkSpaceViewItemPlugin());
                _viewItemToolbarPlugins.Add(new nvrpluginViewItemToolbarPlugin());
                _workSpaceToolbarPlugins.Add(new nvrpluginWorkSpaceToolbarPlugin());
                _settingsPanelPlugins.Add(new nvrpluginSettingsPanelPlugin());

                ClientActionGroup clientActionGroup = new ClientActionGroup(nvrpluginClientActionGroupId, "NVR Actions", nvrpluginDefinition.PluginIcon);
                clientActionGroup.Actions.Add(new nvrpluginClientAction());
                _clientActionGroups.Add(clientActionGroup);
            }
            if (EnvironmentManager.Instance.EnvironmentType == EnvironmentType.Administration)
            {
                _tabPlugins.Add(new nvrpluginTabPlugin());
                _toolsOptionsDialogPlugins.Add(new nvrpluginToolsOptionDialogPlugin());
            }

            _backgroundPlugins.Add(new nvrpluginBackgroundPlugin());

            _messageIdStrings.Add("NVR.ConnectionStatusChanged");
            _messageIdStrings.Add("NVR.StreamStarted");
            _messageIdStrings.Add("NVR.StreamStopped");
            _messageIdStrings.Add("NVR.PlaybackSessionOpened");
            _messageIdStrings.Add("NVR.PlaybackSessionClosed");
        }

        /// <summary>
        /// The main application is about to be in an undetermined state, either logging off or exiting.
        /// You can release resources at this point, it should match what you acquired during Init, so additional call to Init() will work.
        /// </summary>
        public override void Close()
        {
            _itemNodes.Clear();
            _sidePanelPlugins.Clear();
            _viewItemPlugins.Clear();
            _settingsPanelPlugins.Clear();
            _backgroundPlugins.Clear();
            _workSpacePlugins.Clear();
            _tabPlugins.Clear();
            _viewItemToolbarPlugins.Clear();
            _workSpaceToolbarPlugins.Clear();
            _toolsOptionsDialogPlugins.Clear();
            _clientActionGroups.Clear();
        }

        /// <summary>
        /// Return any new messages that this plugin can use in SendMessage or PostMessage,
        /// or has a Receiver set up to listen for.
        /// The suggested format is: "YourCompany.Area.MessageId"
        /// </summary>
        public override List<string> PluginDefinedMessageIds
        {
            get
            {
                return _messageIdStrings;
            }
        }

        /// <summary>
        /// If authorization is to be used, add the SecurityActions the entire plugin 
        /// would like to be available.  E.g. Application level authorization.
        /// </summary>
        public override List<SecurityAction> SecurityActions
        {
            get
            {
                return _securityActions;
            }
            set
            {
            }
        }

        #region Identification Properties

        /// <summary>
        /// Gets the unique id identifying this plugin component
        /// </summary>
        public override Guid Id
        {
            get
            {
                return nvrpluginPluginId;
            }
        }

        /// <summary>
        /// This Guid can be defined on several different IPluginDefinitions with the same value,
        /// and will result in a combination of this top level ProductNode for several plugins.
        /// Set to Guid.Empty if no sharing is enabled.
        /// </summary>
        public override Guid SharedNodeId
        {
            get
            {
                return Guid.Empty;
            }
        }

        /// <summary>
        /// Define name of top level Tree node - e.g. A product name
        /// </summary>
        public override string Name
        {
            get { return "NVR Embarqué"; }
        }

        /// <summary>
        /// Your company name
        /// </summary>
        public override string Manufacturer
        {
            get
            {
                return "MilestoneDev";
            }
        }

        /// <summary>
        /// Version of this plugin.
        /// </summary>
        public override string VersionString
        {
            get
            {
                return "1.0.0.0";
            }
        }

        /// <summary>
        /// Icon to be used on top level - e.g. a product or company logo
        /// </summary>
        public override System.Drawing.Image Icon
        {
            get { return _topTreeNodeImage; }
        }

        #endregion

        #region Administration properties

        /// <summary>
        /// A list of server side configuration items in the administrator
        /// </summary>
        public override List<ItemNode> ItemNodes
        {
            get { return _itemNodes; }
        }

        /// <summary>
        /// An extension plug-in running in the Administrator to add a tab for built-in devices and hardware.
        /// </summary>
        public override ICollection<TabPlugin> TabPlugins
        {
            get { return _tabPlugins; }
        }

        /// <summary>
        /// An extension plug-in running in the Administrator to add more tabs to the Tools-Options dialog.
        /// </summary>
        public override List<ToolsOptionsDialogPlugin> ToolsOptionsDialogPlugins
        {
            get { return _toolsOptionsDialogPlugins; }
        }

        /// <summary>
        /// A user control to display when the administrator clicks on the top TreeNode
        /// </summary>
        public override UserControl GenerateUserControl()
        {
            _treeNodeInofUserControl = new HelpPage();
            return _treeNodeInofUserControl;
        }

        /// <summary>
        /// This property can be set to true, to be able to display your own help UserControl on the entire panel.
        /// When this is false - a standard top and left side is added by the system.
        /// </summary>
        public override bool UserControlFillEntirePanel
        {
            get { return false; }
        }
        #endregion

        #region Client related methods and properties

        /// <summary>
        /// A list of Client side definitions for Smart Client
        /// </summary>
        public override List<ViewItemPlugin> ViewItemPlugins
        {
            get { return _viewItemPlugins; }
        }

        /// <summary>
        /// An extension plug-in running in the Smart Client to add more choices on the Settings panel.
        /// Supported from Smart Client 2017 R1. For older versions use OptionsDialogPlugins instead.
        /// </summary>
        public override Collection<SettingsPanelPlugin> SettingsPanelPlugins
        {
            get { return _settingsPanelPlugins; }
        }

        /// <summary> 
        /// An extension plugin to add to the side panel of the Smart Client.
        /// </summary>
        public override List<SidePanelPlugin> SidePanelPlugins
        {
            get { return _sidePanelPlugins; }
        }

        /// <summary>
        /// Return the workspace plugins
        /// </summary>
        public override List<WorkSpacePlugin> WorkSpacePlugins
        {
            get { return _workSpacePlugins; }
        }

        /// <summary> 
        /// An extension plug-in to add to the view item toolbar in the Smart Client.
        /// </summary>
        public override List<ViewItemToolbarPlugin> ViewItemToolbarPlugins
        {
            get { return _viewItemToolbarPlugins; }
        }

        /// <summary> 
        /// An extension plug-in to add to the work space toolbar in the Smart Client.
        /// </summary>
        public override List<WorkSpaceToolbarPlugin> WorkSpaceToolbarPlugins
        {
            get { return _workSpaceToolbarPlugins; }
        }

        /// <summary>
        /// An extension plug-in running in the Smart Client to provide extra view layouts.
        /// </summary>
        public override List<ViewLayout> ViewLayouts
        {
            get { return _viewLayouts; }
        }

        /// <summary>
        /// An extension plug-in running in the Smart Client to provide actions that can be activated by the operator.
        /// </summary>
        public override List<ClientActionGroup> ClientActionGroups
        {
            get { return _clientActionGroups; }
        }

        #endregion


        /// <summary>
        /// Create and returns the background task.
        /// </summary>
        public override List<BackgroundPlugin> BackgroundPlugins
        {
            get { return _backgroundPlugins; }
        }

    }
}
