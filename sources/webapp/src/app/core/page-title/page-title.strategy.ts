import { inject, Service, signal } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { RouterStateSnapshot, TitleStrategy } from '@angular/router';
import { TranslocoService } from '@jsverse/transloco';

const appName = 'FinTrackr';

/**
 * Reads the `title` of the active route as a translation key, and uses it for
 * the browser tab and the page header.
 */
@Service()
export class PageTitleStrategy extends TitleStrategy {
  private readonly browserTitle = inject(Title);
  private readonly transloco = inject(TranslocoService);
  private readonly title = signal('');

  readonly current = this.title.asReadonly();

  override updateTitle(snapshot: RouterStateSnapshot): void {
    const key = this.buildTitle(snapshot);
    const title = key ? this.transloco.translate(key) : '';

    this.title.set(title);
    this.browserTitle.setTitle(title ? `${title} · ${appName}` : appName);
  }
}
