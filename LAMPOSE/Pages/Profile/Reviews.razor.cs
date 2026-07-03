using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Profile
{
    public partial class Reviews
    {
        [Inject] public NavigationManager NavigationManager { get; set; }
        public void Back()
        {
            NavigationManager.NavigateTo("/Stay_Dashboard");
        }
    }
}
