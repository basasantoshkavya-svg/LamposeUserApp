using LAMPOSE.ViewModels.CommonViewModels;

namespace LAMPOSE.Services.CommonServices
{
    public interface IImageMasterServices
    {
        Task<IList<ImageMasterViewModels>> GETLIST_IMAGES_MASTER(int PROPERTY_ID);

    }
}
