namespace App.RazorPages.Viewmodels
{
    /// <summary>
    /// ViewModel representing a product card for e-commerce homepage display
    /// </summary>
    public class ProductViewModel
    {
        /// <summary>
        /// Unique identifier for the product
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Product title/name
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// URL link to the product image
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Current price of the product
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Original price before discount (optional)
        /// Used to show strikethrough pricing for discounted items
        /// </summary>
        public decimal? OldPrice { get; set; }

        /// <summary>
        /// Shows a green "NEW" badge if true
        /// </summary>
        public bool IsNew { get; set; }

        /// <summary>
        /// Shows a red "SALE" badge if true
        /// </summary>
        public bool IsOnSale { get; set; }

        /// <summary>
        /// Shows a black "OUT OF STOCK" label over the product image
        /// </summary>
        public bool IsOutOfStock { get; set; }

        public int Stock { get; set; }

        /// <summary>
        /// Star rating from 1 to 5 (displayed as ★★★★★)
        /// </summary>
        public int Rating { get; set; } = 5;        /// <summary>
        /// Product URL for navigation
        /// </summary>
        public string ProductUrl { get; set; } = "#";

        /// <summary>
        /// Product category for filtering
        /// </summary>
        public string Category { get; set; } = "All";

        /// <summary>
        /// Calculates the discount percentage if OldPrice is available
        /// </summary>
        public int? DiscountPercentage
        {
            get
            {
                if (OldPrice.HasValue && OldPrice.Value > 0 && Price < OldPrice.Value)
                {
                    return (int)Math.Round(((OldPrice.Value - Price) / OldPrice.Value) * 100);
                }
                return null;
            }
            set
            {

            } 
        }

        /// <summary>
        /// Generates star rating display string
        /// </summary>
        public string StarRatingDisplay
        {
            get
            {
                var filledStars = new string('★', Math.Max(0, Math.Min(5, Rating)));
                var emptyStars = new string('☆', 5 - Math.Max(0, Math.Min(5, Rating)));
                return filledStars + emptyStars;
            }
        }

        public string Slug { get; set; }
    }

    /// <summary>
    /// ViewModel for a collection of products (e.g., for product grid display)
    /// </summary>
    public class ProductListViewModel
    {
        public List<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();
        public string SectionTitle { get; set; } = "Featured Products";
        public bool ShowGrid { get; set; } = true;
    }
}
