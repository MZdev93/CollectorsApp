using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Xamarin.Forms;

namespace CollectorsApp
{
	class FlyoutItemPage
	{
		public string Title { get; set; }
		public string IconSource { get; set; }
		public Type TargetPage { get; set; }
	}
}