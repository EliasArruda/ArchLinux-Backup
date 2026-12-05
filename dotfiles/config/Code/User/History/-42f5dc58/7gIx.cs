using Subscrify.Application.DependencyInjection;
using Subscrify.Infrastructure.DependencyInjection;
using Subscrify.Web.Components;
using Subscrify.Web.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddWeb().AddInfrastructure().AddApplication();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorComponents<App>();
app.Run();
