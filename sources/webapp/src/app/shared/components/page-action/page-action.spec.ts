import { ApplicationInitStatus, Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideI18n } from '../../../core/i18n/i18n.providers';
import { PageHeader } from '../../../layout/page-header/page-header';
import { PageAction } from './page-action';

@Component({
  selector: 'app-test-page',
  imports: [PageAction, PageHeader],
  template: `
    <app-page-header />
    <main>
      @if (isOpen()) {
        <app-page-action label="Add" (action)="count.set(count() + 1)" />
      }
    </main>
  `,
})
class TestPage {
  readonly isOpen = signal(true);
  readonly count = signal(0);
}

describe('PageAction', () => {
  async function setup() {
    TestBed.configureTestingModule({ providers: [provideI18n('fr')] });
    await TestBed.inject(ApplicationInitStatus).donePromise;

    const fixture = TestBed.createComponent(TestPage);
    await fixture.whenStable();

    const element = fixture.nativeElement as HTMLElement;
    const button = () =>
      element.querySelector<HTMLButtonElement>('button[aria-label="Add"]');
    return { fixture, element, button };
  }

  it('should show the button in the header and run the action', async () => {
    const { fixture, element, button } = await setup();

    expect(button()?.closest('header')).toBeTruthy();
    expect(element.querySelector('main button')).toBeNull();

    button()!.click();
    expect(fixture.componentInstance.count()).toBe(1);
  });

  it('should remove the button when the page is left', async () => {
    const { fixture, button } = await setup();

    fixture.componentInstance.isOpen.set(false);
    await fixture.whenStable();

    expect(button()).toBeNull();
  });
});
