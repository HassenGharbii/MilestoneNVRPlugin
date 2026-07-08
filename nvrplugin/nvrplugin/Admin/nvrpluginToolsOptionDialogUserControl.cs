using VideoOS.Platform.Admin;

namespace nvrplugin.Admin
{
    public partial class nvrpluginToolsOptionDialogUserControl : ToolsOptionsDialogUserControl
    {
        public nvrpluginToolsOptionDialogUserControl()
        {
            InitializeComponent();
        }

        public override void Init()
        {
        }

        public override void Close()
        {
        }

        public string MyPropValue
        {
            set { textBoxPropValue.Text = value ?? ""; }
            get { return textBoxPropValue.Text; }
        }
    }
}
