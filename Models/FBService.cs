using Firebase.Auth;
using Firebase.Auth.Providers;

namespace GorselOdev3.Models
{
    public class FBService
    {
        // Firebase bilgileri
        static string projectId = "gorsel3-8b694";
        static string ApiKey = "AIzaSyBYoxYMT34MU04VexAOf0xD4QDPdOT4hbY";
        static string AuthDomain = $"{projectId}.firebaseapp.com";

        static FirebaseAuthConfig authConfig = new FirebaseAuthConfig()
        {
            ApiKey = ApiKey,
            AuthDomain = AuthDomain,
            Providers = new FirebaseAuthProvider[] { new EmailProvider() }
        };

        public static async Task<User> Login(string email, string password)
        {
            try
            {
                var client = new FirebaseAuthClient(authConfig);
                var res = await client.SignInWithEmailAndPasswordAsync(email, password);
                return res.User;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login Error: {ex.Message}");
                return null;
            }
        }

        public static async Task<User> Register(string name, string email, string password)
        {
            try
            {
                var client = new FirebaseAuthClient(authConfig);
                var res = await client.CreateUserWithEmailAndPasswordAsync(email, password, name);
                return res.User;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Register Error: {ex.Message}");
                return null;
            }
        }
    }
}