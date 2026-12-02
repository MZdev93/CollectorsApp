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
    public partial class TrendingBuyPage : ContentPage
    {
        Collection collection;
        public TrendingBuyPage()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
            {
                sQLiteConnection.CreateTable<Collection>();
                // Retrieve the collections from the database, sorted by views in descending order
                var collections = sQLiteConnection.Table<Collection>().OrderByDescending(c => c.Views).ToList();

                collections = collections.Where(c => c.OnSale).ToList();

                TrendingBuyCollectionView.ItemsSource = collections;
            }
        }
        private async void TrendingBuyCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCollection = TrendingBuyCollectionView.SelectedItem as Collection;
            if (selectedCollection != null)
            {
                await Navigation.PushAsync(new BuyDetailPage(selectedCollection));
            }
        }
        private async void TrendingBuyThreeDotsButton_Tapped(object sender, EventArgs e)
        {
            Collection selectedCollection = (Collection)TrendingBuyCollectionView.SelectedItem;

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
        private void TrendingBuySortAndFilterButton_Clicked(object sender, EventArgs e)
        {
            SortAndFilterPicker.IsVisible = true;
            SortAndFilterPicker.Focus();
        }
        private void TrendingBuySortAndFilterPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Store the original list of collections in a variable
            var originalCollections = TrendingBuyCollectionView.ItemsSource as IEnumerable<Collection>;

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
            TrendingBuyCollectionView.ItemsSource = sortedAndFilteredCollections;

            // Hide the picker
            SortAndFilterPicker.IsVisible = false;
        }

        private async void TrendingBuySearchButton_Clicked(object sender, EventArgs e)
        {
            // Get the list of collections
            var collections = TrendingBuyCollectionView.ItemsSource as List<Collection>;

            // Navigate to the SearchPage and pass the list of collections as a parameter
            await Navigation.PushAsync(new SearchPage(collections));
        }
    }
}