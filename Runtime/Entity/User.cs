using Newtonsoft.Json;

namespace Playtolia.Entity
{
    public class User
    {
        
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        [JsonProperty("username")]
        public string Username { get; set; }
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("ID")]
        public string Uid { get; set; }
        [JsonProperty("playerID")]
        public string PlayerId { get; set; }
        [JsonProperty("lang")]
        public string Lang { get; set; }
        [JsonProperty("location")]
        public string Location { get; set; }
        [JsonProperty("timezone")]
        public string Timezone { get; set; }
        [JsonProperty("profileImageUrl")]
        public string Avatar { get; set; }
        /// <summary>When the player confirmed their email address, or null while it is unverified.</summary>
        [JsonProperty("emailVerifiedAt")]
        public string EmailVerifiedAt { get; set; }

        /// <summary>Whether the account signs in with a password, so changing its email asks for it.</summary>
        [JsonProperty("hasPassword")]
        public bool? HasPassword { get; set; }

        [JsonIgnore]
        public bool IsEmailVerified => !string.IsNullOrEmpty(EmailVerifiedAt);
    }
}