# FinTrackr WebApp

Angular 22 frontend, styled with Tailwind CSS 4 and tested with Vitest. See the [root AGENTS.md](../../AGENTS.md) for the project overview.

Run from this directory:

```shell
npm start                       # http://localhost:4200
npm test -- --watch=false
npm run format
npm run check                   # lint, format check and production build
```

- Style with Tailwind utilities in templates; use component CSS only when they are not enough.
- Prefix component and directive selectors with `app`.
- Build UI with [spartan/ui](https://www.spartan.ng): follow the `spartan` skill (`.agents/skills/spartan`) and check component APIs with the `spartan-ui` MCP server. Add a component with `npx ng g @spartan-ng/cli:ui --name=<component>`; it is copied to `libs/ui`.
- Call the API with relative URLs (`/api/...`). `npm start` proxies them to the backend on `http://localhost:5212`, which must be running.

You are an expert in TypeScript, Angular, and scalable web application development. You write functional, maintainable, performant, and accessible code following Angular and TypeScript best practices.

## Project Rules

### Code

- One folder per feature in `src/app/features/<feature>`. Its root holds its routes, its services and one folder per page, named with the `-page` suffix. A feature never imports from another feature.
- Put a component as close as possible to the code that uses it: in the folder of the only component that uses it, in `components/` of the feature when several of its components use it, in `src/app/shared/components` when several features use it.
- When a feature has several components of the same kind, group them in a folder named after that kind, such as `features/settings/sections/`. Never create a folder before it has content.
- Code used by several features goes in `src/app/shared`. App-wide technical services and configuration, set up once at startup, go in `src/app/core/<concern>`. `core` never imports from `shared` or from a feature, and `shared` never imports from a feature.
- Generate the API types from the backend OpenAPI document; never write or edit them by hand. Write the services that call the API by hand, one or more per feature. Components never use `HttpClient` directly.
- Every page that loads data handles four states: loading, empty, error and loaded.
- Tests: services and calculations, plus one test file per page for its main cases (data, empty, error). Also check the result in a browser before finishing.

### Interface

- The app is in French and English, with [Transloco](https://jsverse.gitbook.io/transloco). Never write a text directly in a template or a component: add its key to both `fr.json` and `en.json` in `src/i18n`, grouped by feature, and show it with the `transloco` pipe. Code, comments and test names stay in English.
- Format numbers, amounts and dates with Angular pipes, never by hand and without passing a locale: they follow the chosen language (`1 234,56` in French, `1,234.56` in English, `23/12/2026` in both).
- Changing the language reloads the page, so texts and formats never have to change while it runs.
- API error messages are not translated: show a message from the translation files instead of displaying them.
- In tests, add `provideI18n('fr')` to the providers of a component that shows texts, dates or numbers.
- Overviews such as the dashboard are airy: large figures, cards, white space. Lists such as transactions are compact tables.
- Phone and desktop matter equally. Design both for every screen; a wide table needs a real phone layout, not only horizontal scrolling. Check at 375 px and 1280 px.
- Support light and dark themes: follow the system setting, with a button to change it. Use the theme color tokens only, and check every screen in both.
- Never convey a gain or a loss by color alone: add a sign or an icon.

### Visual style

The look is a calm, dark-first finance dashboard: a quiet background, clear cards, and figures that stand out. The exact colors are the tokens in `src/styles.css`; the Tailwind shades below are the targets for those tokens, never classes to use in templates.

**Colors**

- Neutrals are slightly blue. Dark: near-black page, a sidebar a touch darker, cards one step lighter. Light: pale blue-gray page, white sidebar and cards.
- Indigo is the only accent: main button, active item, focus ring, chart line. Use indigo-600 behind white text; indigo-400 in dark and indigo-600 in light for accent text and icons.
- Gains are emerald-400 in dark and emerald-700 in light. Losses are red-400 in dark and red-700 in light. Red is also for destructive actions.
- Muted text still needs a 4.5:1 contrast on its own background, including chart axis labels and text on tinted badges.

**Surfaces**

- Cards: thin border, large rounded corners (about 16 px), generous padding, the same gap everywhere. In dark, a faint top-to-bottom gradient; in light, plain white with a very soft shadow.
- One soft indigo glow at the top of the page background is the only decoration. No other gradient or glow, except a subtle one on the main button.
- Controls (buttons, fields, icon buttons) have smaller corners than cards (about 8 px). Only the period selector is fully rounded.

**Text**

- One very bold, large figure leads an overview, with tabular digits. Card titles are bold and small; secondary details are muted.
- Labels above figures and form fields are tiny, bold, muted capitals with wide letter spacing. Write them in normal case and apply `uppercase`.
- A change over a period is a tinted badge with the amount and the percentage, followed by the period in muted text.

**Layout**

- Desktop: a sidebar with the logo, the main pages, then settings at the bottom. It shows icons and names, and collapses to icons only. The active item has a tinted background, accent text and a small bar on its left edge.
- Phone: the main pages move to a bottom bar.
- Page header: title on the left (with a back button on detail pages), then the page's single main action and the theme button on the right. The content below is centered with a maximum width.
- Overview, from top to bottom: main figure with its change and chart, a row of key figures, then lists in two columns. On phone, everything stacks in one column.
- Settings: a card with the list of sections next to a card with the selected section.

**Components**

- List row: tinted icon or round asset badge, name with a muted detail below, then the value with its change below, aligned right. A chevron shows that the row opens a page. A list card has a "view all" link in its header.
- Key figure card: label, figure, change, and a small trend line on the right only when it shows real data.
- Adding an item to a grid of cards: a last card with a dashed border and a plus icon. It is also the empty state of the grid.
- Forms open in a dialog over a dimmed, blurred page: title and close button in the header, label above each field, short fields two per row, full-width main button at the bottom. On phone, the dialog takes the full width and the fields stack.
- Asset search: suggestions under the field, with the symbol in bold, the name muted and the asset type on the right.

**Charts**

- Line chart: one accent line with a fill that fades down, discreet horizontal grid, values on the right, dates below, and a dashed guide with the date and value on hover. The period selector is centered under it.
- Join the real points with straight segments. Smoothing draws values that never existed, such as a dip below zero before a first deposit.
- Allocation: a ring with a legend that gives each name and percentage. Never rely on the ring colors alone.

## TypeScript Best Practices

- Use strict type checking
- Prefer type inference when the type is obvious
- Avoid the `any` type; use `unknown` when type is uncertain

## Angular Best Practices

- Always use standalone components over NgModules
- Must NOT set `standalone: true` inside Angular decorators. It's the default in Angular v20+.
- Do NOT set `changeDetection: ChangeDetectionStrategy.OnPush` explicitly. `OnPush` is the default in Angular v22+.
- Use signals for state management
- Implement lazy loading for feature routes
- Do NOT use the `@HostBinding` and `@HostListener` decorators. Put host bindings inside the `host` object of the `@Component` or `@Directive` decorator instead
- Use `NgOptimizedImage` for all static images.
  - `NgOptimizedImage` does not work for inline base64 images.

## Accessibility Requirements

- It MUST pass all AXE checks.
- It MUST follow all WCAG AA minimums, including focus management, color contrast, and ARIA attributes.

## Components

- Keep components small and focused on a single responsibility
- Use `input()` and `output()` functions instead of decorators
- Use `model()` for two-way bound properties with `[(prop)]` syntax instead of pairing `input()` with `output()`
- Use `computed()` for derived state
- Use `linkedSignal()` for state derived from multiple reactive sources that must stay synchronized
- Give each component its own folder, named after it, with its template in a separate HTML file: `user-card/user-card.ts` and `user-card/user-card.html`, plus its test. Only a tiny component whose template is one line and will not grow, such as `App`, may keep an inline template and no folder
- Prefer Signal Forms (`@angular/forms/signals`) for new forms. They are stable in Angular v22+ and provide signal-based state, type-safe field access, and schema-based validation
- When not using Signal Forms, prefer Reactive forms instead of Template-driven ones
- Do NOT use `ngClass`, use `class` bindings instead
- Do NOT use `ngStyle`, use `style` bindings instead
- Do NOT import `CommonModule`, import only the directives and pipes the template uses, such as `AsyncPipe` or `DatePipe`
- When using external templates/styles, use paths relative to the component TS file.

## State Management

- Use signals for local component state
- Use `computed()` for derived state
- Keep state transformations pure and predictable
- Do NOT use `mutate` on signals, use `update` or `set` instead

## Templates

- Keep templates simple and avoid complex logic
- Use native control flow (`@if`, `@for`, `@switch`) instead of `*ngIf`, `*ngFor`, `*ngSwitch`
- Use the async pipe to handle observables
- Do not assume globals like (`new Date()`) are available.

## Services

- Design services around a single responsibility
- Prefer the `@Service` decorator over `@Injectable({providedIn: 'root'})` for new singleton services (Angular v22+)
- Use the `inject()` function instead of constructor injection
