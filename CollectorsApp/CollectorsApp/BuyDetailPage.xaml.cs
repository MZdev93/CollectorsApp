using CollectorsApp.Model;
using SQLite;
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
	public partial class BuyDetailPage : ContentPage
	{
		Collection collection;
        private string CurrentUsername;

        public BuyDetailPage (Collection selectedCollection)
		{
			InitializeComponent ();
            collection = selectedCollection;

            // Set the BindingContext of the BuyDetailPage to the Collection object
            BindingContext = collection;

            BuyDetailImage.Source = ImageSource.FromStream(() => new System.IO.MemoryStream(collection.Image)); ;
            BuyDetailTitleLabel.Text = collection.Title;
            BuyDetailPriceLabel.Text = collection.Price.ToString("C");
            BuyDetailSellerLabel.Text = collection.Seller;
            BuyDetailDateLabel.Text = collection.Date.ToString();
            BuyDetailViewsLabel.Text = collection.Views.ToString();
            BuyDetailAmountOfItemsLabel.Text = collection.NumberOfItems.ToString();
            BuyDetailDescriptionLabel.Text = collection.Description;

            // Retrieve the current user's Login object from the database
            using (SQLiteConnection conn = new SQLiteConnection(App.DatabaseLocation))
            {
                Login CurrentUser = conn.Table<Login>().Where(l => l.Username == "username").FirstOrDefault();
                CurrentUsername = CurrentUser.Username;
            }

        }
        protected override void OnAppearing()
        {
            base.OnAppearing();

            collection.Views++;
            collection.RecentlyViewed = true;

            using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
            {
                sQLiteConnection.Update(collection);
            }
        }

        private async void BuyOnImageTapped(object sender, EventArgs e)
        {
            // Show the enlarged image in a new page
            await Navigation.PushAsync(new ImagePage(BuyDetailImage.Source));
        }

        private async void BuyBuyDetailButton_Clicked(object sender, EventArgs e)
        {
            collection.Buyer = CurrentUsername;

            // Add the collection to the database as a buy request
            using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
            {
                sQLiteConnection.CreateTable<Collection>();
                int rows = sQLiteConnection.Insert(collection);
                sQLiteConnection.Close();

                if (rows > 0)
                {
                    // Show a success message and go back to the previous page
                    await DisplayAlert("Buy Request Sent", "Your buy request has been sent to the seller", "OK");
                    await Navigation.PopAsync();
                }
                else
                {
                    // Show an error message
                    await DisplayAlert("Error", "An error occurred while sending your buy request", "OK");
                }
            }
        }

        private async void BuyTradeDetailButton_Clicked(object sender, EventArgs e)
        {

        }

        private async void BuyFavouriteDetailButton_Clicked(object sender, EventArgs e)
        {
            collection.Favorited = !collection.Favorited;
            using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
            {
                sQLiteConnection.CreateTable<Collection>();
                int updatedRows = sQLiteConnection.Update(collection);
                sQLiteConnection.Close();

                if (updatedRows > 0)
                {
                    await DisplayAlert("Collection Favorited", "The collection has been successfully added to your Favorites", "OK");
                }
                else
                {
                    await DisplayAlert("Error", "The collection couldn't be added to your Favorites", "OK");
                }
            }
        }
        private async void BuyDetailSellerLabel_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SellerProfilePage("seller"));
        }
    }
}