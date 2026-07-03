namespace LAMPOSE.ViewModels.CommonViewModels
{
    public class FiltersViewModels
    {
        public int Id { get; set; }
        public int Value { get; set; }
        public int Value2 { get; set; }
        public string Lable { get; set; }
        public string Lable2 { get; set; }
    }

    public class HostelFiltersAndListViewModel
    {
        public IList<FiltersViewModels> FilterHeaders { get; set; } = new List<FiltersViewModels>();
        public IList<FiltersViewModels> GenderFilters { get; set; } = new List<FiltersViewModels>();
        public IList<FiltersViewModels> SharingFilters { get; set; } = new List<FiltersViewModels>();
        public IList<FiltersViewModels> PriceFilters { get; set; } = new List<FiltersViewModels>();

        //public IList<PropertyMasterViewModels> PropertyMasterList { get; set; } = new List<PropertyMasterViewModels>();

        //public int TotalCount { get; set; }
    }
}
