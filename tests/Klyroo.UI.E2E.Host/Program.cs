using Klyroo.UI;
using Klyroo.UI.E2E.Host.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddKlyrooUi();
// Static server rendering only: every element under test runs in the browser, and enhanced navigation merges each new page into the last one.
builder.Services.AddRazorComponents();

var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>();
app.Run();
