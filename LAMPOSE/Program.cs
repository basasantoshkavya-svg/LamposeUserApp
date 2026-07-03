using Blazored.LocalStorage;
using Blazored.Toast;
using LAMPOSE;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Services.RiderServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.ViewModels.CommonViewModels;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Browser HttpClient
builder.Services.AddScoped(sp => new HttpClient());

// Register ViewModel
builder.Services.AddScoped<LiveUrlViewModel>();

// Register Service
builder.Services.AddScoped<ILoginServices, LoginServices>();
builder.Services.AddScoped<IPropertyTypeMasterServices, PropertyTypeMasterServices>();
builder.Services.AddScoped<IPropertyMasterServices, PropertyMasterServices>();
builder.Services.AddScoped<IAmenityMappingServices, AmenityMappingServices>(); 
builder.Services.AddScoped<IRestaurantUserServices, RestaurantUserServices>();
builder.Services.AddScoped<IRestaurantGroupServices, RestaurantGroupServices>();
builder.Services.AddScoped<IRestaurantItemsServices, RestaurantItemsServices>();
builder.Services.AddScoped<ICartMasterViewServices, CartMasterViewServices>();
builder.Services.AddScoped<IRestaurantTypeMasterServices, RestaurantTypeMasterServices>();
builder.Services.AddScoped<IUserCategoryMasterServices, UserCategoryMasterServices>();
builder.Services.AddScoped<IOrderStatusServices, OrderStatusServices>();
builder.Services.AddScoped<IDineinServices, DineinServices>();
builder.Services.AddScoped<IMessSubServices, MessSubServices>();
builder.Services.AddScoped<IUserAddressServices, UserAddressServices>();
builder.Services.AddScoped<IFavouritesServices, FavouritesServices>();
builder.Services.AddScoped<IShareTypeServices, ShareTypeServices>();
builder.Services.AddScoped<IBookingMasterServices, BookingMasterServices>();
builder.Services.AddScoped<IImageMasterServices, ImageMasterServices>();
builder.Services.AddScoped<IStayTypeServices, StayTypeServices>();
builder.Services.AddScoped<IBannersServices, BannersServices>();
builder.Services.AddScoped<IPaymentServices, Paymentservices>();
builder.Services.AddScoped<IFoodRatingsServices, FoodRatingsServices>();
builder.Services.AddScoped<IStayRatingsServices, StayRatingsServices>();
builder.Services.AddScoped<IStayCouponsServices, StayCouponsServices>();
builder.Services.AddScoped<IRiderResponseServices, RiderResponseServices>();
builder.Services.AddScoped<IFilterServices, FilterServices>();
builder.Services.AddScoped<FirebaseRealtimeService>();
builder.Services.AddScoped<DineInPaymentState>();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddBlazoredToast();

await builder.Build().RunAsync();






//using LAMPOSE;
//using LAMPOSE.Services.CommonServices;
//using LAMPOSE.ViewModels.CommonViewModels;
//using Microsoft.AspNetCore.Components.Web;
//using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

//var builder = WebAssemblyHostBuilder.CreateDefault(args);
//builder.RootComponents.Add<App>("#app");
//builder.RootComponents.Add<HeadOutlet>("head::after");

//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

//builder.Services.AddScoped<ILoginServices, LoginServices>();

//await builder.Build().RunAsync();
