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
    public partial class RecentsBuyPage : ContentPage
    {
        Collection collection;
        public RecentsBuyPage()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
            {
                sQLiteConnection.CreateTable<Collection>();
                var collections = sQLiteConnection.Table<Collection>().Where(c => c.RecentlyViewed == true).ToList();
                RecentsBuyCollectionView.ItemsSource = collections;
            }
        }
        private async void RecentsBuyCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCollection = RecentsBuyCollectionView.SelectedItem as Collection;
            if (selectedCollection != null)
            {
                await Navigation.PushAsync(new BuyDetailPage(selectedCollection));
            }
        }
        private async void RecentsBuyThreeDotsButton_Tapped(object sender, EventArgs e)
        {
            Collection selectedCollection = (Collection)RecentsBuyCollectionView.SelectedItem;

            // Check if the selected collection is null
            if (selectedCollection == null)
            {
                // Show an alert to inform the user that no collection is selected
                await DisplayAlert("Error", "No collection is selected", "OK");
                return;
            }

            // Display the drop-down menu
            var actionSheet = await DisplayActionSheet("Options", "Cancel", null, "Buy", "Trade", "Favourite", "Message Seller");

            // Handle the selected option
            switch (actionSheet)
            {
                case "Buy":

                    break;
                case "Trade":

                    break;
                case "Favourite":
                    collection.Favorited = true;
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
                    break;
                case "Message Seller":

                    break;
            }
        }
        private async void ClearRecentsButton_Clicked(object sender, EventArgs e)
        {
            var result = await DisplayAlert("Clear", "Are you sure you want to clear the Recents menu?", "Yes", "No");
            if (result)
            {
                // Reset the RecentlyViewed boolean of all collections to false
                using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
                {
                    sQLiteConnection.CreateTable<Collection>();
                    var collections = sQLiteConnection.Table<Collection>().ToList();

                    foreach (var collection in collections)
                    {
                        collection.RecentlyViewed = false;
                        sQLiteConnection.Update(collection);
                    }
                }
            }
            // Refresh the RecentsBuyPage
            OnAppearing();
        }
        private void RecentsBuySortAndFilterButton_Clicked(object sender, EventArgs e)
        {
            SortAndFilterPicker.IsVisible = true;
            SortAndFilterPicker.Focus();
        }
        private void RecentsBuySortAndFilterPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Store the original list of collections in a variable
            var originalCollections = RecentsBuyCollectionView.ItemsSource as IEnumerable<Collection>;

            // Get the selected item from the picker
            var picker = (Picker)sender;
            var selectedItem = picker.SelectedItem.ToString();

            // Sort and filter the collections
            IEnumerable<Collection> sortedAndFilteredCollections = null;
            switch (selectedItem)
            {
                case "Sort by Title (Ascending)":
                    // Sort the items by title in ascending order
                    sortedAndFilteredCollections = originalCollections.OrderBy(i => i.Title).ToList();
                    break;
                case "Sort by Title (Descending)":
                    // Sort the items by title in descending order
                    sortedAndFilteredCollections = originalCollections.OrderByDescending(i => i.Title).ToList();
                    break;
                case "Sort by Date (Newest First)":
                    // Sort the items by date in descending order
                    sortedAndFilteredCollections = originalCollections.OrderByDescending(i => i.Date).ToList();
                    break;
                case "Sort by Date (Oldest First)":
                    // Sort the items by date in ascending order
                    sortedAndFilteredCollections = originalCollections.OrderBy(i => i.Date).ToList();
                    break;
                case "Sort by Price (Low to High)":
                    // Sort the items by price in ascending order
                    sortedAndFilteredCollections = originalCollections.OrderBy(i => i.Price).ToList();
                    break;
                case "Sort by Price (High to Low)":
                    // Sort the items by price in descending order
                    sortedAndFilteredCollections = originalCollections.OrderByDescending(i => i.Price).ToList();
                    break;
                case "Sort by Views (Low to High)":
                    // Sort the items by views in ascending order
                    sortedAndFilteredCollections = originalCollections.OrderBy(i => i.Views).ToList();
                    break;
                case "Sort by Views (High to Low)":
                    // Sort the items by views in descending order
                    sortedAndFilteredCollections = originalCollections.OrderByDescending(i => i.Views).ToList();
                    break;
                case "All":
                    // Don't apply any sorting or filtering, just show all items
                    sortedAndFilteredCollections = originalCollections;
                    break;
                case "Cards":
                    // Filter the items to only show those that have a category of "Cards"
                    sortedAndFilteredCollections = originalCollections.Where(i => i.Category == "Cards").ToList();
                    break;
                case "Coins":
                    // Filter the items to only show those that have a category of "Coins"
                    sortedAndFilteredCollections = originalCollections.Where(i => i.Category == "Coins").ToList();
                    break;
                case "Postage Stamps":
                    // Filter the items to only show those that have a category of "Postage Stamps"
                    sortedAndFilteredCollections = originalCollections.Where(i => i.Category == "Postage Stamps").ToList();
                    break;
                case "Toys":
                    // Filter the items to only show those that have a category of "Toys"
                    sortedAndFilteredCollections = originalCollections.Where(i => i.Category == "Toys").ToList();
                    break;
                case "Other":
                    // Filter the items to only show those that have a category of "Other"
                    sortedAndFilteredCollections = originalCollections.Where(i => i.Category == "Other").ToList();
                    break;
            }

            // Set the sorted and filtered items as the items source of the collection view
            RecentsBuyCollectionView.ItemsSource = sortedAndFilteredCollections;

            // Hide the picker
            SortAndFilterPicker.IsVisible = false;
        }

        private async void RecentsBuySearchButton_Clicked(object sender, EventArgs e)
        {
            // Get the list of collections
            var collections = RecentsBuyCollectionView.ItemsSource as List<Collection>;

            // Navigate to the SearchPage and pass the list of collections as a parameter
            await Navigation.PushAsync(new SearchPage(collections));
        }
    }
}