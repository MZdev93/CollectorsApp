using CollectorsApp.Model;
using Java.Util;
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
    public partial class SearchPage : ContentPage
    {
        private List<Collection> collections;
        public SearchPage(List<Collection> collections)
        {
            InitializeComponent();

            // Store the list of collections in the class-level field
            this.collections = collections;
        }

        private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Get the search text
            string searchText = e.NewTextValue;

            // Filter the collections based on the search text
            var filteredCollections = collections.Where(c => c.Title.Contains(searchText)
                                                           || c.Category.Contains(searchText)
                                                           || c.Seller.Contains(searchText)
                                                           || c.Description.Contains(searchText)).ToList();

            // Update the search results collection view
            SearchResultsCollectionView.ItemsSource = filteredCollections;
        }

        private async void SearchResultsCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCollection = SearchResultsCollectionView.SelectedItem as Collection;
            if (selectedCollection != null)
            {
                await Navigation.PushAsync(new BuyDetailPage(selectedCollection));
            }
        }
        private void SearchSortAndFilterButton_Clicked(object sender, EventArgs e)
        {
            SortAndFilterPicker.IsVisible = true;
            SortAndFilterPicker.Focus();
        }
        private void SearchSortAndFilterPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Store the original list of collections in a variable
            var originalCollections = SearchResultsCollectionView.ItemsSource as IEnumerable<Collection>;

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
            SearchResultsCollectionView.ItemsSource = sortedAndFilteredCollections;

            // Hide the picker
            SortAndFilterPicker.IsVisible = false;
        }
    }
}