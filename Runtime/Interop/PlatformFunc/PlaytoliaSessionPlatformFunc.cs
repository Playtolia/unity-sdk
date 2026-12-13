using System.Runtime.InteropServices;
using Newtonsoft.Json;
using Playtolia.Entity;
using Playtolia.Interop.Adapter;
using UnityEngine;
using System;

namespace PlaytoliaSDK.Runtime
{
    public class PlaytoliaSessionPlatformFunc
    {
#if UNITY_IPHONE && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void Session_Refresh();
        [DllImport("__Internal")] private static extern System.IntPtr Session_SerializeState();
        [DllImport("__Internal")] private static extern void Session_UpdateUsername(string username);
        [DllImport("__Internal")] private static extern void Session_UpdateDisplayName(string displayName);
        [DllImport("__Internal")] private static extern void Session_UpdatePassword(string oldPassword, string newPassword);
        [DllImport("__Internal")] private static extern void Session_RequestAccountDeletion(string callbackKey);
        [DllImport("__Internal")] private static extern void Session_SendVerificationEmail(string callbackKey);
        [DllImport("__Internal")] private static extern void Session_VerifyEmail(string code, string callbackKey);
        [DllImport("__Internal")] private static extern System.IntPtr Session_SerializeEmailVerification();
        [DllImport("__Internal")] private static extern void Session_ChangeEmail(string email, string password, string callbackKey);
        [DllImport("__Internal")] private static extern void Session_ConfirmEmailChange(string code, string callbackKey);
#elif UNITY_STANDALONE_WIN && !UNITY_EDITOR
        [DllImport(NativeStrings.Library, CallingConvention = CallingConvention.Cdecl)] private static extern void Session_Refresh();
        [DllImport(NativeStrings.Library, CallingConvention = CallingConvention.Cdecl)] private static extern System.IntPtr Session_SerializeState();
        [DllImport(NativeStrings.Library, CallingConvention = CallingConvention.Cdecl)] private static extern void Session_UpdateUsername(byte[] username);
        private static void Session_UpdateUsername(string username) { Session_UpdateUsername(NativeStrings.ToUtf8(username)); }
        [DllImport(NativeStrings.Library, CallingConvention = CallingConvention.Cdecl)] private static extern void Session_UpdateDisplayName(byte[] displayName);
        private static void Session_UpdateDisplayName(string displayName) { Session_UpdateDisplayName(NativeStrings.ToUtf8(displayName)); }
        [DllImport(NativeStrings.Library, CallingConvention = CallingConvention.Cdecl)] private static extern void Session_UpdatePassword(byte[] oldPassword, byte[] newPassword);
        private static void Session_UpdatePassword(string oldPassword, string newPassword) { Session_UpdatePassword(NativeStrings.ToUtf8(oldPassword), NativeStrings.ToUtf8(newPassword)); }
        [DllImport(NativeStrings.Library, CallingConvention = CallingConvention.Cdecl)] private static extern void Session_RequestAccountDeletion(byte[] callbackKey);
        private static void Session_RequestAccountDeletion(string callbackKey) { Session_RequestAccountDeletion(NativeStrings.ToUtf8(callbackKey)); }
        [DllImport(NativeStrings.Library, CallingConvention = CallingConvention.Cdecl)] private static extern void Session_SendVerificationEmail(byte[] callbackKey);
        private static void Session_SendVerificationEmail(string callbackKey) { Session_SendVerificationEmail(NativeStrings.ToUtf8(callbackKey)); }
        [DllImport(NativeStrings.Library, CallingConvention = CallingConvention.Cdecl)] private static extern void Session_VerifyEmail(byte[] code, byte[] callbackKey);
        private static void Session_VerifyEmail(string code, string callbackKey) { Session_VerifyEmail(NativeStrings.ToUtf8(code), NativeStrings.ToUtf8(callbackKey)); }
        [DllImport(NativeStrings.Library, CallingConvention = CallingConvention.Cdecl)] private static extern System.IntPtr Session_SerializeEmailVerification();
        [DllImport(NativeStrings.Library, CallingConvention = CallingConvention.Cdecl)] private static extern void Session_ChangeEmail(byte[] email, byte[] password, byte[] callbackKey);
        private static void Session_ChangeEmail(string email, string password, string callbackKey) { Session_ChangeEmail(NativeStrings.ToUtf8(email), NativeStrings.ToUtf8(password), NativeStrings.ToUtf8(callbackKey)); }
        [DllImport(NativeStrings.Library, CallingConvention = CallingConvention.Cdecl)] private static extern void Session_ConfirmEmailChange(byte[] code, byte[] callbackKey);
        private static void Session_ConfirmEmailChange(string code, string callbackKey) { Session_ConfirmEmailChange(NativeStrings.ToUtf8(code), NativeStrings.ToUtf8(callbackKey)); }
#else
        private static void Session_Refresh() { PlaytoliaInterop.UnsupportedPlatform(); }
        private static System.IntPtr Session_SerializeState() { PlaytoliaInterop.UnsupportedPlatform(); return System.IntPtr.Zero; }
        private static void Session_UpdateUsername(string username) { PlaytoliaInterop.UnsupportedPlatform(); }
        private static void Session_UpdateDisplayName(string displayName) { PlaytoliaInterop.UnsupportedPlatform(); }
        private static void Session_UpdatePassword(string oldPassword, string newPassword) { PlaytoliaInterop.UnsupportedPlatform(); }
        private static void Session_RequestAccountDeletion(string callbackKey) { PlaytoliaInterop.UnsupportedPlatform(); }
        private static void Session_SendVerificationEmail(string callbackKey) { PlaytoliaInterop.UnsupportedPlatform(); }
        private static void Session_VerifyEmail(string code, string callbackKey) { PlaytoliaInterop.UnsupportedPlatform(); }
        private static System.IntPtr Session_SerializeEmailVerification() { PlaytoliaInterop.UnsupportedPlatform(); return System.IntPtr.Zero; }
        private static void Session_ChangeEmail(string email, string password, string callbackKey) { PlaytoliaInterop.UnsupportedPlatform(); }
        private static void Session_ConfirmEmailChange(string code, string callbackKey) { PlaytoliaInterop.UnsupportedPlatform(); }
#endif
        
        internal static void Refresh() {
            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                case RuntimePlatform.WindowsPlayer:
                    Session_Refresh();
                    break;
                case RuntimePlatform.Android:
                    PlaytoliaAndroidInterop.ComponentCall(InteropComponent.Session, "refresh");
                    break;
                default:
                    PlaytoliaInterop.UnsupportedPlatform();
                    break;
            }
        }

        internal static void UpdateUsername(string username)
        {
            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                case RuntimePlatform.WindowsPlayer:
                    Session_UpdateUsername(username);
                    break;
                case RuntimePlatform.Android:
                    PlaytoliaAndroidInterop.ComponentCall(InteropComponent.Session, "updateUsername", false, username);
                    break;
                default:
                    PlaytoliaInterop.UnsupportedPlatform();
                    break;
            }
        }

        internal static void UpdateDisplayName(string displayName)
        {
            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                case RuntimePlatform.WindowsPlayer:
                    Session_UpdateDisplayName(displayName);
                    break;
                case RuntimePlatform.Android:
                    PlaytoliaAndroidInterop.ComponentCall(InteropComponent.Session, "updateDisplayName", false, displayName);
                    break;
                default:
                    PlaytoliaInterop.UnsupportedPlatform();
                    break;
            }
        }

        internal static void UpdatePassword(string oldPassword, string newPassword)
        {
            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                case RuntimePlatform.WindowsPlayer:
                    Session_UpdatePassword(oldPassword, newPassword);
                    break;
                case RuntimePlatform.Android:
                    PlaytoliaAndroidInterop.ComponentCall(InteropComponent.Session, "updatePassword", false, oldPassword, newPassword);
                    break;
                default:
                    PlaytoliaInterop.UnsupportedPlatform();
                    break;
            }
        }

        internal static void RequestAccountDeletion(Action<string> onSuccess = null, Action<string> onError = null)
        {
            var callbackKey = InteropBridge.Register(onSuccess, onError);

            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                case RuntimePlatform.WindowsPlayer:
                    Session_RequestAccountDeletion(callbackKey);
                    break;
                case RuntimePlatform.Android:
                    PlaytoliaAndroidInterop.ComponentCall(InteropComponent.Session, "requestAccountDeletion", false, callbackKey);
                    break;
                default:
                    PlaytoliaInterop.UnsupportedPlatform();
                    break;
            }
        }

        internal static void SendVerificationEmail(Action<string> onSuccess, Action<string> onError)
        {
            var callbackKey = InteropBridge.Register(onSuccess, onError);

            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                case RuntimePlatform.WindowsPlayer:
                    Session_SendVerificationEmail(callbackKey);
                    break;
                case RuntimePlatform.Android:
                    PlaytoliaAndroidInterop.ComponentCall(InteropComponent.Session, "sendVerificationEmail", false, callbackKey);
                    break;
                default:
                    PlaytoliaInterop.UnsupportedPlatform();
                    break;
            }
        }

        internal static void VerifyEmail(string code, Action<string> onSuccess, Action<string> onError)
        {
            var callbackKey = InteropBridge.Register(onSuccess, onError);

            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                case RuntimePlatform.WindowsPlayer:
                    Session_VerifyEmail(code, callbackKey);
                    break;
                case RuntimePlatform.Android:
                    PlaytoliaAndroidInterop.ComponentCall(InteropComponent.Session, "verifyEmail", false, code, callbackKey);
                    break;
                default:
                    PlaytoliaInterop.UnsupportedPlatform();
                    break;
            }
        }

        internal static void ChangeEmail(string email, string password, Action<string> onSuccess, Action<string> onError)
        {
            var callbackKey = InteropBridge.Register(onSuccess, onError);

            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                case RuntimePlatform.WindowsPlayer:
                    Session_ChangeEmail(email, password, callbackKey);
                    break;
                case RuntimePlatform.Android:
                    PlaytoliaAndroidInterop.ComponentCall(InteropComponent.Session, "changeEmail", false, email, password, callbackKey);
                    break;
                default:
                    PlaytoliaInterop.UnsupportedPlatform();
                    break;
            }
        }

        internal static void ConfirmEmailChange(string code, Action<string> onSuccess, Action<string> onError)
        {
            var callbackKey = InteropBridge.Register(onSuccess, onError);

            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                case RuntimePlatform.WindowsPlayer:
                    Session_ConfirmEmailChange(code, callbackKey);
                    break;
                case RuntimePlatform.Android:
                    PlaytoliaAndroidInterop.ComponentCall(InteropComponent.Session, "confirmEmailChange", false, code, callbackKey);
                    break;
                default:
                    PlaytoliaInterop.UnsupportedPlatform();
                    break;
            }
        }

        internal static EmailVerification GetEmailVerification()
        {
            string json;
            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                {
                    var ptr = Session_SerializeEmailVerification();
                    if (ptr == System.IntPtr.Zero) return new EmailVerification();
                    json = Marshal.PtrToStringAnsi(ptr);
                    Marshal.FreeHGlobal(ptr);
                    break;
                }
                case RuntimePlatform.WindowsPlayer:
                {
                    var ptr = Session_SerializeEmailVerification();
                    if (ptr == System.IntPtr.Zero) return new EmailVerification();
                    json = NativeStrings.TakeUtf8(ptr);
                    break;
                }
                case RuntimePlatform.Android:
                    json = PlaytoliaAndroidInterop.ComponentCall(InteropComponent.Session, "serializeEmailVerification", true);
                    break;
                default:
                    PlaytoliaInterop.UnsupportedPlatform();
                    return new EmailVerification();
            }
            return string.IsNullOrEmpty(json) ? new EmailVerification() : JsonConvert.DeserializeObject<EmailVerification>(json);
        }

        internal static User GetState()
        {
            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                    System.IntPtr statePtr = Session_SerializeState();
                    if (statePtr == System.IntPtr.Zero)
                    {
                        Debug.LogWarning("PlaytoliaSessionPlatformFunc: GetState returned null or empty value.");
                        return null;
                    }
                    
                    string stateString = Marshal.PtrToStringAnsi(statePtr);
                    // Free the native memory
                    Marshal.FreeHGlobal(statePtr);
                    
                    if (string.IsNullOrEmpty(stateString))
                    {
                        Debug.LogWarning("PlaytoliaSessionPlatformFunc: GetState returned null or empty value.");
                        return null;
                    }
                    return JsonConvert.DeserializeObject<User>(stateString);
                case RuntimePlatform.WindowsPlayer:
                {
                    System.IntPtr winStatePtr = Session_SerializeState();
                    if (winStatePtr == System.IntPtr.Zero)
                    {
                        Debug.LogWarning("PlaytoliaSessionPlatformFunc: GetState returned null or empty value.");
                        return null;
                    }
                    
                    string winStateString = NativeStrings.TakeUtf8(winStatePtr);
                    
                    if (string.IsNullOrEmpty(winStateString))
                    {
                        Debug.LogWarning("PlaytoliaSessionPlatformFunc: GetState returned null or empty value.");
                        return null;
                    }
                    return JsonConvert.DeserializeObject<User>(winStateString);
                }
                case RuntimePlatform.Android:
                    string androidStateString = PlaytoliaAndroidInterop.ComponentCall(InteropComponent.Session, "serializeState", true);
                    if (string.IsNullOrEmpty(androidStateString))
                    {
                        Debug.LogWarning("PlaytoliaSessionPlatformFunc: GetState returned null or empty value.");
                        return null;
                    }
                    return JsonConvert.DeserializeObject<User>(androidStateString);
                default:
                    PlaytoliaInterop.UnsupportedPlatform();
                    return null;
            }
        }
    }
}