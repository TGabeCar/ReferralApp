using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Newtonsoft.Json;


namespace ReferralApp111
{
    public class FirebaseHelper
    {
        private readonly string firebaseApiKey = "AIzaSyAsrowfTdL-eN4mMiWPeo8Mccumujk2fVM";

        public async Task<string> CreateUserAsync(string email, string password)
        {
            var client = new HttpClient();
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signUp?key={firebaseApiKey}";

            var data = new
            {
                email = email,
                password = password,
                returnSecureToken = true
            };

            var content = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                var responseData = await response.Content.ReadAsStringAsync();
                // Parse the response to get the ID token
                var responseObject = JsonConvert.DeserializeObject<Dictionary<string, string>>(responseData);

                if (responseObject.ContainsKey("idToken"))
                {
                    var idToken = responseObject["idToken"];
                    Console.WriteLine("User created. ID Token: " + idToken);
                    return idToken; // Return the ID token
                }
                else
                {
                    Console.WriteLine("No ID token found in response.");
                    return null;
                }
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Error creating user: " + response.ReasonPhrase + "\n" + errorContent);
                return null;
            }
        }
        public async Task SendVerificationEmail(string idToken)
        {
            var requestBody = new
            {
                requestType = "VERIFY_EMAIL",
                idToken = idToken  // Include the idToken in the request body instead of header
            };

            using var client = new HttpClient();
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:sendOobCode?key={firebaseApiKey}";

            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(requestBody),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error sending verification email: {response.StatusCode} - {responseContent}");
                    throw new Exception($"Error sending verification email: {response.StatusCode} - {responseContent}");
                }

                Console.WriteLine("Verification email sent successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while sending verification email: {ex.Message}");
                throw;
            }
        }
        public async Task<string> GetUserIdToken(string email, string password)
        {
            using var client = new HttpClient();
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={firebaseApiKey}";

            var requestBody = new
            {
                email = email,
                password = password,
                returnSecureToken = true
            };

            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(requestBody),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error getting user token: {response.StatusCode} - {responseContent}");
                    throw new Exception($"Error getting user token: {response.StatusCode} - {responseContent}");
                }

                var responseObject = JsonConvert.DeserializeObject<Dictionary<string, string>>(responseContent);
                return responseObject["idToken"];
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while getting user token: {ex.Message}");
                throw;
            }
        }
        public async Task<bool> IsEmailVerified(string email, string password)
        {
            try
            {
                // First get a fresh token
                string idToken = await GetUserIdToken(email, password);

                // Now use the token to check verification status
                using var client = new HttpClient();
                var url = $"https://identitytoolkit.googleapis.com/v1/accounts:lookup?key={firebaseApiKey}";

                var requestBody = new
                {
                    idToken = idToken
                };

                var content = new StringContent(
                    JsonConvert.SerializeObject(requestBody),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error checking email verification status: {response.StatusCode} - {responseContent}");
                    throw new Exception($"Error checking email verification status: {response.StatusCode} - {responseContent}");
                }

                var responseObject = JsonConvert.DeserializeObject<dynamic>(responseContent);
                bool isVerified = responseObject.users[0].emailVerified;

                return isVerified;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while checking email verification status: {ex.Message}");
                throw;
            }
        }
        public async Task SendPasswordResetEmail(string email)
        {
            using var client = new HttpClient();
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:sendOobCode?key={firebaseApiKey}";

            var requestBody = new
            {
                requestType = "PASSWORD_RESET",
                email = email
            };

            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(requestBody),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error sending password reset email: {response.StatusCode} - {responseContent}");
                    throw new Exception($"Error sending password reset email: {response.StatusCode} - {responseContent}");
                }

                Console.WriteLine("Password reset email sent successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while sending password reset email: {ex.Message}");
                throw;
            }
        }
        public async Task<bool> SignInWithEmailPassword(string email, string password)
        {
            using var client = new HttpClient();
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={firebaseApiKey}";

            var requestBody = new
            {
                email = email,
                password = password,
                returnSecureToken = true
            };

            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(requestBody),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync(url, content);

                // Simply return true if successful, false otherwise
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while signing in: {ex.Message}");
                return false;
            }
        }
    }

}
