using InternshipCase.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC yapýsýný aktif ettiðim kýsým. Böylece controller ve view'larý kullanabiliyoruz
builder.Services.AddControllersWithViews();

// Kendi yazdýðým service'i dependency injection container'a ekliyorum
// Böylece HomeController içinde kullanabiliyorum
builder.Services.AddScoped<IOperationService, OperationService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Varsayýlan açýlýþ rotasý
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();