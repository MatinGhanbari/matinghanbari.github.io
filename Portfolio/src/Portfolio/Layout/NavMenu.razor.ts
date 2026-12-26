import type { NavMenuEvents, NavMenuJs } from "./NavMenu.razor.contract.d.ts";

export function create(_host: HTMLElement, dotnet: NavMenuEvents): NavMenuJs {
  let sectionObserver: IntersectionObserver | null = null;
  let disposed = false;

  const onResize = () => {
    if (!disposed && window.innerWidth > 900) {
      void dotnet.invokeMethodAsync("closeDrawerFromJs");
    }
  };

  const onKeyDown = (e: KeyboardEvent) => {
    if (!disposed && e.key === "Escape") {
      void dotnet.invokeMethodAsync("closeDrawerFromJs");
    }
  };

  // Idempotent attach/detach
  const bind = () => {
    window.removeEventListener("resize", onResize);
    window.removeEventListener("keydown", onKeyDown);
    window.addEventListener("resize", onResize);
    window.addEventListener("keydown", onKeyDown);
  };

  const disposeObservers = () => {
    if (sectionObserver) {
      sectionObserver.disconnect();
      sectionObserver = null;
    }
  };

  const observeSections = (ids: string[]) => {
    disposeObservers();
    if (disposed) return;

    const els = ids
      .map((id) => document.getElementById(id))
      .filter((el): el is HTMLElement => el !== null);

    if (els.length === 0) return;

    sectionObserver = new IntersectionObserver(
      (entries) => {
        if (disposed) return;
        for (const entry of entries) {
          if (entry.isIntersecting) {
            void dotnet.invokeMethodAsync("setActiveSection", entry.target.id);
          }
        }
      },
      { rootMargin: "-30% 0px -60% 0px", threshold: 0 }
    );

    for (const el of els) {
      sectionObserver.observe(el);
    }
  };

  bind();

  return {
    observeSections,
    disposeObservers,
    dispose() {
      disposed = true;
      disposeObservers();
      window.removeEventListener("resize", onResize);
      window.removeEventListener("keydown", onKeyDown);
    },
  };
}
