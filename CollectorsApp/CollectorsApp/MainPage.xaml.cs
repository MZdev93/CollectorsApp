using CollectorsApp.Model;
using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace CollectorsApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private void OnAppearing(object sender, EventArgs e)
        {
            // check if the Application.Current.Properties dictionary contains the login information
            if (Application.Current.Properties.ContainsKey("username") &&
                Application.Current.Properties.ContainsKey("password"))
            {
                // pre-populate the login form with the stored values
                UsernameEntry.Text = (string)Application.Current.Properties["username"];
                PasswordEntry.Text = (string)Application.Current.Properties["password"];
                RememberLoginCheckbox.IsChecked = true;
            }
        }

        private async void LoginButton_Clicked(object sender, EventArgs e)
        {
            bool isUsernameEmpty = string.IsNullOrEmpty(UsernameEntry.Text);
            bool isPasswordEmpty = string.IsNullOrEmpty(PasswordEntry.Text);
            if (isUsernameEmpty)
            {
                UsernameEntry.Placeholder = "This field can't be empty";
            }
            else if (isPasswordEmpty)
            {
                PasswordEntry.Placeholder = "This field can't be empty";
            }
            else
            {   
                string login = UsernameEntry.Text;
                string password = PasswordEntry.Text;

                SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation);

                // Check if the login credentials are valid
                var user = sQLiteConnection.Table<Login>()
                    .Where(u => (u.Username == login || u.EmailAddress == login) && u.Password == password)
                    .FirstOrDefault();

                // If the login credentials are valid, proceed to the next page
                if (user != null)
                {
                    if (RememberLoginCheckbox.IsChecked)
                    {
                        Application.Current.Properties["username"] = login;
                        Application.Current.Properties["password"] = password;
                    }
                    await Navigation.PushAsync(new FlyoutMainPage());
                }
                else
                {
                    await DisplayAlert("Error", "Invalid username or password", "OK");
                }
                sQLiteConnection.Close();
            }
            
        }
        private async void ForgotPasswordGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ForgotPasswordPage());
        }
        private async void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }
    }
}
