import {
  ApplicationConfig,
  provideBrowserGlobalErrorListeners,
} from '@angular/core';
import {
  provideRouter,
  TitleStrategy,
  withComponentInputBinding,
  withInMemoryScrolling,
} from '@angular/router';
import { provideHlmSidebarConfig } from '@spartan-ng/helm/sidebar';
import { routes } from './app.routes';
import { provideI18n } from './core/i18n/i18n.providers';
import { PageTitleStrategy } from './core/page-title/page-title.strategy';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(
      routes,
      withComponentInputBinding(),
      withInMemoryScrolling({ scrollPositionRestoration: 'enabled' })
    ),
    provideI18n(),
    { provide: TitleStrategy, useExisting: PageTitleStrategy },
    provideHlmSidebarConfig({
      defaultOpen: false,
      sidebarWidth: '14rem',
      sidebarWidthIcon: '4rem',
      sidebarCookieMaxAge: 60 * 60 * 24 * 365,
      // Just below the `md` breakpoint of Tailwind, where the sidebar appears.
      mobileBreakpoint: '767.98px',
    }),
  ],
};
