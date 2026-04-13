using Firebase.Auth;
using Firebase.Auth.Providers;

namespace GAuth
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        private readonly FirebaseAuthClient _authClient;

        public MainPage(FirebaseAuthClient authClient)
        {
            InitializeComponent();
            _authClient = authClient;
        }

        private async void OnCounterClicked(object sender, EventArgs e)
        {
            //var user = await _authClient.SignInAnonymouslyAsync();

            var googleProvider = new GoogleProvider().AddScopes("email", "profile");

            var userCredential = await _authClient.SignInWithRedirectAsync(FirebaseProviderType.Google, async uri =>
            {
                var resultUri = await WebAuthenticator.AuthenticateAsync(
                    new Uri(uri),
                    new Uri("myapp://auth")
                );
                return resultUri.ToString(); // return the redirect URI to Firebase
            });


            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }

}
