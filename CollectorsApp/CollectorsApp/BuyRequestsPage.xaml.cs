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
    public partial class BuyRequestsPage : ContentPage
    {
        public BuyRequestsPage()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();

            using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
            {
                sQLiteConnection.CreateTable<Collection>();
                var buyRequests = sQLiteConnection.Table<Collection>().Where(c => c.Buyer == "username").ToList();
                BuyRequestsCollectionView.ItemsSource = buyRequests;
            }
        }

        private async void BuyRequestsAcceptButton_Clicked(object sender, EventArgs e)
        {
            // Get the selected item from the collection view
            var selectedItem = BuyRequestsCollectionView.SelectedItem as Collection;

            // Confirm the acceptance of the buy request with the user
            var confirm = await DisplayAlert("Accept Buy Request", "Are you sure you want to accept this buy request?", "Yes", "No");

            if (confirm) 
            { 

                // Update the Sold property to true
                selectedItem.Sold = true;

                // Update the collection in the database
                using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
                {
                    sQLiteConnection.CreateTable<Collection>();
                    int updatedRows = sQLiteConnection.Update(selectedItem);
                    sQLiteConnection.Close();

                    if (updatedRows > 0)
                    {
                        // Refresh the ItemsSource of the collection view
                        var buyRequests = sQLiteConnection.Table<Collection>().Where(c => c.Buyer == "username").ToList();
                        BuyRequestsCollectionView.ItemsSource = buyRequests;

                        // Show a success message
                        await DisplayAlert("Sale Completed", "The sale has been completed successfully", "OK");
                    }
                    else
                    {
                        // Show an error message
                        await DisplayAlert("Error", "An error occurred while completing the sale", "OK");
                    }
                }
            }
        }
        private async void BuyRequestsDeclineButton_Clicked(object sender, EventArgs e)
        {
            // Get the selected item from the collection view
            var selectedItem = BuyRequestsCollectionView.SelectedItem as Collection;

            // Confirm the decline of the buy request with the user
            var confirm = await DisplayAlert("Decline Buy Request", "Are you sure you want to decline this buy request?", "Yes", "No");

            if (confirm)
            {
                // Remove the item from the database
                using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
                {
                    sQLiteConnection.CreateTable<Collection>();
                    int deletedRows = sQLiteConnection.Delete(selectedItem);
                    sQLiteConnection.Close();

                    if (deletedRows > 0)
                    {
                        // Refresh the ItemsSource of the collection view
                        var buyRequests = sQLiteConnection.Table<Collection>().Where(c => c.Buyer == "username").ToList();
                        BuyRequestsCollectionView.ItemsSource = buyRequests;

                        // Show a success message
                        await DisplayAlert("Buy Request Declined", "The buy request has been declined successfully", "OK");
                    }
                    else
                    {
                        // Show an error message
                        await DisplayAlert("Error", "An error occurred while declining the buy request", "OK");
                    }
                }
            }

        }

        private async void BuyRequestsCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            {
                // Get the selected item from the collection view
                var selectedItem = BuyRequestsCollectionView.SelectedItem as Collection;

                // Check if an item was actually selected
                if (selectedItem != null)
                {
                    // Navigate to the MyCollectionDetailPage and pass the selected item as a parameter
                    await Navigation.PushAsync(new MyCollectionDetailPage(selectedItem));
                }
            }
        }
    }
}