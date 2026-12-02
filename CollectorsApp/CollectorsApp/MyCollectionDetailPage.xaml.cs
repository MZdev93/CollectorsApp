using Android.Telephony;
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
	public partial class MyCollectionDetailPage : ContentPage
	{
		Collection collection;
		public MyCollectionDetailPage(Collection selectedCollection)
		{
			InitializeComponent ();
			collection = selectedCollection;

            // Set the BindingContext of the MyCollectionDetailPage to the Collection object
            BindingContext = collection;

            MyCollectionDetailImage.Source = ImageSource.FromStream(() => new System.IO.MemoryStream(collection.Image)); ;
			MyCollectionDetailTitleLabel.Text = collection.Title;
			MyCollectionDetailPriceLabel.Text = collection.Price.ToString("C");
            MyCollectionDetailDateLabel.Text = collection.Date.ToString();
			MyCollectionDetailViewsLabel.Text = collection.Views.ToString();
            MyCollectionDetailAmountOfItemsLabel.Text = collection.NumberOfItems.ToString();
			MyCollectionDetailDescriptionLabel.Text = collection.Description;
		}
        private async void MyCollectionOnImageTapped(object sender, EventArgs e)
        {
            // Show the enlarged image in a new page
            await Navigation.PushAsync(new ImagePage(MyCollectionDetailImage.Source));
        }
		private async void MyCollectionDetailEditButton_Clicked(object sender, EventArgs e)
		{
            // Get the collection object that is being displayed in the MyCollectionDetailPage
            var collection = BindingContext as Collection;

            // Navigate to the EditCollectionPage, passing the collection object as a parameter
            await Navigation.PushAsync(new MyCollectionEditPage(collection));
        }
		private async void MyCollectionDetailDeleteButton_Clicked(Object sender, EventArgs e)
		{
            // Get the collection object that is being displayed in the MyCollectionDetailPage
            var collection = BindingContext as Collection;

            // Display a confirmation message to the user
            var result = await DisplayAlert("Delete Collection", "Are you sure you want to delete this collection?", "Yes", "No");

            if (result)
            {
                // If the user confirms, delete the collection from the database
                using (SQLiteConnection conn = new SQLiteConnection(App.DatabaseLocation))
                {
                    conn.Delete(collection);
                }

                // Navigate back to the MyCollectionPage
                await Navigation.PopAsync();
            }
        }
    }
}