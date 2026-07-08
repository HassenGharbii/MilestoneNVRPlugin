using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace nvrplugin.Driver
{
    /// <summary>
    /// Represents a single video channel exposed by the NVR embarqué.
    /// </summary>
    public class NvrChannel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    /// <summary>
    /// Describes a recorded segment available on the NVR for a given channel.
    /// </summary>
    public class NvrRecordingSegment
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }

    /// <summary>
    /// A single decoded/encoded video frame retrieved from the NVR (live or playback).
    /// </summary>
    public class NvrFrame
    {
        public byte[] EncodedData { get; set; }
        public string Codec { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsKeyFrame { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    /// <summary>
    /// Thin wrapper around the NVR embarqué HTTP/RTSP API.
    /// This class centralizes all communication with the physical device so that the
    /// ConnectionManager, ConfigurationManager, StreamManager and PlaybackManager can share
    /// a single authenticated session.
    /// <br/>
    /// NOTE: The concrete endpoints below (`/api/auth`, `/api/channels`, `/api/recordings`, ...) are
    /// placeholders matching the default `HttpApiBaseUrl` / `RtspUrlPattern` Item properties configured
    /// in the Management Client (see <see cref="nvrplugin.Admin.nvrpluginItemManager"/>). Update them to
    /// match the actual NVR embarqué API once its documentation is available.
    /// </summary>
    public class NvrConnection : IDisposable
    {
        private readonly HttpClient _httpClient;
        private string _authToken;

        public string IPAddress { get; }
        public int Port { get; }
        public string Username { get; }
        public string Password { get; }
        public string HttpApiBaseUrl { get; }
        public string RtspUrlPattern { get; }

        public NetworkCredential Credentials => new NetworkCredential(Username, Password);

        public NvrConnection(string ipAddress, int port, string username, string password,
            string httpApiBaseUrl = null, string rtspUrlPattern = null)
        {
            IPAddress = ipAddress;
            Port = port;
            Username = username;
            Password = password;
            HttpApiBaseUrl = string.IsNullOrEmpty(httpApiBaseUrl)
                ? $"http://{ipAddress}:{port}/api"
                : httpApiBaseUrl.Replace("{IP}", ipAddress).Replace("{Port}", port.ToString());
            RtspUrlPattern = string.IsNullOrEmpty(rtspUrlPattern)
                ? "rtsp://{IP}:{Port}/stream/{CHANNEL}"
                : rtspUrlPattern;

            _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        }

        /// <summary>
        /// Authenticate against the NVR API. Must succeed before any other call is made.
        /// </summary>
        public void Authenticate()
        {
            // TODO: replace with the real authentication flow (basic auth, token exchange, etc.)
            // exposed by the NVR embarqué API.
            _authToken = $"{Username}:{Password}";
        }

        /// <summary>
        /// Lightweight heartbeat used by the ConnectionManager to report IsAlive/IsConnected.
        /// </summary>
        public bool Ping()
        {
            try
            {
                using (var tcpClient = new System.Net.Sockets.TcpClient())
                {
                    var result = tcpClient.BeginConnect(IPAddress, Port, null, null);
                    bool connected = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(3));
                    return connected && tcpClient.Connected;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Returns the list of video channels exposed by the NVR, used by the
        /// ConfigurationManager to build one Milestone camera device per channel.
        /// </summary>
        public List<NvrChannel> GetChannels(int fallbackChannelCount)
        {
            // TODO: call GET {HttpApiBaseUrl}/channels once the NVR API is documented.
            var channels = new List<NvrChannel>();
            for (int i = 0; i < fallbackChannelCount; i++)
            {
                channels.Add(new NvrChannel
                {
                    Id = i.ToString(),
                    Name = $"Channel {i + 1}",
                    Width = 1920,
                    Height = 1080
                });
            }
            return channels;
        }

        /// <summary>
        /// Builds the RTSP url used to open a live stream for the given channel.
        /// </summary>
        public string GetLiveStreamUrl(string channelId)
        {
            return RtspUrlPattern
                .Replace("{IP}", IPAddress)
                .Replace("{Port}", Port.ToString())
                .Replace("{CHANNEL}", channelId);
        }

        /// <summary>
        /// Returns the recorded segments available for the given channel within [from, to].
        /// </summary>
        public List<NvrRecordingSegment> GetRecordings(string channelId, DateTime from, DateTime to)
        {
            // TODO: call GET {HttpApiBaseUrl}/recordings?channel={channelId}&from=&to=
            return new List<NvrRecordingSegment>();
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
