using System;
using VideoOS.Platform;
using VideoOS.Platform.Admin;

namespace nvrplugin.Admin
{
    public partial class nvrpluginTabUserControl : VideoOS.Platform.Admin.TabUserControl
    {
        private Item _associatedItem;
        private bool _ignoreChanged = false;
        private AssociatedProperties _associatedProperties;

        public nvrpluginTabUserControl(Item item)
        {
            InitializeComponent();

            _associatedItem = item;
            labelItemName.Text = item.Name;
        }

        public override void Init()
        {
            base.Init();
            _ignoreChanged = true;
            textBox1.Text = "";
            textBox2.Text = "";

            _associatedProperties = Configuration.Instance.GetAssociatedProperties(_associatedItem, nvrpluginDefinition.nvrpluginTabPluginId);

            if (_associatedProperties.Properties.ContainsKey("StreamUrl"))
                textBox1.Text = _associatedProperties.Properties["StreamUrl"];

            if (_associatedProperties.Properties.ContainsKey("RecordingPath"))
                textBox2.Text = _associatedProperties.Properties["RecordingPath"];
            _ignoreChanged = false;
        }

        public override void Close()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            base.Close();
        }

        private void OnTextChanged(object sender, EventArgs e)
        {
            if (!_ignoreChanged)
            {
                _associatedProperties.Properties["StreamUrl"] = textBox1.Text;
                _associatedProperties.Properties["RecordingPath"] = textBox2.Text;
                FireConfigurationChanged();
            }
        }
    }
}
