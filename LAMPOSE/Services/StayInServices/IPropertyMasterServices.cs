using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using System.Data;

namespace LAMPOSE.Services.StayInServices
{
    public interface IPropertyMasterServices
    {
        Task<bool> ADDUPDATE_PROPERTYMASTER(PropertyMasterViewModels PropertyMasterVM, DataTable objAmenity_MappingViewModels, DataTable objRoomType);
        Task<PropertyMasterViewModels> GetProperty_MasterById(int PROPERTY_ID);
        Task<bool> DeleteProperty_Master(int PROPERTY_ID, int USER_ID);
        Task<IList<PropertyMasterViewModels>> GetProperty_MasterList(int USER_ID , int PROPERTY_TYPE_ID);


        Task<IList<PropertyMasterViewModels>> Property_Master_Filter_List(int USER_ID, int PROPERTY_TYPE_ID, string GenderTypes, string RoomTypeIds, string MinPrice, string MaxPrice, string SearchText);
        Task<HostelFiltersAndListViewModel> GET_HOSTEL_FILTERS_AND_LIST(string GenderTypes, string RoomTypeIds, decimal? MinPrice, decimal? MaxPrice);

    }
}
