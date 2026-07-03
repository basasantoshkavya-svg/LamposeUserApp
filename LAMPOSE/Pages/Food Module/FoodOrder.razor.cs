using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;
using System.Threading;

namespace LAMPOSE.Pages.Food_Module
{
    public partial class FoodOrder
    {
        OrderMasterViewModels OrderMasterVM = new OrderMasterViewModels();
        public List<OrderItemsViewModels> GridData = new List<OrderItemsViewModels>();

        [Inject] IOrderStatusServices OrderStatusServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Parameter] public string ParaId2 { get; set; }
        private System.Threading.Timer? apiTimer;

        public int Orderid { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Orderid = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId2));
            await OrderBy(Orderid);
            await GETLIST_ORDER_ITEMS(Orderid);
            StartApiPolling();


        }
        public void Back()
        {
            var OrderId = EncodeAndDecode.EncodeTo64(Orderid.ToString());

            NavigationManager.NavigateTo($"/FoodTrack/{OrderId}");
        }
        public async Task OrderBy(int ORDER_ID)
        {
            var result = await OrderStatusServices.GetOrderMaster_ById(ORDER_ID);
            if (result != null)
            {
                OrderMasterVM = result;
            }

            StateHasChanged();
        }
        public async Task GETLIST_ORDER_ITEMS(int ORDER_ID)
        {
            var result = await OrderStatusServices.GETLIST_ORDER_ITEMS(ORDER_ID);
            foreach (var item in result)
            {

                GridData.Add(new OrderItemsViewModels()
                {
                    ORDER_ITEM_ID = item.ORDER_ITEM_ID,
                    ORDER_ID = item.ORDER_ID,
                    MENU_ITEM_ID = item.MENU_ITEM_ID,
                    ITEM_NAME = item.ITEM_NAME,
                    QUANTITY = item.QUANTITY,
                    ITEM_PRICE = item.ITEM_PRICE,
                    TOTAL_PRICE = item.TOTAL_PRICE,
                    SPECIAL_INSTRUCTIONS = item.SPECIAL_INSTRUCTIONS,


                });

                StateHasChanged();
            }
        }
        private void StartApiPolling()
        {
            apiTimer = new System.Threading.Timer(async _ =>
            {
                await OrderBy(Orderid);

                await InvokeAsync(StateHasChanged);

            }, null, 0, 10000);
        }
    }
}

