namespace LAMPOSE.ViewModels.CommonViewModels
{
    public class FavouritesViewModels
    {
        public int Favourites_id { get; set; }
        public int user_id { get; set; }
        public int module_id { get; set; }
        public int Reference_id { get; set; }
        public int Reference_type_id { get; set; }
        public int STATUS { get; set; }
        public string PROPERTY_NAME { get; set; } = "";
        public string ADDRESS { get; set; } = "";
        public decimal MIN_PRICE { get; set; }
        public decimal AVERAGE_RATING { get; set; }
        public int favstatus { get; set; }
        public List<ImageMasterViewModels> Images { get; set; }
    }
}
