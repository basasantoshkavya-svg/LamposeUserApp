using Blazored.LocalStorage;
using Blazored.Toast.Services;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Services
{
    public partial class SelectServices
    {
        MFViewModels mfvm = new MFViewModels();
        public List<MFViewModels> GridData = new List<MFViewModels>();

        [Inject] public ILoginServices LoginServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }

        int Addres_id = 0;
        protected override async Task OnInitializedAsync()
        {
            //Address_Id = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId));

            await ModuleLst();
        }

        public async Task ModuleLst()
        {

            GridData = new List<MFViewModels>();
            var result = await LoginServices.MF_Module_MASTERList();
            if (result != null)
            {
                foreach (var item in result)
                {

                    GridData.Add(new MFViewModels()
                    {

                        MfId = item.MfId,
                        Slno = item.Slno,
                        TableName = item.TableName,
                        ShortCode = item.ShortCode,
                        ParameterName = item.ParameterName,
                        ParameterValue = item.ParameterValue,
                        ParameterValue1 = item.ParameterValue1,
                        Others = item.Others
                       
                    });
                }

            }
            StateHasChanged();
        }
        public async Task HandelSubmit()
        {

        }



        public async Task NavigateToStayDashboard()
        {
            await localStorage.SetItemAsync("moduleId", 1);
            //var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(id));
            NavigationManager.NavigateTo($"Stay_Dashboard");
        }
        public async Task NavigateToFoodDashboard()
        {
            await localStorage.SetItemAsync("moduleId", 2);
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(Addres_id));
            NavigationManager.NavigateTo($"FoodDashboard/{Address_Id}");
        }
    }
}
