using CollectorsApp.Model;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace CollectorsApp
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
        }
        private async void RegisterButton_Clicked(object sender, EventArgs e)
        {
            bool isUsernameEmpty = string.IsNullOrEmpty(RegisterUsernameEntry.Text);
            bool isEmailEmpty = string.IsNullOrEmpty(RegisterEmailAddressEntry.Text);
            var emailPattern = "^(?(\")(\".+?(?<!\\\\)\"@)|(([0-9a-z]((\\.(?!\\.))|[-!#\\$%&'\\*\\+/=\\?\\^`\\{\\}\\|~\\w])*)(?<=[0-9a-z])@))(?(\\[)(\\[(\\d{1,3}\\.){3}\\d{1,3}\\])|(([0-9a-z][-\\w]*[0-9a-z]*\\.)+[a-z0-9][\\-a-z0-9]{0,22}[a-z0-9]))$";
            //bool isEmailValid = Regex.IsMatch(RegisterEmailAddressEntry.Text, emailPattern);
            bool isPasswordEmpty = string.IsNullOrEmpty(RegisterPasswordEntry.Text);
            bool isPasswordRepeatEmpty = string.IsNullOrEmpty(RegisterPasswordEntryRepeat.Text);

            Login login = new Login();
            login.Username = RegisterUsernameEntry.Text;
            login.EmailAddress = RegisterEmailAddressEntry.Text;
            login.Password = RegisterPasswordEntry.Text;

            SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation);
            sQLiteConnection.CreateTable<Login>();
            int insertedRows = sQLiteConnection.Insert(login);
            sQLiteConnection.Close();
            
            if (isUsernameEmpty)
            {
                RegisterUsernameEntry.Placeholder = "This field can't be empty";

            }
            else if (isEmailEmpty)
            {
                RegisterEmailAddressEntry.Placeholder = "This field can't be empty";

            }
            //else if (!isEmailValid)
            //{
                //ErrorLabel.Text = "This is not a valid Email Address";
            //}
            else if (isPasswordEmpty)
            {
                RegisterPasswordEntry.Placeholder = "This field can't be empty";

            }
            else if (isPasswordRepeatEmpty)
            {
                RegisterPasswordEntryRepeat.Placeholder = "This field can't be empty";

            }
            else if (RegisterPasswordEntry.Text != RegisterPasswordEntryRepeat.Text)
            {
                ErrorLabel1.Text = "The passwords don't match, try again";
            }
            else if (insertedRows <= 0)
            {
                await DisplayAlert("Registration error", "An error occured", "OK");
            }
            else
            {
                await DisplayAlert("Registration completed", "Your account has been successfully created", "OK");
                await Navigation.PopAsync();
            }
        }
    }
}