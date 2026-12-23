import { ApplicationInitStatus } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideI18n } from '../../../../../core/i18n/i18n.providers';
import { LanguageSwitcher } from './language-switcher';
import { LanguageService } from '../../../../../core/i18n/language.service';

describe('LanguageSwitcher', () => {
  async function setup() {
    TestBed.configureTestingModule({ providers: [provideI18n('fr')] });
    await TestBed.inject(ApplicationInitStatus).donePromise;

    const change = vi
      .spyOn(TestBed.inject(LanguageService), 'change')
      .mockReturnValue();
    const fixture = TestBed.createComponent(LanguageSwitcher);
    await fixture.whenStable();

    const element = fixture.nativeElement as HTMLElement;
    const [french, english] = element.querySelectorAll('button');
    return { change, french, english };
  }

  it('should show the current language as selected', async () => {
    const { french, english } = await setup();

    expect(french.getAttribute('aria-pressed')).toBe('true');
    expect(english.getAttribute('aria-pressed')).toBe('false');
  });

  it('should change the language', async () => {
    const { change, english } = await setup();

    english.click();

    expect(change).toHaveBeenCalledExactlyOnceWith('en');
  });

  it('should do nothing when the current language is chosen', async () => {
    const { change, french } = await setup();

    french.click();

    expect(change).not.toHaveBeenCalled();
  });
});
