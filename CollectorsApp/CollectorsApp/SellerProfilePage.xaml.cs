using Android.Media;
using CollectorsApp.Model;
using SQLite;
using System;
using System.Collections;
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
    public partial class SellerProfilePage : ContentPage
    {
        Collection collection;
        private string SellerUsername;
        public SellerProfilePage(string SellerUsername)
        {
            InitializeComponent();
            this.SellerUsername = SellerUsername;
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
            {
                sQLiteConnection.CreateTable<Collection>();
                var collections = sQLiteConnection.Table<Collection>()
                                                 .Where(c => c.Seller == SellerUsername)
                                                 .ToList();
                SellerProfileCollectionView.ItemsSource = collections;

                // Retrieve the seller's information from the database
                var seller = sQLiteConnection.Table<Collection>().Where(s => s.Seller == SellerUsername).FirstOrDefault();

                // Retrieve the login object corresponding to the current seller
                var login = sQLiteConnection.Table<Login>().Where(l => l.Username == SellerUsername).FirstOrDefault();

                // Assign the seller's information to the controls
                SellerProfileUsernameLabel.Text = seller.Seller;
                SellerProfileEmailAddressLabel.Text = login.EmailAddress;
            }
        }
        private async void SellerProfileCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCollection = SellerProfileCollectionView.SelectedItem as Collection;
            if (selectedCollection != null)
            {
                await Navigation.PushAsync(new BuyDetailPage(selectedCollection));
            }
        }
    }
}