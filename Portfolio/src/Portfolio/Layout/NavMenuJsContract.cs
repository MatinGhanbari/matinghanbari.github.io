using TsTether.Blazor.Runtime;

namespace Portfolio.Layout;

[JsContract(ModulePath = "Layout/NavMenu.razor.ts", EventsType = typeof(INavMenuEvents))]
public interface INavMenuJs
{
    ValueTask ObserveSections(string[] ids);
    ValueTask DisposeObservers();
}

[JsEvents]
public interface INavMenuEvents
{
    Task SetActiveSection(string sectionId);
    Task CloseDrawerFromJs();
}
