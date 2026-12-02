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
	public partial class SellDetailPage : ContentPage
	{
		Collection collection;
		public SellDetailPage(Collection selectedCollection)
		{
			InitializeComponent();
            collection = selectedCollection;

            // Set the BindingContext of the SellDetailPage to the Collection object
            BindingContext = collection;

            SellDetailImage.Source = ImageSource.FromStream(() => new System.IO.MemoryStream(collection.Image)); ;
            SellDetailTitleLabel.Text = collection.Title;
            SellDetailPriceLabel.Text = collection.Price.ToString("C");
            SellDetailDateLabel.Text = collection.Date.ToString();
            SellDetailViewsLabel.Text = collection.Views.ToString();
            SellDetailAmountOfItemsLabel.Text = collection.NumberOfItems.ToString();
            SellDetailDescriptionLabel.Text = collection.Description;
        }
		private async void SellOnImageTapped(object sender, EventArgs e)
		{
			// Show the enlarged image in a new page
			await Navigation.PushAsync(new ImagePage(SellDetailImage.Source));
		}

        private async void SellDetailStopSellingButton_Clicked(object sender, EventArgs e)
        {
            // Show an alert to confirm that the user wants to stop selling the collection
            var result = await DisplayAlert("Stop selling", "Are you sure you want to stop selling this collection?", "Yes", "No");
            if (result)
            {
                // Set the OnSale property of the collection to false
                collection.OnSale = false;

                // Update the collection in the database
                SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation);
                sQLiteConnection.Update(collection);
                sQLiteConnection.Close();

                // Navigate back to the MyCollectionPage
                await Navigation.PopAsync();
            }
        }

        private async void SellDetailEditButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SellEditPage(collection));
        }

        private async void SellDetailDeleteButton_Clicked(object sender, EventArgs e)
        {
            // Show an alert to confirm that the user wants to delete the collection
            var result = await DisplayAlert("Delete collection", "Are you sure you want to delete this collection?", "Yes", "No");
            if (result)
            {
                // Delete the collection from the database
                SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation);
                sQLiteConnection.Delete(collection);
                sQLiteConnection.Close();

                // Navigate back to the MyCollectionPage
                await Navigation.PopAsync();
            }
        }
    }
}