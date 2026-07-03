using LAMPOSE.ViewModels.StayInViewModels;

namespace LAMPOSE.Services.StayInServices
{
    public interface IPropertyTypeMasterServices
    {
        Task<bool> AddUpdate_PropertyType(PropertyTypeMasterViewModels PropertyTypeVM);
        Task<PropertyTypeMasterViewModels> GetPropertyTypeById(int PROPERTY_TYPE_ID);
        Task<bool> DeletePropertyType(int PROPERTY_TYPE_ID, int USER_ID);
        Task<IList<PropertyTypeMasterViewModels>> GetPROPERTY_TYPE_DD();
        Task<IList<PropertyTypeMasterViewModels>> GetPropertyTypeList();
    }
}
