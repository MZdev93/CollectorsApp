using CollectorsApp.Model;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace CollectorsApp
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class MyCollectionPage : ContentPage
	{
        public MyCollectionPage ()
		{
			InitializeComponent ();
		}
        protected override void OnAppearing()
        {
            base.OnAppearing();
            using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
            {
                sQLiteConnection.CreateTable<Collection>();
                var collections = sQLiteConnection.Table<Collection>().ToList();
                MyCollectionCollectionView.ItemsSource = collections;
            }
        }
        private async void MyCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCollection = MyCollectionCollectionView.SelectedItem as Collection;
            if (selectedCollection != null)
            {
                // Deselect the item to prevent the SelectionChanged event from being triggered again when the selection is changed to null
                MyCollectionCollectionView.SelectedItem = null;
                await Navigation.PushAsync(new MyCollectionDetailPage(selectedCollection));
            }
        }
        private async void MyCollectionThreeDotsButton_Tapped(object sender, EventArgs e)
        {
            // Get the selected collection from the list
            Collection selectedCollection = (Collection)MyCollectionCollectionView.SelectedItem;

            // Check if the selected collection is null
            if (selectedCollection == null)
            {
                // Show an alert to inform the user that no collection is selected
                await DisplayAlert("Error", "No collection is selected", "OK");
                return;
            }

            // Display the drop-down menu
            var actionSheet = await DisplayActionSheet("Options", "Cancel", null, "Sell", "Trade", "Auction", "Edit", "Delete");

                // Handle the selected option
                switch (actionSheet)
                {
                    case "Sell":
                            // TODO: Add code to handle the Sell option
                            var sellresult = await DisplayAlert("Confirm Sell", "Are you sure you want to sell this collection?", "Yes", "No");
                            if (sellresult)
                            {
                                // Update the "OnSale" field of the selected collection to true
                                using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
                                {
                                    sQLiteConnection.CreateTable<Collection>();
                                    selectedCollection.OnSale = true;
                                    sQLiteConnection.Update(selectedCollection);
                                }
                                // Navigate to the SellPage and pass the selected collection object as a parameter
                                await Navigation.PushAsync(new SellingSellPage(selectedCollection));
                            }
                        break;
                    case "Trade":
                    selectedCollection.WillingToTrade = true;

                    using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
                    {
                        sQLiteConnection.CreateTable<Collection>();
                        sQLiteConnection.Update(selectedCollection);
                    }
                    break;
                    case "Auction":
                        // TODO: Add code to handle the Auction option

                        break;
                    case "Edit":
                        if (selectedCollection != null)
                        {
                            // Navigate to the MyCollectionEditPage and pass the selected collection object as a parameter
                            await Navigation.PushAsync(new MyCollectionEditPage(selectedCollection));
                        }
                        break;
                    case "Delete":
                        if (selectedCollection != null)
                        {
                            // Prompt the user to confirm the delete operation
                            var deleteresult = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this collection?", "Yes", "No");
                            if (deleteresult)
                            {
                                // Delete the collection from the database
                                using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
                                {
                                    sQLiteConnection.CreateTable<Collection>();
                                    sQLiteConnection.Delete(selectedCollection);
                                }

                                // Remove the collection from the collection view's item source list
                                var collections = MyCollectionCollectionView.ItemsSource as List<Collection>;
                                collections.Remove(selectedCollection);
                                MyCollectionCollectionView.ItemsSource = collections;
                                OnAppearing();
                            }
                        }
                        break;
                }
        }
        private async void MyCollectionPlusButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyCollectionAddPage());
        }
    }
}