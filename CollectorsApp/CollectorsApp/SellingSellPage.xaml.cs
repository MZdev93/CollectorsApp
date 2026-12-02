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
	public partial class SellingSellPage : ContentPage
	{
        Collection collection;
		public SellingSellPage ()
		{
			InitializeComponent ();
        }
        public SellingSellPage(Collection collection)
        {
            InitializeComponent();
            this.collection = collection;
            BindingContext = collection;
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
            {
                sQLiteConnection.CreateTable<Collection>();
                var collections = sQLiteConnection.Table<Collection>().Where(c => c.OnSale).ToList();
                SellingSellPageCollectionView.ItemsSource = collections;
            }
        }
        private async void SellingSellPage_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
            var selectedCollection = SellingSellPageCollectionView.SelectedItem as Collection;
            if (selectedCollection != null)
            {
                await Navigation.PushAsync(new SellDetailPage(selectedCollection));
            }
        }
        private async void SellingSellThreeDotsButton_Tapped(object sender, EventArgs e)
        {
            Collection selectedCollection = (Collection)SellingSellPageCollectionView.SelectedItem;

            // Check if the selected collection is null
            if (selectedCollection == null)
            {
                // Show an alert to inform the user that no collection is selected
                await DisplayAlert("Error", "No collection is selected", "OK");
                return;
            }

            // Display the drop-down menu
            var actionSheet = await DisplayActionSheet("Options", "Cancel", null, "Stop Selling", "Trade", "Auction", "Edit", "Delete");

            // Handle the selected option
            switch (actionSheet)
            {
                case "Stop Selling":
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
                    await Navigation.PushAsync(new SellEditPage(selectedCollection));
                    break;
                case "Delete":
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
                        // Refresh the collection view
                        OnAppearing();
                    }
                    break;
            }
        }
        private async void SellPlusButton_Clicked(object sender, EventArgs e)
		{
            await Navigation.PushAsync(new SellAddPage());
        }
    }
}