import { Component } from '@angular/core';
import { SettingsSectionCard } from '../settings-section-card';

@Component({
  selector: 'app-accounts-settings',
  imports: [SettingsSectionCard],
  template: '<app-settings-section-card />',
})
export class AccountsSettings {}
