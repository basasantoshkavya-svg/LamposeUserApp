using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Profile
{
    public partial class FAQ
    {
        [Inject] public NavigationManager NavigationManager { get; set; }
        public void back()
        {
            NavigationManager.NavigateTo($"/Profile");
        }
    }
}
