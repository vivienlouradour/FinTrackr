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

- One folder per feature in `src/app/<feature>`, with its pages, components and services. Code used by several features goes in `src/app/shared`. A feature never imports from another feature.
- Generate the API types from the backend OpenAPI document; never write or edit them by hand. Write the services that call the API by hand, one or more per feature. Components never use `HttpClient` directly.
- Every page that loads data handles four states: loading, empty, error and loaded.
- Tests: services and calculations, plus one test file per page for its main cases (data, empty, error). Also check the result in a browser before finishing.

### Interface

- Texts are in French, written directly in the templates, with no translation system. Code, comments and test names stay in English.
- Format numbers, amounts and dates with Angular pipes and the `fr` locale (`1 234,56`, `23/12/2026`), never by hand.
- API error messages are in English: show a French message instead of displaying them.
- Overviews such as the dashboard are airy: large figures, cards, white space. Lists such as transactions are compact tables.
- Phone and desktop matter equally. Design both for every screen; a wide table needs a real phone layout, not only horizontal scrolling. Check at 375 px and 1280 px.
- Support light and dark themes: follow the system setting, with a button to change it. Use the theme color tokens only, and check every screen in both.
- Never convey a gain or a loss by color alone: add a sign or an icon.

### Visual style

The look is a calm, dark-first finance dashboard. The exact colors are the tokens in `src/styles.css`.

- Colors: near-black neutral background with slightly lighter cards in dark; light gray background with white cards in light. Indigo is the only accent (main action, active item, chart line). Green and red are for gains and losses.
- Surfaces: cards with a thin border and large rounded corners, separated by space rather than heavy shadows. Any gradient stays subtle.
- Text: one large bold figure leads an overview; labels and secondary details are small and muted.
- Navigation: a narrow icon sidebar on desktop, a bottom bar on phone. Every icon has an accessible name.
- Overview pages, from top to bottom: main figure with its change over the period, line chart with a period selector, key figures, then lists.
- Line charts: one line with a light fill, discreet grid, value on hover. Join the real points with straight segments; smoothing suggests values that never existed.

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
- Prefer inline templates for small components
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
