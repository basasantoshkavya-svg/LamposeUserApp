namespace LAMPOSE.ViewModels.FoodViewModels
{
    public class CartMasterViewModels
    {
        public int CART_ID { get; set; } = 1;
        public int USER_ID { get; set; } = 1;
        public int RESTAURANT_ID { get; set; } = 1;

    }

    public  class CartItemsViewModels
    {
        public int CART_ITEM_ID { get; set; }
        public int CART_ID { get; set; }
        public int ITEM_ID { get; set; }
        public int VARIANT_ID { get; set; }
        public int QUANTITY { get; set; }
        public decimal ITEM_PRICE { get; set; }
        public decimal ITEM_TOTAL { get; set; }
        public string ITEM_NAME { get; set; } = "";
        public int USER_ID { get; set; }
        public int RestIdCartReplace { get; set; }

    }
    public class objCartItemsViewModels
    {
        public int CART_ITEM_ID { get; set; }
        public int CART_ID { get; set; }
        public int ITEM_ID { get; set; }
        public int VARIANT_ID { get; set; }
        public int QUANTITY { get; set; }
        public decimal ITEM_PRICE { get; set; }

    }
}

