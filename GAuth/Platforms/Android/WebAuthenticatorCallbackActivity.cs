using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using FirebaseAdmin.Auth;

namespace GAuth.Platforms.Android
{
    [Activity(Label = "WebAuthenticatorCallbackActivity", LaunchMode = LaunchMode.SingleTask)]
    [IntentFilter(new[] { Intent.ActionView },
                   Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
                   DataScheme = "myapp", DataHost = "auth")]
    public class WebAuthenticatorCallbackActivity : AndroidX.AppCompat.App.AppCompatActivity
    {
        // Handle the authentication callback here  
        protected override async void OnResume()
        {
            base.OnResume();

            // Replace the incorrect method call with the correct one
            var callbackUrl = new Uri("myapp://auth");
            var result = await WebAuthenticator.AuthenticateAsync(callbackUrl, callbackUrl);

            // If the result is successful, pass it to Firebase Authentication  
            if (result != null)
            {
                // Correctly obtain the FirebaseAuth instance
                var firebaseAuth = FirebaseAuth.DefaultInstance;

                // Use the IdToken from the WebAuthenticatorResult to sign in
                var userCredential = await firebaseAuth.VerifyIdTokenAsync(result.IdToken);

                // Handle userCredential as needed  
            }
        }
    }
}