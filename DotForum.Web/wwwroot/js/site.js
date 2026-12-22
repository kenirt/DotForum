// Theme switcher (light / dark with OS preference fallback)
(() => {
  const THEME_STORAGE_KEY = "dotforum-theme";

  const getPreferredTheme = () => {
    const saved = localStorage.getItem(THEME_STORAGE_KEY);
    if (saved === "dark" || saved === "light") {
      return saved;
    }

    return window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";
  };

  const syncMenuSelection = (theme) => {
    document.querySelectorAll(".style-option[data-theme-value]").forEach((item) => {
      const isSelected = item.getAttribute("data-theme-value") === theme;
      item.classList.toggle("is-active", isSelected);
      item.setAttribute("aria-checked", String(isSelected));
    });
  };

  const applyTheme = (theme) => {
    const resolvedTheme = theme === "dark" ? "dark" : "light";
    document.documentElement.setAttribute("data-theme", resolvedTheme);
    document.documentElement.setAttribute("data-bs-theme", resolvedTheme);
    syncMenuSelection(resolvedTheme);
  };

  applyTheme(getPreferredTheme());

  window.DotForumTheme = {
    set(theme) {
      localStorage.setItem(THEME_STORAGE_KEY, theme);
      applyTheme(theme);
    },
    toggle() {
      const current = document.documentElement.getAttribute("data-theme") || "light";
      const next = current === "dark" ? "light" : "dark";
      this.set(next);
      return next;
    },
  };

  window.matchMedia("(prefers-color-scheme: dark)").addEventListener("change", (event) => {
    if (!localStorage.getItem(THEME_STORAGE_KEY)) {
      applyTheme(event.matches ? "dark" : "light");
    }
  });

  document.addEventListener("DOMContentLoaded", () => {
    syncMenuSelection(document.documentElement.getAttribute("data-theme") || "light");

    document.querySelectorAll(".style-option[data-theme-value]").forEach((item) => {
      item.addEventListener("click", () => {
        const selected = item.getAttribute("data-theme-value");
        if (selected) {
          window.DotForumTheme.set(selected);
        }
      });
    });
  });
})();

// Show dates in the visitor's local time zone
document.addEventListener("DOMContentLoaded", () => {
  const format = new Intl.DateTimeFormat("pl-PL", { dateStyle: "short", timeStyle: "short" });

  document.querySelectorAll("time[datetime]").forEach((el) => {
    el.textContent = format.format(new Date(el.dateTime));
  });
});
