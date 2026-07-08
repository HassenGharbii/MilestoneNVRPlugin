using System.Windows;
using System.Windows.Controls;

namespace nvrplugin.Client
{
    public partial class nvrpluginSettingsPanelControl : UserControl
    {
        private readonly nvrpluginSettingsPanelPlugin _plugin;
        private const string _propertyId = "aSettingId";
        public nvrpluginSettingsPanelControl(nvrpluginSettingsPanelPlugin plugin)
        {
            _plugin = plugin;

            InitializeComponent();

            _aSettingTextBox.Text = _plugin.GetProperty(_propertyId);
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _plugin.SetProperty(_propertyId, _aSettingTextBox.Text);
            string errorMessage;
            if (!_plugin.TrySaveChanges(out errorMessage))
            {
                MessageBox.Show(errorMessage);
            }
        }
    }
}
