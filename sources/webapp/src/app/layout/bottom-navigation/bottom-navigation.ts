import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { mainItems, navigationIcons, settingsItem } from '../navigation';

/** Phone menu. */
@Component({
  selector: 'app-bottom-navigation',
  imports: [NgIcon, RouterLink, RouterLinkActive, TranslocoPipe],
  providers: [provideIcons(navigationIcons)],
  templateUrl: './bottom-navigation.html',
})
export class BottomNavigation {
  protected readonly items = [...mainItems, settingsItem];
}
