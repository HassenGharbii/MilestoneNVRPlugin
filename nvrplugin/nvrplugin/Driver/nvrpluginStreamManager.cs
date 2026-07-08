using System;
using VideoOS.Platform.DriverFramework;
using VideoOS.Platform.DriverFramework.Data;
using VideoOS.Platform.DriverFramework.Managers;

namespace nvrplugin.Driver
{
    /// <summary>
    /// Holds the state of a single live stream session opened towards the NVR embarqué.
    /// The framework calls <see cref="GetLiveFrame"/> repeatedly while the Smart Client view is open,
    /// and <see cref="Close"/> once when the view is closed / camera changed.
    /// </summary>
    internal class nvrpluginStreamSession : BaseStreamSession
    {
        private readonly string _deviceId;
        private readonly string _rtspUrl;

        public nvrpluginStreamSession(string deviceId, string rtspUrl)
        {
            _deviceId = deviceId;
            _rtspUrl = rtspUrl;
        }

        /// <summary>
        /// TODO: replace with a real RTSP/HTTP client that pulls encoded frames from the NVR at _rtspUrl.
        /// </summary>
        public override bool GetLiveFrame(TimeSpan timeout, out BaseDataHeader header, out byte[] data)
        {
            header = null;
            data = null;
            return false;
        }

        public override void Close()
        {
            // TODO: close the RTSP/HTTP connection opened towards the NVR for this session.
        }
    }

    /// <summary>
    /// Streams live video from an NVR embarqué channel to the Recording Server, on demand.
    /// Deriving from SessionEnabledStreamManager lets the framework track one session per
    /// (deviceId, streamId) pair so CreateStream/DestroyStream map 1:1 to Smart Client view open/close.
    /// [REQUIRED for live video]
    /// </summary>
    public class nvrpluginStreamManager : SessionEnabledStreamManager
    {
        public nvrpluginStreamManager(Container container) : base(container)
        {
        }

        private NvrConnection Connection => ((nvrpluginConnectionManager)Container.ConnectionManager).Connection;

        /// <summary>
        /// Called when a user opens a view containing an NVR camera - starts the flow towards the NVR.
        /// </summary>
        protected override BaseStreamSession CreateSession(string deviceId, Guid streamId, Guid sessionId)
        {
            var rtspUrl = Connection.GetLiveStreamUrl(deviceId);
            return new nvrpluginStreamSession(deviceId, rtspUrl);
        }
    }
}
