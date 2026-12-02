using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace CollectorsApp.Cocktail
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class CocktailPage : ContentPage
	{
		public CocktailPage ()
		{
			InitializeComponent ();
		}

        private async void CocktailSearchButton_Clicked(object sender, EventArgs e)
        {
            var cocktails = await CocktailLogic.GetCocktailsByName(CocktailNameEntry.Text);
            CocktailListview.ItemsSource = cocktails;
        }
    }
}