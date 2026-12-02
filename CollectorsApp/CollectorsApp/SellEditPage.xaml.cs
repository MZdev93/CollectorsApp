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
    public partial class SellEditPage : ContentPage
    {
        Collection collection;
        private byte[] imageArray;
        public SellEditPage(Collection collection)
        {
            InitializeComponent();
            this.collection = collection;
        }
        private void SellEditImageUrlEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
            // get the URL from the entry
            string imageUrl = SellEditImageUrlEntry.Text;

            // Edit an ImageSource object from the URL
            ImageSource imageSource = ImageSource.FromUri(new Uri(imageUrl));

            // set the Source property of the ResultImage image view to the ImageSource object
            ResultImage.Source = imageSource;
        }
        private async void SellEditPickImageButton_Clicked(object sender, EventArgs e)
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
        private async void SellEditCaptureImageButton_Clicked(object sender, EventArgs e)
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
        private async void SellEditButton_Clicked(Object sender, EventArgs e)
        {
            Login login = new Login();
            int updatedRows;
            collection.Seller = login.Username;
            collection.Title = SellEditTitleEntry.Text;
            collection.Description = SellEditDescriptionEntry.Text;
            collection.Category = (string)SellEditCategoryPicker.SelectedItem;
            collection.NumberOfItems = int.Parse(SellEditNumberOfItemsEntry.Text);
            collection.Price = decimal.Parse(SellEditPriceEntry.Text);
            collection.Image = imageArray;
            collection.ImageUrl = SellEditImageUrlEntry.Text;
            collection.OnSale = true;
            collection.WillingToTrade = SellEditWillingToTradeCheckbox.IsChecked;
            collection.Auction = SellEditAddToAuctionCheckbox.IsChecked;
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