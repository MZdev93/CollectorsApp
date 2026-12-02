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
    public partial class HomePage : ContentPage
    {
        public HomePage ()
        {
            InitializeComponent();
        }
        private async void MyCollectionButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyCollectionPage());
        }

        private async void BuyButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BuyPage());
        }

        private async void SellButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SellPage());
        }
        private async void AuctionButton_Clicked(Object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AuctionPage());
        }
    }
}