using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace nvrplugin.Admin
{
    /// <summary>
    /// This control should contain the fields required for generating a valid Item.
    /// The template only has a Name field, but other fields should be added as required.
    /// 
    /// This dialog will be opened in a new form when user is selecting "New... " on the context menu in the administrator.
    /// When user presses "OK" the ItemManager.ValidateAddUserControl is called for validation, and if correct,
    /// the ItemManager.CreateItem is called with this class as the 3rd parameter.
    /// </summary>
    public partial class nvrpluginAddUserControl : UserControl
    {
        public nvrpluginAddUserControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// The name entered by the user
        /// </summary>
        public string ItemName
        {
            set { textBoxName.Text = value; }
            get { return textBoxName.Text; }
        }

        public string IPAddress
        {
            get { return textBoxIP.Text; }
            set { textBoxIP.Text = value; }
        }

        public string Port
        {
            get { return textBoxPort.Text; }
            set { textBoxPort.Text = value; }
        }

        public string Username
        {
            get { return textBoxUsername.Text; }
            set { textBoxUsername.Text = value; }
        }

        public string Password
        {
            get { return textBoxPassword.Text; }
            set { textBoxPassword.Text = value; }
        }

        public string ChannelCount
        {
            get { return textBoxChannels.Text; }
            set { textBoxChannels.Text = value; }
        }
    }
}
