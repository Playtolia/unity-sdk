using System;
using Newtonsoft.Json;
using System.Runtime.InteropServices;
using Playtolia.Entity;
using PlaytoliaSDK.Runtime.Common;
using PlaytoliaSDK.Runtime.Common.Core;

namespace PlaytoliaSDK.Runtime
{
    public class PlaytoliaSession: VirtualStateful
    {
        private static PlaytoliaSession _instance;
        
        public static PlaytoliaSession Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new PlaytoliaSession();
                }
                return _instance;
            }
        }
        
        public static void AddListener(Action listener)
        {
            Instance.AddStateChangedListener(listener);
        }
        
        public static void RemoveListener(Action listener)
        {
            Instance.RemoveStateChangedListener(listener);
        }
        
        public static User GetUser()
        {
            return PlaytoliaSessionPlatformFunc.GetState();
        }

        public static void Refresh()
        {
            PlaytoliaSessionPlatformFunc.Refresh();
        }

        public static void UpdateUsername(string username) => PlaytoliaSessionPlatformFunc.UpdateUsername(username);

        public static void UpdateDisplayName(string displayName) => PlaytoliaSessionPlatformFunc.UpdateDisplayName(displayName);

        public static void UpdatePassword(string oldPassword, string newPassword) => PlaytoliaSessionPlatformFunc.UpdatePassword(oldPassword, newPassword);

        /// <summary>
        /// Asks the backend to delete the signed-in player's account.
        ///
        /// Deletion is scheduled, not immediate: the account stays intact until
        /// <see cref="AccountDeletion.DeletionScheduledAt"/>, and logging in again before then
        /// cancels it. That grace period is deliberate, so this call does <b>not</b> log the
        /// player out — call <c>PlaytoliaAuth.Logout()</c> yourself and send them back to the
        /// sign-in screen if you want the deletion to go through.
        ///
        /// Asking twice fails; the first request stands.
        /// </summary>
        /// <param name="onSuccess">Called with the scheduled deletion once the backend accepts it.</param>
        /// <param name="onError">Called with the failure message if it does not.</param>
        public static void RequestAccountDeletion(Action<AccountDeletion> onSuccess = null, Action<string> onError = null)
        {
            PlaytoliaSessionPlatformFunc.RequestAccountDeletion(
                dataJson => DeliverAccountDeletion(dataJson, onSuccess, onError),
                errorJson => onError?.Invoke(errorJson)
            );
        }

        /// <summary>
        /// Emails the signed-in player a code that confirms their address. Calling it again sends
        /// a fresh code; asking too soon fails with <see cref="VerificationCodeError.RetryAfterSeconds"/> set.
        /// </summary>
        /// <param name="onSuccess">Called with the code's length and lifetime once it was sent.</param>
        /// <param name="onError">Called with the reason if no code was sent.</param>
        public static void SendVerificationEmail(Action<VerificationCodeChallenge> onSuccess = null, Action<VerificationCodeError> onError = null)
        {
            PlaytoliaSessionPlatformFunc.SendVerificationEmail(
                dataJson => onSuccess?.Invoke(ParseChallenge(dataJson)),
                errorJson => onError?.Invoke(ParseVerificationError(errorJson))
            );
        }

        /// <summary>
        /// Confirms the signed-in player's email address with the code they received. On success
        /// the session is refreshed, so <see cref="User.IsEmailVerified"/> turns true and session
        /// listeners fire.
        /// </summary>
        /// <param name="code">The code the player entered.</param>
        /// <param name="onSuccess">Called once the backend accepted the code.</param>
        /// <param name="onError">Called with the reason if it did not.</param>
        public static void VerifyEmail(string code, Action onSuccess = null, Action<VerificationCodeError> onError = null)
        {
            PlaytoliaSessionPlatformFunc.VerifyEmail(
                code,
                _ => onSuccess?.Invoke(),
                errorJson => onError?.Invoke(ParseVerificationError(errorJson))
            );
        }

        /// <summary>
        /// Whether the player has to confirm their email, and which code screen to show for it.
        /// Session listeners fire when it changes, for example when a request is refused because
        /// the game requires a verified email.
        /// </summary>
        public static EmailVerification GetEmailVerification() => PlaytoliaSessionPlatformFunc.GetEmailVerification();

        /// <summary>
        /// Starts moving the signed-in player to a new address. A code goes to the new address and
        /// the account keeps its current email until <see cref="ConfirmEmailChange"/> receives it.
        /// Calling it again sends a fresh code.
        /// </summary>
        /// <param name="email">The address to move to.</param>
        /// <param name="password">The current password; leave empty for accounts that have none.</param>
        /// <param name="onSuccess">Called with the code's length and lifetime once it was sent.</param>
        /// <param name="onError">Called with the reason if no code was sent.</param>
        public static void ChangeEmail(string email, string password = "", Action<VerificationCodeChallenge> onSuccess = null, Action<VerificationCodeError> onError = null)
        {
            PlaytoliaSessionPlatformFunc.ChangeEmail(
                email,
                password ?? "",
                dataJson => onSuccess?.Invoke(ParseChallenge(dataJson)),
                errorJson => onError?.Invoke(ParseVerificationError(errorJson))
            );
        }

        /// <summary>
        /// Finishes an email change with the code sent to the new address. The account moves there,
        /// already verified, and the session refreshes.
        /// </summary>
        public static void ConfirmEmailChange(string code, Action onSuccess = null, Action<VerificationCodeError> onError = null)
        {
            PlaytoliaSessionPlatformFunc.ConfirmEmailChange(
                code,
                _ => onSuccess?.Invoke(),
                errorJson => onError?.Invoke(ParseVerificationError(errorJson))
            );
        }

        private static VerificationCodeChallenge ParseChallenge(string dataJson)
        {
            return string.IsNullOrEmpty(dataJson)
                ? new VerificationCodeChallenge()
                : JsonConvert.DeserializeObject<VerificationCodeChallenge>(dataJson);
        }

        private static VerificationCodeError ParseVerificationError(string errorJson)
        {
            try
            {
                var error = JsonConvert.DeserializeObject<VerificationCodeError>(errorJson);
                if (error != null) return error;
            }
            catch (JsonException)
            {
                // Not structured, e.g. a bridge failure: keep the raw text as the message
            }
            return new VerificationCodeError { Message = errorJson };
        }

        private static void DeliverAccountDeletion(string dataJson, Action<AccountDeletion> onSuccess, Action<string> onError)
        {
            if (onSuccess == null) return;
            try
            {
                onSuccess.Invoke(JsonConvert.DeserializeObject<AccountDeletion>(dataJson));
            }
            catch (Exception e)
            {
                onError?.Invoke("Failed to parse the account deletion response: " + e.Message);
            }
        }
    }
}