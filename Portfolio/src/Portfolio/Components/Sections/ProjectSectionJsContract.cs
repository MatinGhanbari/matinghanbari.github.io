using TsTether.Blazor.Runtime;

namespace Portfolio.Components.Sections;

[JsContract(ModulePath = "Components/Sections/ProjectSection.razor.ts")]
public interface IProjectSectionJs
{
    ValueTask ScrollStrip(int dir);
}
