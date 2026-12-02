using CollectorsApp.Model;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace CollectorsApp
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyCollectionEditPage : ContentPage
    {
        Collection collection;
        private byte[] imageArray;
        public MyCollectionEditPage(Collection collection)
        {
            InitializeComponent();
            // Store the passed collection object in a field for later use
            this.collection = collection;

            // Populate the page's fields with the current values of the collection
            MyCollectionEditTitleEntry.Text = collection.Title;
            MyCollectionEditDescriptionEntry.Text = collection.Description;
            MyCollectionEditCategoryPicker.SelectedItem = collection.Category;
            MyCollectionEditNumberOfItemsEntry.Text = collection.NumberOfItems.ToString();
            MyCollectionEditPriceEntry.Text = collection.Price.ToString();
            MyCollectionEditImageUrlEntry.Text = collection.ImageUrl;
            ResultImage.Source = ImageSource.FromStream(() => new MemoryStream(collection.Image));
            MyCollectionEditSellCheckbox.IsChecked = collection.OnSale;
            MyCollectionEditWillingToTradeCheckbox.IsChecked = collection.WillingToTrade;
            MyCollectionEditAddToAuctionCheckbox.IsChecked = collection.Auction;
        }
        private void MyCollectionEditImageUrlEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
            // get the URL from the entry
            string imageUrl = MyCollectionEditImageUrlEntry.Text;

            // create an ImageSource object from the URL
            ImageSource imageSource = ImageSource.FromUri(new Uri(imageUrl));

            // set the Source property of the ResultImage image view to the ImageSource object
            ResultImage.Source = imageSource;
        }
        private async void MyCollectionEditPickImageButton_Clicked(object sender, EventArgs e)
        {
            var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Please pick an image"
            });
            if (result != null)
            {
                // convert the picked image to a byte array
                using (var stream = await result.OpenReadAsync())
                {
                    imageArray = new byte[stream.Length];
                    await stream.ReadAsync(imageArray, 0, (int)stream.Length);
                }

                // set the Source property of the ResultImage image view to the ImageSource object
                ResultImage.Source = ImageSource.FromStream(() => new MemoryStream(imageArray));
            }
        }
        private async void MyCollectionEditCaptureImageButton_Clicked(object sender, EventArgs e)
        {
            var result = await MediaPicker.CapturePhotoAsync();
            if (result != null)
            {
                // convert the captured image to a byte array
                using (var stream = await result.OpenReadAsync())
                {
                    imageArray = new byte[stream.Length];
                    await stream.ReadAsync(imageArray, 0, (int)stream.Length);
                }

                // set the Source property of the ResultImage image view to the ImageSource object
                ResultImage.Source = ImageSource.FromStream(() => new MemoryStream(imageArray));
            }
        }
        private async void MyCollectionEditButton_Clicked(object sender, EventArgs e)
        {
            Login login = new Login();
            int updatedRows;
            collection.Seller = login.Username;
            collection.Title = MyCollectionEditTitleEntry.Text;
            collection.Description = MyCollectionEditDescriptionEntry.Text;
            collection.Category = (string)MyCollectionEditCategoryPicker.SelectedItem;
            collection.NumberOfItems = int.Parse(MyCollectionEditNumberOfItemsEntry.Text);
            collection.Price = decimal.Parse(MyCollectionEditPriceEntry.Text);
            collection.ImageUrl = MyCollectionEditImageUrlEntry.Text;
            collection.Image = imageArray;
            collection.OnSale = MyCollectionEditSellCheckbox.IsChecked;
            collection.WillingToTrade = MyCollectionEditWillingToTradeCheckbox.IsChecked;
            collection.Auction = MyCollectionEditAddToAuctionCheckbox.IsChecked;
            collection.Date = DateTime.Now;

            using (SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation))
            {
                sQLiteConnection.CreateTable<Collection>();
                updatedRows = sQLiteConnection.Update(collection);
            }
            await Navigation.PopAsync();
        }
    }
}