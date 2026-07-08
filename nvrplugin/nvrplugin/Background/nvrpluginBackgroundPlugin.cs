using System;
using System.Collections.Generic;
using System.Threading;
using System.Xml;
using VideoOS.Platform;
using VideoOS.Platform.Background;
using VideoOS.Platform.Client;
using VideoOS.Platform.Messaging;

namespace nvrplugin.Background
{
    /// <summary>
    /// A background plugin will be started during application start and be running until the user logs off or application terminates.<br/>
    /// The Environment will call the methods Init() and Close() when the user login and logout, 
    /// so the background task can flush any cached information.<br/>
    /// The base class implementation of the LoadProperties can get a set of configuration, 
    /// e.g. the configuration saved by the Options Dialog in the Smart Client or a configuration set saved in one of the administrators.  
    /// Identification of which configuration to get is done via the GUID.<br/>
    /// The SaveProperties method can be used if updating of configuration is relevant.
    /// <br/>
    /// The configuration is stored on the server the application is logged into, and should be refreshed when the ApplicationLoggedOn method is called.
    /// Configuration can be user private or shared with all users.<br/>
    /// <br/>
    /// This plugin could be listening to the Message with MessageId == Server.ConfigurationChangedIndication to when when to reload its configuration.  
    /// This event is send by the environment within 60 second after the administrator has changed the configuration.
    /// </summary>
    public class nvrpluginBackgroundPlugin : BackgroundPlugin
    {
        private bool _stop = false;
        private Thread _thread;
        private List<object> _messageRegistrationObjects = new List<object>();

        /// <summary>
        /// Gets the unique id identifying this plugin component
        /// </summary>
        public override Guid Id
        {
            get { return nvrpluginDefinition.nvrpluginBackgroundPlugin; }
        }

        /// <summary>
        /// The name of this background plugin
        /// </summary>
        public override String Name
        {
            get { return "NVR Embarqué BackgroundPlugin"; }
        }

        /// <summary>
        /// Called by the Environment when the user has logged in.
        /// </summary>
        public override void Init()
        {
            _stop = false;
            _thread = new Thread(new ThreadStart(Run));
            _thread.Name = "NVR Background Thread";
            _thread.Start();

            _messageRegistrationObjects.Add(EnvironmentManager.Instance.RegisterReceiver(
                new MessageReceiver(NVRCommandReceiver),
                new MessageIdFilter("NVR.Command")));
        }

        /// <summary>
        /// Called by the Environment when the user log's out.
        /// You should close all remote sessions and flush cache information, as the
        /// user might logon to another server next time.
        /// </summary>
        public override void Close()
        {
            _stop = true;

            foreach (object messageRegistrationObject in _messageRegistrationObjects)
            {
                EnvironmentManager.Instance.UnRegisterReceiver(messageRegistrationObject);
            }
            _messageRegistrationObjects.Clear();
        }

        /// <summary>
        /// Define in what Environments the current background task should be started.
        /// </summary>
        public override List<EnvironmentType> TargetEnvironments
        {
            get { return new List<EnvironmentType>() { EnvironmentType.Service }; } // Default will run in the Event Server
        }


        private object NVRCommandReceiver(Message message, FQID sender, FQID related)
        {
            return null;
        }

        /// <summary>
        /// The main thread loop - periodically checks NVR device health and broadcasts status.
        /// </summary>
        private void Run()
        {
            EnvironmentManager.Instance.Log(false, "NVR background thread", "Now starting...", null);
            while (!_stop)
            {
                try
                {
                    var nvrItems = Configuration.Instance.GetItemConfigurations(
                        nvrpluginDefinition.nvrpluginPluginId, null, nvrpluginDefinition.nvrpluginKind);

                    if (nvrItems != null)
                    {
                        foreach (Item item in nvrItems)
                        {
                            bool isReachable = false;

                            if (item.Properties.ContainsKey("IPAddress") && !string.IsNullOrEmpty(item.Properties["IPAddress"]))
                            {
                                string ip = item.Properties["IPAddress"];
                                string port = item.Properties.ContainsKey("Port") ? item.Properties["Port"] : "80";

                                try
                                {
                                    using (var tcpClient = new System.Net.Sockets.TcpClient())
                                    {
                                        var result = tcpClient.BeginConnect(ip, int.Parse(port), null, null);
                                        bool connected = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(3));
                                        if (connected && tcpClient.Connected)
                                        {
                                            isReachable = true;
                                        }
                                        tcpClient.Close();
                                    }
                                }
                                catch
                                {
                                    isReachable = false;
                                }
                            }

                            EnvironmentManager.Instance.SendMessage(new Message("NVR.ConnectionStatusChanged")
                            {
                                Data = new { DeviceId = item.FQID.ObjectId, IsReachable = isReachable }
                            });
                        }
                    }
                }
                catch
                {
                }

                Thread.Sleep(30000);
            }
            EnvironmentManager.Instance.Log(false, "NVR background thread", "Now stopping...", null);
            _thread = null;
        }
    }
}
