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
	public partial class ImagePage : ContentPage
	{
		public ImagePage (ImageSource source)
		{
			InitializeComponent ();
            // Create the image view
            var image = new Image
            {
                Source = source,
                Aspect = Aspect.AspectFit
            };

            // Set the content of the page to the image view
            Content = image;
        }
	}
}