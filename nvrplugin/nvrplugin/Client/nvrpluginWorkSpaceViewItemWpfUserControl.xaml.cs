using System;
using System.Collections.Generic;
using System.Windows;
using VideoOS.Platform;
using VideoOS.Platform.Client;

namespace nvrplugin.Client
{
    /// <summary>
    /// Interaction logic for nvrpluginWorkSpaceViewItemWpfUserControl.xaml
    /// </summary>
    public partial class nvrpluginWorkSpaceViewItemWpfUserControl : ViewItemWpfUserControl
    {
        private class NvrDeviceRow
        {
            public string Name { get; set; }
            public string IPAddress { get; set; }
            public string Port { get; set; }
            public string ChannelCount { get; set; }
            public string Status { get; set; }
        }

        public nvrpluginWorkSpaceViewItemWpfUserControl()
        {
            InitializeComponent();
        }

        public override void Init()
        {
            RefreshDevices();
        }

        public override void Close()
        {
        }

        private void buttonRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshDevices();
        }

        private void RefreshDevices()
        {
            var nvrItems = Configuration.Instance.GetItemConfigurations(
                nvrpluginDefinition.nvrpluginPluginId, null, nvrpluginDefinition.nvrpluginKind);

            var rows = new List<NvrDeviceRow>();

            if (nvrItems != null)
            {
                foreach (Item item in nvrItems)
                {
                    string ip = item.Properties.ContainsKey("IPAddress") ? item.Properties["IPAddress"] : "";
                    string port = item.Properties.ContainsKey("Port") ? item.Properties["Port"] : "";
                    string channelCount = item.Properties.ContainsKey("ChannelCount") ? item.Properties["ChannelCount"] : "";
                    string status = string.IsNullOrEmpty(ip) ? "Not configured" : "Configured";

                    rows.Add(new NvrDeviceRow
                    {
                        Name = item.Name,
                        IPAddress = ip,
                        Port = port,
                        ChannelCount = channelCount,
                        Status = status
                    });
                }
            }

            dataGridDevices.ItemsSource = rows;
            textSummary.Text = rows.Count > 0
                ? string.Format("{0} NVR device(s) configured", rows.Count)
                : "No NVR configured - add one in Management Client";
        }

        /// <summary>
        /// Do not show the sliding toolbar!
        /// </summary>
        public override bool ShowToolbar
        {
            get { return false; }
        }

        private void ViewItemWpfUserControl_ClickEvent(object sender, EventArgs e)
        {
            FireClickEvent();
        }

        private void ViewItemWpfUserControl_DoubleClickEvent(object sender, EventArgs e)
        {
            FireDoubleClickEvent();
        }
    }
}
