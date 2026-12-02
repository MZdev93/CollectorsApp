using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace CollectorsApp
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class SettingsPage : ContentPage
	{
		public SettingsPage ()
		{
			InitializeComponent ();
		}
		private void GeneralOptions_Tapped(object sender, EventArgs e)
		{
            Navigation.PushAsync(new GeneralOptionsPage());
        }
        private void AppearanceOptions_Tapped(object sender, EventArgs e)
        {
            Navigation.PushAsync(new AppearanceOptionsPage());
        }
        private void SoundOptions_Tapped(object sender, EventArgs e)
        {
            Navigation.PushAsync(new SoundOptionsPage());
        }
        private void NotificationsOptions_Tapped(object sender, EventArgs e)
        {
            Navigation.PushAsync(new NotificationsOptionsPage());
        }
        private void AccountSettingsOptions_Tapped(object sender, EventArgs e)
        {
            Navigation.PushAsync(new AccountSettingsOptionsPage());
        }
        private void AboutOptions_Tapped(object sender, EventArgs e)
        {
            Navigation.PushAsync(new AboutOptionsPage());
        }
    }
}