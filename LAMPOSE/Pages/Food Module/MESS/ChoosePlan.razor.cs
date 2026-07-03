using Blazored.LocalStorage;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.FoodViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Food_Module.MESS
{
    public partial class ChoosePlan
    {
        RestaurantUserViewModels RestaurantVm = new RestaurantUserViewModels();
        UserSubcriptionViewModels UserSub = new UserSubcriptionViewModels();
        MessSubViewModels MessVm = new MessSubViewModels();

        public List<MessSubViewModels> GridData = new List<MessSubViewModels>();
        [Inject] public NavigationManager NavigationManager { get; set; }

        [Inject] IRestaurantUserServices RestaurantUserServices { get; set; }
        [Inject] IMessSubServices MessSubServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] NavigationManager Navigation { get; set; }
        [Parameter] public string ParaId { get; set; }
        [Parameter] public string RTypeId { get; set; }
        [Parameter] public string Addres_Id { get; set; }
        public int MessId { get; set; }
        public int SubscriptionId { get; set; }
        public int USER_ID { get; set; }
        public int RestaurentTypeId { get; set; }
        public int AddressId { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            USER_ID = JwtHelper.GetUserId(token);
            MessId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId));
            RestaurentTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(RTypeId));
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Addres_Id));
            //SubscriptionId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(SubpId));
            await Restaurant_ByID(MessId);
            await MessSubList(MessId);
        }


        public async Task Restaurant_ByID(int RESTAURANT_ID)
        {

            var result = await RestaurantUserServices.Restaurant_ByID(RESTAURANT_ID);
            if (result != null)
            {
                RestaurantVm = result;

            }

            StateHasChanged();
        }

        public async Task MessSubList(int RESTAURANT_ID)
        {

            GridData = new List<MessSubViewModels>();
            var result = await MessSubServices.Get_SubscriptionPlans(RESTAURANT_ID);
            if (result != null)
            {
                foreach (var item in result)
                {

                    GridData.Add(new MessSubViewModels()
                    {
                        PLAN_ID = item.PLAN_ID,
                        RESTAURANT_ID = MessId,
                        PLAN_NAME = item.PLAN_NAME,
                        PLAN_TYPE = item.PLAN_TYPE,
                        PLAN_DURATION_DAYS = item.PLAN_DURATION_DAYS,
                        MONTHLY_PRICE = item.MONTHLY_PRICE,
                        MEALS_PER_DAY = item.MEALS_PER_DAY,
                        BREAKFAST_INCLUDED = item.BREAKFAST_INCLUDED,
                        LUNCH_INCLUDED = item.LUNCH_INCLUDED,
                        DINNER_INCLUDED = item.DINNER_INCLUDED,
                        BREAKFAST_TIME = item.BREAKFAST_TIME,
                        LUNCH_TIME = item.LUNCH_TIME,
                        DINNER_TIME = item.DINNER_TIME,
                        PLAN_DESCRIPTION = item.PLAN_DESCRIPTION,
                        TERMS_CONDITIONS = item.TERMS_CONDITIONS,
                        discount_price = item.discount_price,
                        total_amount = item.total_amount,

                    });
                }

            }
            StateHasChanged();
        }


        public string ReferenceType = "SUBSCRIPTION";

        public async Task SaveUserSub(int PlainID, decimal totalAmt)
        {
            var UserSubForm = new UserSubcriptionViewModels()
            {
                SUBSCRIPTION_ID = UserSub.SUBSCRIPTION_ID,
                USER_ID = USER_ID,
                RESTAURANT_ID = MessId,
                //RESTAURANT_NAME = UserSub.RESTAURANT_NAME,
                PLAN_ID = PlainID,
                SUBSCRIPTION_CODE = UserSub.SUBSCRIPTION_CODE,

                START_DATE = DateTime.Now,

                PLAN_AMOUNT = totalAmt,
                PAID_AMOUNT = totalAmt,

                PAYMENT_MODE = UserSub.PAYMENT_MODE,
                PAYMENT_DATE = DateTime.Now, // safer

                TRANSACTION_ID = UserSub.TRANSACTION_ID,

                SUBSCRIPTION_STATUS = UserSub.SUBSCRIPTION_STATUS,
                AUTO_RENEW = UserSub.AUTO_RENEW,
            };

            var result = await MessSubServices.UserSubscription(UserSubForm);

            if (result > 0)
            {
                var SubscriptionId = EncodeAndDecode.EncodeTo64(result.ToString());
                var RefType = EncodeAndDecode.EncodeTo64(ReferenceType);
                var RestaurentId = EncodeAndDecode.EncodeTo64(Convert.ToString(MessId));
                var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
                var RestaureTyId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestaurentTypeId));
                var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
                var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));

                NavigationManager.NavigateTo($"/PaymentOptions/{SubscriptionId}/{RefType}/{RestaurentId}/{CouponId}/{RestaureTyId}/{CartParaId}/{Address_Id}");
                //NavigationManager.NavigateTo($"/PaymentOptions/{SubscriptionId}/{RefType}");
            }
            else
            {
                Console.WriteLine("❌ Failed to create subscription");
            }

            StateHasChanged();
        }

        void GoToSelectMeals()
        {
            Navigation.NavigateTo("/SelectMeals");
        }
        public void Back()
        {
            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(MessId));
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RestaurentTypeId));

            NavigationManager.NavigateTo($"/MessDetails/{ParaId}/{Addres_Id}/{Rtypeid}");
        }

    }
}
