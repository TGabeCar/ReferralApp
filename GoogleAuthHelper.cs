using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ReferralApp117
{
    public class GoogleAuthHelper
    {
        private readonly string firebaseApiKey;
        private readonly string googleClientId;
        private readonly string googleRedirectUri;

        public GoogleAuthHelper(string firebaseApiKey, string googleClientId)
        {
            this.firebaseApiKey = firebaseApiKey;
            this.googleClientId = googleClientId;

            // The redirect URI needs to match what you've configured in Google Cloud Console
#if ANDROID
        this.googleRedirectUri = "com.googleusercontent.apps.YOUR_CLIENT_ID:/oauth2redirect";
#elif IOS
        this.googleRedirectUri = "com.googleusercontent.apps.YOUR_CLIENT_ID:/oauth2redirect";
#else
            this.googleRedirectUri = "http://localhost";
#endif
        }

        public async Task<bool> SignInWithGoogle()
        {
            try
            {
                // Construct the Google OAuth URL
                var authUrl = new Uri(
                    $"https://accounts.google.com/o/oauth2/v2/auth" +
                    $"?client_id={googleClientId}" +
                    $"&redirect_uri={Uri.EscapeDataString(googleRedirectUri)}" +
                    $"&response_type=id_token token" +
                    $"&scope={Uri.EscapeDataString("openid email profile")}" +
                    $"&nonce={Guid.NewGuid()}" +
                    $"&prompt=select_account");

                // Launch the browser for authentication
                var authResult = await WebAuthenticator.AuthenticateAsync(authUrl, new Uri(googleRedirectUri));

                // Get the Google ID token from the authentication result
                var idToken = authResult.Properties["id_token"];

                // Exchange Google token for Firebase token
                var firebaseToken = await ExchangeGoogleTokenForFirebaseToken(idToken);

                return !string.IsNullOrEmpty(firebaseToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during Google sign-in: {ex.Message}");
                return false;
            }
        }

        private async Task<string> ExchangeGoogleTokenForFirebaseToken(string googleIdToken)
        {
            using var client = new HttpClient();
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithIdp?key={firebaseApiKey}";

            var requestBody = new
            {
                postBody = $"id_token={googleIdToken}&providerId=google.com",
                requestUri = googleRedirectUri,
                returnIdpCredential = true,
                returnSecureToken = true
            };

            var content = new StringContent(
                JsonConvert.SerializeObject(requestBody),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Firebase token exchange failed: {responseContent}");
            }

            var result = JsonConvert.DeserializeObject<Dictionary<string, object>>(responseContent);
            return result["idToken"].ToString();
        }
    }
}
