using System;
using System.Windows.Forms;
using VideoOS.Platform;
using VideoOS.Platform.Admin;
using VideoOS.Platform.UI;

namespace nvrplugin.Admin
{
    /// <summary>
    /// This UserControl only contains a configuration of the Name for the Item.
    /// The methods and properties are used by the ItemManager, and can be changed as you see fit.
    /// </summary>
    public partial class nvrpluginUserControl : UserControl
    {
        internal event EventHandler ConfigurationChangedByUser;


        public nvrpluginUserControl()
        {
            InitializeComponent();
        }

        internal String DisplayName
        {
            get { return textBoxName.Text; }
            set { textBoxName.Text = value; }
        }

        internal String IPAddress
        {
            get { return textBoxIP.Text; }
            set { textBoxIP.Text = value; }
        }

        internal String Port
        {
            get { return textBoxPort.Text; }
            set { textBoxPort.Text = value; }
        }

        internal String Username
        {
            get { return textBoxUsername.Text; }
            set { textBoxUsername.Text = value; }
        }

        internal String Password
        {
            get { return textBoxPassword.Text; }
            set { textBoxPassword.Text = value; }
        }

        internal String ChannelCount
        {
            get { return textBoxChannels.Text; }
            set { textBoxChannels.Text = value; }
        }

        internal String RtspUrlPattern
        {
            get { return textBoxRtspUrl.Text; }
            set { textBoxRtspUrl.Text = value; }
        }

        internal String HttpApiBaseUrl
        {
            get { return textBoxHttpUrl.Text; }
            set { textBoxHttpUrl.Text = value; }
        }

        /// <summary>
        /// Ensure that all user entries will call this method to enable the Save button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        internal void OnUserChange(object sender, EventArgs e)
        {
            if (ConfigurationChangedByUser != null)
                ConfigurationChangedByUser(this, new EventArgs());
        }

        internal void FillContent(Item item)
        {
            textBoxName.Text = item.Name;
            textBoxIP.Text = item.Properties.ContainsKey("IPAddress") ? item.Properties["IPAddress"] : "";
            textBoxPort.Text = item.Properties.ContainsKey("Port") ? item.Properties["Port"] : "80";
            textBoxUsername.Text = item.Properties.ContainsKey("Username") ? item.Properties["Username"] : "admin";
            textBoxPassword.Text = item.Properties.ContainsKey("Password") ? item.Properties["Password"] : "";
            textBoxChannels.Text = item.Properties.ContainsKey("ChannelCount") ? item.Properties["ChannelCount"] : "1";
            textBoxRtspUrl.Text = item.Properties.ContainsKey("RtspUrlPattern") ? item.Properties["RtspUrlPattern"] : "rtsp://{IP}:{Port}/stream/{CHANNEL}";
            textBoxHttpUrl.Text = item.Properties.ContainsKey("HttpApiBaseUrl") ? item.Properties["HttpApiBaseUrl"] : "http://{IP}:{Port}/api";
        }

        internal void UpdateItem(Item item)
        {
            item.Name = DisplayName;
            item.Properties["IPAddress"] = IPAddress;
            item.Properties["Port"] = Port;
            item.Properties["Username"] = Username;
            item.Properties["Password"] = Password;
            item.Properties["ChannelCount"] = ChannelCount;
            item.Properties["RtspUrlPattern"] = RtspUrlPattern;
            item.Properties["HttpApiBaseUrl"] = HttpApiBaseUrl;
        }

        internal void ClearContent()
        {
            textBoxName.Text = "";
            textBoxIP.Text = "";
            textBoxPort.Text = "80";
            textBoxUsername.Text = "admin";
            textBoxPassword.Text = "";
            textBoxChannels.Text = "1";
            textBoxRtspUrl.Text = "rtsp://{IP}:{Port}/stream/{CHANNEL}";
            textBoxHttpUrl.Text = "http://{IP}:{Port}/api";
        }

    }
}
