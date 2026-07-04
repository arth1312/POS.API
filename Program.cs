using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using POS.Services;
using POS.Services.Interfaces;
using POS.Services.Implementation;
using POS.API.Services.Interfaces;
using POS.API.Services.Implementation;
using POS.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy = null; // Keep PascalCase
        o.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(); // Add Swagger Gen

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

// Register GeneralFunctions if needed
builder.Services.AddScoped<POS.Helpers.GeneralFunctions>();

// Register Custom Services for Dependency Injection
builder.Services.AddScoped<IRolesService, RolesService>();
builder.Services.AddScoped<IStaffService, StaffService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IMenusService, MenusService>();
builder.Services.AddScoped<IMenuItemsService, MenuItemsService>();
builder.Services.AddScoped<IUnitsService, UnitsService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IFloorMasterService, FloorMasterService>();
builder.Services.AddScoped<ITableMasterService, TableMasterService>();
builder.Services.AddScoped<ICustomerMasterService, CustomerMasterService>();
builder.Services.AddScoped<IReservationMasterService, ReservationMasterService>();
builder.Services.AddScoped<IPaymentMethodMasterService, PaymentMethodMasterService>();
builder.Services.AddScoped<IPaymentMasterService, PaymentMasterService>();
builder.Services.AddScoped<IOrderMasterService, OrderMasterService>();
builder.Services.AddScoped<IOrderDetailService, OrderDetailService>();
builder.Services.AddScoped<IOrderPaymentService, OrderPaymentService>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();
builder.Services.AddScoped<IHoldOrderService, HoldOrderService>();
builder.Services.AddScoped<IHoldOrderDetailService, HoldOrderDetailService>();
builder.Services.AddScoped<ISettingsService, SettingsService>();
builder.Services.AddScoped<ITaxOverrideService, TaxOverrideService>();
builder.Services.AddScoped<IOrderRefundService, OrderRefundService>();
builder.Services.AddScoped<IComboMasterService, ComboMasterService>();
builder.Services.AddScoped<IComboDetailService, ComboDetailService>();
builder.Services.AddScoped<IProductMasterService, ProductMasterService>();
builder.Services.AddScoped<IRawMaterialService, RawMaterialService>();
// Register Report Services
builder.Services.AddScoped<IDashboardReportService, DashboardReportService>();
builder.Services.AddScoped<ISalesReportService, SalesReportService>();
builder.Services.AddScoped<IInventoryReportService, InventoryReportService>();
builder.Services.AddScoped<IStaffReportService, StaffReportService>();
builder.Services.AddScoped<IReservationReportService, ReservationReportService>();

// Register Waste Management Services
builder.Services.AddScoped<IWasteManagementService, WasteManagementService>();

// Register Stock Services
builder.Services.AddScoped<IStockService, StockService>();

// Register Dashboard Services
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Register Receipt Services
builder.Services.AddScoped<IReceiptService, ReceiptService>();

// Register Wallet Services
builder.Services.AddScoped<IWalletService, WalletService>();

// builder.Services.AddScoped<IGlobalSearchService, GlobalSearchService>(); // removed Global Search

// Register AppUser Services
builder.Services.AddScoped<IAppUserService, AppUserService>();

// Register Product Recipe Services
builder.Services.AddScoped<IProductRecipeService, ProductRecipeService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Global exception handler - catches all unhandled exceptions
// and returns a consistent ApiResponse JSON instead of HTML error pages
// app.UseApiExceptionHandler();

app.UseRouting();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
