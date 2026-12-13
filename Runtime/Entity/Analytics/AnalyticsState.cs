using System.Collections.Generic;
using Newtonsoft.Json;

namespace Playtolia.Entity.Analytics
{
    public class AnalyticsState
    {
        [JsonProperty("initialized")]
        public bool Initialized { get; set; }

        [JsonProperty("userId")]
        public string UserId { get; set; }

        [JsonProperty("deviceId")]
        public string DeviceId { get; set; }

        [JsonProperty("sessionId")]
        public string SessionId { get; set; }

        /// <summary>
        /// The destinations events are delivered to: "playtolia", "backbone360" and/or "grain".
        /// </summary>
        [JsonProperty("destinations")]
        public List<string> Destinations { get; set; }

        public AnalyticsState()
        {
            Initialized = false;
            UserId = null;
            DeviceId = null;
            SessionId = null;
            Destinations = new List<string>();
        }
    }
}
