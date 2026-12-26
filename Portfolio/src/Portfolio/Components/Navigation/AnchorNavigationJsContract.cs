using TsTether.Blazor.Runtime;

namespace Portfolio.Components.Navigation;

[JsContract(ModulePath = "Components/Navigation/AnchorNavigation.razor.ts")]
public interface IAnchorNavigationJs
{
    ValueTask InitScrollReveal();
    ValueTask ScrollToId(string id);
}
