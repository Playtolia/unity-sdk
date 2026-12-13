using Newtonsoft.Json;

namespace Playtolia.Entity
{
    /// <summary>Where the signed-in player stands with email verification.</summary>
    public class EmailVerification
    {
        /// <summary>
        /// The game's policy from the Playtolia dashboard: "none", "optional" (a code screen the
        /// player may skip after signing up) or "required" (they cannot play until they verify).
        /// </summary>
        [JsonProperty("policy")]
        public string Policy { get; set; } = "none";

        /// <summary>How many digits the game's codes have.</summary>
        [JsonProperty("codeLength")]
        public int CodeLength { get; set; } = 6;

        /// <summary>
        /// Which code screen the player should see now: "none", "optional" or "required". The SDK
        /// overlay shows it on its own; a game with its own UI shows it from here.
        /// </summary>
        [JsonProperty("prompt")]
        public string Prompt { get; set; } = "none";

        [JsonIgnore]
        public bool IsPrompting => Prompt != "none";

        [JsonIgnore]
        public bool IsRequired => Prompt == "required";
    }
}
