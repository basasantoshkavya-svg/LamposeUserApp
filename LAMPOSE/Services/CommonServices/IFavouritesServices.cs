using LAMPOSE.ViewModels.CommonViewModels;

namespace LAMPOSE.Services.CommonServices
{
    public interface IFavouritesServices
    {
        Task<bool> ADDUPDATE_Favourites(FavouritesViewModels favouritevm);
        Task<FavouritesViewModels> FAVOURITE_BY_ID(int Favourites_id);
        Task<IList<FavouritesViewModels>> GETLIST_Favourites(int USER_ID, int MODULE_ID, int Reference_id, int Reference_type_id);

    }
}
