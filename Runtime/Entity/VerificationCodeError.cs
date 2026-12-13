using Newtonsoft.Json;

namespace Playtolia.Entity
{
    /// <summary>Why a verification code could not be sent or was not accepted.</summary>
    public class VerificationCodeError
    {
        /// <summary>A readable description of the failure.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }

        /// <summary>The backend's machine-readable error code, if it sent one.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }

        /// <summary>
        /// When a new code was requested too soon, how many seconds to wait before asking again.
        /// Null otherwise.
        /// </summary>
        [JsonProperty("retryAfterSeconds")]
        public int? RetryAfterSeconds { get; set; }
    }
}
