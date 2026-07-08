using System;
using System.Collections.Generic;
using System.Windows;
using VideoOS.Platform;
using VideoOS.Platform.Client;
using VideoOS.Platform.Messaging;

namespace nvrplugin.Client
{
    public partial class nvrpluginSidePanelWpfUserControl : SidePanelWpfUserControl
    {
        private List<object> _messageRegistrationObjects = new List<object>();

        public nvrpluginSidePanelWpfUserControl()
        {
            InitializeComponent();
        }

        public override void Init()
        {
            _messageRegistrationObjects.Add(EnvironmentManager.Instance.RegisterReceiver(
                new MessageReceiver(NVRConnectionStatusChangedReceiver),
                new MessageIdFilter("NVR.ConnectionStatusChanged")));

            _messageRegistrationObjects.Add(EnvironmentManager.Instance.RegisterReceiver(
                new MessageReceiver(NVRStreamStartedReceiver),
                new MessageIdFilter("NVR.StreamStarted")));

            _messageRegistrationObjects.Add(EnvironmentManager.Instance.RegisterReceiver(
                new MessageReceiver(NVRStreamStoppedReceiver),
                new MessageIdFilter("NVR.StreamStopped")));

            _messageRegistrationObjects.Add(EnvironmentManager.Instance.RegisterReceiver(
                new MessageReceiver(NVRPlaybackSessionReceiver),
                new MessageIdFilter("NVR.PlaybackSessionOpened")));

            _messageRegistrationObjects.Add(EnvironmentManager.Instance.RegisterReceiver(
                new MessageReceiver(NVRPlaybackSessionReceiver),
                new MessageIdFilter("NVR.PlaybackSessionClosed")));

            _messageRegistrationObjects.Add(EnvironmentManager.Instance.RegisterReceiver(
                new MessageReceiver(WorkSpaceChangedReceiver),
                new MessageIdFilter(MessageId.SmartClient.ShownWorkSpaceChangedIndication)));

            UpdateStatus();
        }

        public override void Close()
        {
            foreach (object messageRegistrationObject in _messageRegistrationObjects)
            {
                EnvironmentManager.Instance.UnRegisterReceiver(messageRegistrationObject);
            }
            _messageRegistrationObjects.Clear();
        }

        private object NVRConnectionStatusChangedReceiver(Message message, FQID sender, FQID related)
        {
            UpdateStatus();
            return null;
        }

        private object NVRStreamStartedReceiver(Message message, FQID sender, FQID related)
        {
            UpdateStatus();
            return null;
        }

        private object NVRStreamStoppedReceiver(Message message, FQID sender, FQID related)
        {
            UpdateStatus();
            return null;
        }

        private object NVRPlaybackSessionReceiver(Message message, FQID sender, FQID related)
        {
            UpdateStatus();
            return null;
        }

        private object WorkSpaceChangedReceiver(Message message, FQID sender, FQID related)
        {
            UpdateStatus();
            return null;
        }

        private void UpdateStatus()
        {
            var nvrItems = Configuration.Instance.GetItemConfigurations(
                nvrpluginDefinition.nvrpluginPluginId, null, nvrpluginDefinition.nvrpluginKind);

            if (nvrItems == null || nvrItems.Count == 0)
            {
                textStatus.Text = "No NVR configured";
                textActiveStreams.Text = "0";
                return;
            }

            int connectedCount = 0;
            foreach (Item item in nvrItems)
            {
                if (item.Properties.ContainsKey("IPAddress") && !string.IsNullOrEmpty(item.Properties["IPAddress"]))
                {
                    connectedCount++;
                }
            }

            textStatus.Text = connectedCount > 0 ? "Connected (" + connectedCount + " NVR)" : "Disconnected";
            textActiveStreams.Text = connectedCount.ToString();

            if (EnvironmentManager.Instance.EnvironmentType == EnvironmentType.SmartClient)
            {
                textMode.Text = "Live / Playback";
            }
            else
            {
                textMode.Text = EnvironmentManager.Instance.EnvironmentType.ToString();
            }
        }

        private void buttonRefresh_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus();
        }

        private void buttonMax_Click(object sender, RoutedEventArgs e)
        {
            EnvironmentManager.Instance.SendMessage(
                new Message(MessageId.SmartClient.ViewItemControlCommand)
                { Data = ViewItemControlCommandData.MaximizeSelectedViewItem });
        }

        private void buttonMin_Click(object sender, RoutedEventArgs e)
        {
            EnvironmentManager.Instance.SendMessage(
                new Message(MessageId.SmartClient.ViewItemControlCommand)
                { Data = ViewItemControlCommandData.RestoreSelectedViewItem });
        }
    }
}
