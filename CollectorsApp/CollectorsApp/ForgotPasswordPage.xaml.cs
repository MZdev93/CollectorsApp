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
    public partial class ForgotPasswordPage : ContentPage
    {
        public ForgotPasswordPage()
        {
            InitializeComponent();
        }
        private void ForgotPasswordSendButton_Clicked(object sender, EventArgs e)
        {
            bool isUsernameEmpty = string.IsNullOrEmpty(ForgotPasswordUsernameEntry.Text);

            if (isUsernameEmpty)
            {
                ForgotPasswordUsernameEntry.Placeholder = "This field can't be empty";
            }
            {
                Navigation.PopAsync();
            }

        }
    }
}