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
using static SQLite.SQLite3;

namespace CollectorsApp
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyCollectionAddPage : ContentPage
    {
        private byte[] imageArray;
        public MyCollectionAddPage()
        {
            InitializeComponent();
        }
        private void MyCollectionCreateImageUrlEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
            // get the URL from the entry
            string imageUrl = MyCollectionCreateImageUrlEntry.Text;

            // create an ImageSource object from the URL
            ImageSource imageSource = ImageSource.FromUri(new Uri(imageUrl));

            // set the Source property of the ResultImage image view to the ImageSource object
            ResultImage.Source = imageSource;
        }

        private async void MyCollectionPickImageButton_Clicked(object sender, EventArgs e)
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
        private async void MyCollectionCaptureImageButton_Clicked(object sender, EventArgs e)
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
        private async void MyCollectionCreateButton_Clicked(object sender, EventArgs e)
        {   Login login= new Login();
            Collection collection = new Collection();
            collection.Seller = login.Username;
            collection.Title = MyCollectionCreateTitleEntry.Text;
            collection.Description = MyCollectionCreateDescriptionEntry.Text;
            collection.Category = (string)MyCollectionCreateCategoryPicker.SelectedItem;
            collection.NumberOfItems = int.Parse(MyCollectionCreateNumberOfItemsEntry.Text);
            collection.Price = decimal.Parse(MyCollectionCreatePriceEntry.Text);
            collection.Image = imageArray;
            collection.ImageUrl = MyCollectionCreateImageUrlEntry.Text;
            collection.OnSale = MyCollectionCreateSellCheckbox.IsChecked;
            collection.WillingToTrade = MyCollectionCreateWillingToTradeCheckbox.IsChecked;
            collection.Auction = MyCollectionCreateAddToAuctionCheckbox.IsChecked;
            collection.Date = DateTime.Now;
            

            SQLiteConnection sQLiteConnection = new SQLiteConnection(App.DatabaseLocation);
            sQLiteConnection.CreateTable<Collection>();
            int insertedRows = sQLiteConnection.Insert(collection);
            sQLiteConnection.Close();

            await DisplayAlert("Collection created", "The collection has been successfully added to My Collection", "OK");
            await Navigation.PopAsync();
        }
    }
}