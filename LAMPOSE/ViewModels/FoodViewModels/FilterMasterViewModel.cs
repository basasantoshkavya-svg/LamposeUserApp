namespace LAMPOSE.ViewModels.FoodViewModels
{
    public class FilterMasterViewModel
    {

        public int FILTER_MASTER_ID { get; set; }

        public string FILTER_NAME { get; set; }

        public int DISPLAY_ORDER { get; set; }

        public int ACTIVE { get; set; }

        public string STATUS { get; set; }

        public int CREATED_BY { get; set; }

        public DateTime CREATED_DATE { get; set; }

        public int UPDATED_BY { get; set; }

        public DateTime? UPDATED_DATE { get; set; }

    }
    public class FilterItemsViewModel
    {
        public int FILTER_ITEM_ID { get; set; }

        public int FILTER_MASTER_ID { get; set; }

        public string FILTER_ITEM_NAME { get; set; }

        public string FILTER_VALUE { get; set; }

        public int DISPLAY_ORDER { get; set; }

        public int ACTIVE { get; set; }

        public string STATUS { get; set; }

        public int CREATED_BY { get; set; }

        public DateTime CREATED_DATE { get; set; }

        public int UPDATED_BY { get; set; }

        public DateTime? UPDATED_DATE { get; set; }
    }

}
