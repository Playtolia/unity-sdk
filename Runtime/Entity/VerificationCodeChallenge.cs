using Newtonsoft.Json;

namespace Playtolia.Entity
{
    /// <summary>
    /// Describes the one-time code the backend just emailed to the player. Size your code input and
    /// expiry countdown from it rather than from constants, so a backend policy change needs no
    /// game update.
    /// </summary>
    public class VerificationCodeChallenge
    {
        /// <summary>How many digits the player has to enter.</summary>
        [JsonProperty("codeLength")]
        public int CodeLength { get; set; } = 6;

        /// <summary>How long the code stays valid, in seconds.</summary>
        [JsonProperty("expiresInSec")]
        public int ExpiresInSec { get; set; } = 900;
    }
}
