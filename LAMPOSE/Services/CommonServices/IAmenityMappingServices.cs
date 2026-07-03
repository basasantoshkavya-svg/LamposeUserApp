using LAMPOSE.ViewModels.CommonViewModels;

namespace LAMPOSE.Services.CommonServices
{
    public interface IAmenityMappingServices
    {
        Task<Amenity_MappingViewModels> Get_AMENITYMAPPING_BYID(int ID);
        Task<IList<Amenity_MappingViewModels>> GetListOf_AMENITYMAPPING(int ENTITY_ID);
    }
}

