using LAMPOSE.Utilities;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Food_Module
{
    public partial class Confirmed
    {
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Parameter] public string ParaId2 { get; set; }
        public int Orderid { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await Task.Delay(2000);
            Orderid = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId2));
            var OrderId = EncodeAndDecode.EncodeTo64(Orderid.ToString());
            NavigationManager.NavigateTo($"/FoodTrack/{OrderId}");

        }
    }
}
