using Microsoft.AspNetCore.Components;

namespace Portfolio.Layout;

public partial class NavMenu
{
    private record SectionLink(string Id, string Label, string Idx);

    private static readonly SectionLink[] Sections =
    {
        new("about",        "About",        "01"),
        new("experience",   "Experience",   "02"),
        new("projects",     "Projects",     "03"),
        new("education",    "Education",    "04"),
        new("skills",       "Skills",       "05"),
        new("interests",    "Interests",    "06"),
        new("repositories", "Repositories", "07"),
        new("libraries",    "Libraries",    "08"),
    };

    private ElementReference _host;
    private NavMenuJsClient? _js;
    private string activeSection = "about";
    private bool _drawerOpen = false;
    private bool _disposed = false;

    private void ToggleDrawer() => _drawerOpen = !_drawerOpen;
    private void CloseDrawer() => _drawerOpen = false;

    private bool IsHomeRoute =>
        string.IsNullOrEmpty(Nav.ToBaseRelativePath(Nav.Uri).TrimEnd('/').Split('?', '#')[0]);

    protected override void OnInitialized()
    {
        Nav.LocationChanged += OnLocationChanged;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && _js is null)
        {
            _js = await NavMenuJsInterop.StartAsync(
                JSRuntime,
                "./Layout/NavMenu.razor.js",
                _host,
                new NavMenuEventsHandler(this));

            await StartObserver();
        }
    }

    private async Task StartObserver()
    {
        if (_disposed || !IsHomeRoute || _js is null) return;
        var ids = Sections.Select(s => s.Id).ToArray();
        await _js.ObserveSections(ids);
    }

    private async void OnLocationChanged(object? sender, Microsoft.AspNetCore.Components.Routing.LocationChangedEventArgs e)
    {
        if (_disposed) return;
        StateHasChanged();
        if (IsHomeRoute) await StartObserver();
    }

    private void SetActiveSection(string sectionId)
    {
        if (_disposed || activeSection == sectionId) return;
        activeSection = sectionId;
        StateHasChanged();
    }

    private void CloseDrawerFromJs()
    {
        if (_disposed || !_drawerOpen) return;
        _drawerOpen = false;
        _ = InvokeAsync(StateHasChanged);
    }

    private void GoSection(string id)
    {
        activeSection = id;
        _drawerOpen = false;
        Nav.NavigateTo($"/#{id}");
    }

    private void GoHome() => GoSection("about");

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;
        Nav.LocationChanged -= OnLocationChanged;
        if (_js is not null)
        {
            try
            {
                await _js.DisposeObservers();
                await _js.DisposeAsync();
            }
            catch { /* JS runtime may already be gone during teardown */ }
            _js = null;
        }
    }

    private sealed class NavMenuEventsHandler(NavMenu owner) : INavMenuEvents
    {
        public Task SetActiveSection(string sectionId)
        {
            owner.SetActiveSection(sectionId);
            return Task.CompletedTask;
        }

        public Task CloseDrawerFromJs()
        {
            owner.CloseDrawerFromJs();
            return Task.CompletedTask;
        }
    }
}
