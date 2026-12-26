import type { ProjectSectionJs } from "./ProjectSection.razor.contract.d.ts";

export function create(host: HTMLElement): ProjectSectionJs {
  const scrollStrip = (dir: number) => {
    const card = host.querySelector<HTMLElement>(".proj");
    const w = card ? card.offsetWidth + 18 : 380;
    host.scrollBy({ left: dir * w, behavior: "smooth" });
  };

  return {
    scrollStrip,
    dispose() {
      // No listeners registered
    },
  };
}
