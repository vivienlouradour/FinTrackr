import { Component, computed, inject } from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideMoon, lucideSun } from '@ng-icons/lucide';
import { HlmButton } from '@spartan-ng/helm/button';
import { ThemeService } from '../../../core/theme/theme.service';

@Component({
  selector: 'app-theme-switcher',
  imports: [HlmButton, NgIcon, TranslocoPipe],
  providers: [provideIcons({ lucideMoon, lucideSun })],
  template: `
    <button
      hlmBtn
      variant="outline"
      size="icon"
      type="button"
      [attr.aria-label]="
        (isDark() ? 'theme.useLight' : 'theme.useDark') | transloco
      "
      (click)="theme.toggle()">
      <ng-icon [name]="isDark() ? 'lucideSun' : 'lucideMoon'" />
    </button>
  `,
})
export class ThemeSwitcher {
  protected readonly theme = inject(ThemeService);
  protected readonly isDark = computed(() => this.theme.current() === 'dark');
}
