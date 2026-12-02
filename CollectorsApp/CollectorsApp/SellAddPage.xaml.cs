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
    public partial class SellAddPage : ContentPage
    {
        private byte[] imageArray;
        public SellAddPage()
        {
            InitializeComponent();
        }
        private void SellCreateImageUrlEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
            // get the URL from the entry
            string imageUrl = SellCreateImageUrlEntry.Text;

            // create an ImageSource object from the URL
            ImageSource imageSource = ImageSource.FromUri(new Uri(imageUrl));

            // set the Source property of the ResultImage image view to the ImageSource object
            ResultImage.Source = imageSource;
        }

        private async void SellCreatePickImageButton_Clicked(object sender, EventArgs e)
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
        private async void SellCreateCaptureImageButton_Clicked(object sender, EventArgs e)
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
        private async void SellCreateButton_Clicked(object sender, EventArgs e)
        {
            Login login = new Login();
            Collection collection = new Collection();
            collection.Seller = login.Username;
            collection.Title = SellCreateTitleEntry.Text;
            collection.Description = SellCreateDescriptionEntry.Text;
            collection.Category = (string)SellCreateCategoryPicker.SelectedItem;
            collection.NumberOfItems = int.Parse(SellCreateNumberOfItemsEntry.Text);
            collection.Price = decimal.Parse(SellCreatePriceEntry.Text);
            collection.Image = imageArray;
            collection.ImageUrl = SellCreateImageUrlEntry.Text;
            collection.OnSale = true;
            collection.WillingToTrade = SellCreateWillingToTradeCheckbox.IsChecked;
            collection.Auction = SellCreateAddToAuctionCheckbox.IsChecked;
            collection.Date = DateTime.Now;

            SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation);
            sQLiteConnection.CreateTable<Collection>();
            int insertedRows = sQLiteConnection.Insert(collection);
            sQLiteConnection.Close();

            await DisplayAlert("Collection created", "The collection has been successfully added to the Sell Page", "OK");
            await Navigation.PopAsync();
        }
    }
}