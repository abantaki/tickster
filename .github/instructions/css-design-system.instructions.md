---
description: "Use when creating or editing CSS stylesheets. Covers design tokens, Bootstrap overrides, and theming conventions."
applyTo: "**/*.css"
---

# CSS Design System Conventions

- All colors defined as CSS custom properties in `wwwroot/css/site.css`
- Never hardcode color values — always reference tokens
- Semantic tokens: `--color-primary`, `--color-accent`, `--color-success`, `--color-warning`, `--color-danger`, `--color-info`
- Status tokens: `--status-open`, `--status-inprogress`, `--status-resolved`, `--status-closed`
- Priority tokens: `--priority-critical`, `--priority-high`, `--priority-medium`, `--priority-low`
- Bootstrap 5.3+ theming via CSS variable overrides (`--bs-primary`, `--bs-body-font-family`, etc.)
- Consistent border-radius, shadow, and spacing values as reusable tokens
- Component styles: status badges, priority pills, card styles, form input focus states
