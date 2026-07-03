namespace LAMPOSE.ViewModels.CommonViewModels
{
    public class BannersViewModels
    {
        public int BANNER_ID { get; set; }
        public string BANNER_TITLE { get; set; }
        public string BANNER_SUBTITLE { get; set; }
        public string BANNER_IMAGE { get; set; }
        public string BANNER_TYPE { get; set; }
        public string LINK_TYPE { get; set; }
        public int LINK_ID { get; set; }
        public int DISPLAY_ORDER { get; set; }
        public DateTime VALID_FROM { get; set; }
        public DateTime VALID_TO { get; set; }
    }
}
