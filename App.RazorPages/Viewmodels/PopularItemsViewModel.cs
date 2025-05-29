namespace App.RazorPages.Viewmodels
{
    public class PopularItemsViewModel
    {
        public List<PopularItem> Items { get; set; } = new List<PopularItem>();
    }

    public class PopularItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string ShopUrl { get; set; }
        public string AosDelay { get; set; }
    }
}
