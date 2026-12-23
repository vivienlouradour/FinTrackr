import { Component, inject } from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideMoon, lucideSun } from '@ng-icons/lucide';
import { HlmToggleGroupImports } from '@spartan-ng/helm/toggle-group';
import { isTheme, ThemeService } from '../../../../../core/theme/theme.service';

@Component({
  selector: 'app-theme-selector',
  imports: [HlmToggleGroupImports, NgIcon, TranslocoPipe],
  providers: [provideIcons({ lucideMoon, lucideSun })],
  templateUrl: './theme-selector.html',
})
export class ThemeSelector {
  private readonly themeService = inject(ThemeService);

  protected readonly current = this.themeService.current;

  protected choose(value: unknown): void {
    if (isTheme(value)) {
      this.themeService.choose(value);
    }
  }
}
