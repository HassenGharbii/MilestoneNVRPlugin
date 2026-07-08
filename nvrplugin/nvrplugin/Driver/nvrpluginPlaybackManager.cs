using System;
using System.Collections.Generic;
using VideoOS.Platform.DriverFramework;
using VideoOS.Platform.DriverFramework.Data;
using VideoOS.Platform.DriverFramework.Managers;

namespace nvrplugin.Driver
{
    /// <summary>
    /// Tracks the position of a single edge-playback session opened against the NVR embarqué.
    /// </summary>
    internal class nvrpluginPlaybackSession
    {
        public string DeviceId { get; }
        public DateTime CurrentPosition { get; set; }

        public nvrpluginPlaybackSession(string deviceId)
        {
            DeviceId = deviceId;
        }
    }

    /// <summary>
    /// Implements Edge Playback: recordings physically stored on the NVR embarqué are retrieved
    /// on demand, only for the time range requested from the Smart Client timeline.
    /// [REQUIRED for remote playback]
    /// </summary>
    public class nvrpluginPlaybackManager : PlaybackManager
    {
        private readonly Dictionary<Guid, nvrpluginPlaybackSession> _sessions = new Dictionary<Guid, nvrpluginPlaybackSession>();

        public nvrpluginPlaybackManager(Container container) : base(container)
        {
        }

        private NvrConnection Connection => ((nvrpluginConnectionManager)Container.ConnectionManager).Connection;

        /// <summary>
        /// Called when the user switches to Playback mode for an NVR camera.
        /// </summary>
        public override Guid Create(string deviceId)
        {
            var playbackId = Guid.NewGuid();
            _sessions[playbackId] = new nvrpluginPlaybackSession(deviceId);
            return playbackId;
        }

        /// <summary>
        /// Returns the recorded segments available around the requested time, feeding the timeline UI.
        /// </summary>
        public override ICollection<SequenceEntry> GetSequences(
            Guid playbackId,
            SequenceType sequenceType,
            DateTime dateTime,
            TimeSpan maxTimeBefore,
            int maxCountBefore,
            TimeSpan maxTimeAfter,
            int maxCountAfter)
        {
            if (!_sessions.TryGetValue(playbackId, out var session))
                return new List<SequenceEntry>();

            var from = dateTime - maxTimeBefore;
            var to = dateTime + maxTimeAfter;
            var recordings = Connection.GetRecordings(session.DeviceId, from, to);

            var sequences = new List<SequenceEntry>();
            foreach (var rec in recordings)
            {
                sequences.Add(new SequenceEntry(rec.StartTime, rec.EndTime));
            }
            return sequences;
        }

        /// <summary>
        /// Seeks to the requested position - only the requested time range is ever fetched from the NVR.
        /// </summary>
        public override bool MoveTo(Guid playbackId, DateTime dateTime, MoveCriteria moveCriteria)
        {
            if (!_sessions.TryGetValue(playbackId, out var session))
                return false;

            // TODO: ask the NVR to seek to `dateTime` for session.DeviceId.
            session.CurrentPosition = dateTime;
            return true;
        }

        /// <summary>
        /// Reads the frame at the current playback position.
        /// </summary>
        public override PlaybackReadResponse ReadData(Guid playbackId)
        {
            if (!_sessions.TryGetValue(playbackId, out var session))
                return null;

            // TODO: fetch the actual encoded frame at session.CurrentPosition from the NVR.
            return null;
        }

        /// <summary>
        /// Frame-by-frame navigation triggered by the Smart Client playback controls.
        /// </summary>
        public override bool Navigate(Guid playbackId, NavigateCriteria navigateCriteria)
        {
            if (!_sessions.TryGetValue(playbackId, out var session))
                return false;

            // TODO: move session.CurrentPosition forward/backward based on navigateCriteria
            // and confirm a frame is available at the new position.
            return false;
        }

        /// <summary>
        /// Called when the user leaves Playback mode - releases the NVR-side playback session.
        /// </summary>
        public override void Destroy(Guid playbackId)
        {
            _sessions.Remove(playbackId);
        }
    }
}
