// Theme switcher helper (light / dark)
(() => {
  const THEME_STORAGE_KEY = "dotforum-theme";

  const applyTheme = (theme) => {
    const resolvedTheme = theme === "dark" ? "dark" : "light";
    document.documentElement.setAttribute("data-theme", resolvedTheme);
    document.documentElement.setAttribute("data-bs-theme", resolvedTheme);
  };

  const savedTheme = localStorage.getItem(THEME_STORAGE_KEY);
  if (savedTheme) {
    applyTheme(savedTheme);
  }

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
})();
