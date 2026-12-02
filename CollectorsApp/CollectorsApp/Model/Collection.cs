using SQLite;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Xamarin.Forms;

namespace CollectorsApp.Model
{
    public class Collection
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Seller { get; set; }
        public byte[] Image { get; set; }
        public string ImageUrl { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public int NumberOfItems { get; set; }
        public decimal Price { get; set; }
        public bool WillingToTrade { get; set; }
        public bool Auction { get; set; }
        public bool OnSale { get; set; }
        public bool Favorited { get; set; }
        public bool RecentlyViewed { get; set; }
        public bool Sold { get; set; }
        public int Views { get; set; }
        public int AmountOfBuyers { get; set; }
        public string Buyer { get; set; }
    }
}
