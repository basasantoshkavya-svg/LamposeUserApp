namespace LAMPOSE.ViewModels.StayInViewModels
{
    public class StayTypeViewModels
    {
        public int STAY_TYPE_ID { get; set; }
        public int MF_ID { get; set; }
        public int DURATION_DAYS { get; set; }
        public int DURATION_MONTHS { get; set; }
    }
    public class DropDownViewModels
    {
        public int Id { get; set; }
        public string Value { get; set; }
        public string Value2 { get; set; }

        public string Lable { get; set; }
        public string Lable2 { get; set; }
    }
}
