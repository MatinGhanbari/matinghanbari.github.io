import type { AnchorNavigationJs } from "./AnchorNavigation.razor.contract.d.ts";

export function create(_host: HTMLElement): AnchorNavigationJs {
  let revealObserver: IntersectionObserver | null = null;
  let disposed = false;

  const disposeObserver = () => {
    if (revealObserver) {
      revealObserver.disconnect();
      revealObserver = null;
    }
  };

  const initScrollReveal = () => {
    disposeObserver();
    if (disposed) return;

    const els = document.querySelectorAll(".reveal");
    if (els.length === 0) return;

    revealObserver = new IntersectionObserver(
      (entries) => {
        if (disposed) return;
        for (const entry of entries) {
          if (entry.isIntersecting) {
            entry.target.classList.add("in");
            revealObserver?.unobserve(entry.target);
          }
        }
      },
      { threshold: 0.08, rootMargin: "0px 0px -40px 0px" }
    );

    els.forEach((el) => revealObserver?.observe(el));
  };

  const scrollToId = (id: string) => {
    const element = document.getElementById(id);
    if (element instanceof HTMLElement) {
      element.scrollIntoView({ behavior: "smooth", block: "start", inline: "nearest" });
    }
  };

  return {
    initScrollReveal,
    scrollToId,
    dispose() {
      disposed = true;
      disposeObserver();
    },
  };
}
