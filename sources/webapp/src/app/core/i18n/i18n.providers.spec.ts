import { DatePipe, DecimalPipe } from '@angular/common';
import { ApplicationInitStatus, Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { TranslocoPipe } from '@jsverse/transloco';
import en from '../../../i18n/en.json';
import fr from '../../../i18n/fr.json';
import { provideI18n } from './i18n.providers';
import { Language } from './language';

@Component({
  selector: 'app-sample',
  imports: [DatePipe, DecimalPipe, TranslocoPipe],
  template: `{{ 'language.label' | transloco }}|{{
      '2026-12-23' | date: 'shortDate'
    }}|{{ 1234.56 | number }}`,
})
class Sample {}

describe('provideI18n', () => {
  async function render(language: Language) {
    TestBed.configureTestingModule({ providers: [provideI18n(language)] });
    await TestBed.inject(ApplicationInitStatus).donePromise;

    const fixture = TestBed.createComponent(Sample);
    await fixture.whenStable();
    return (fixture.nativeElement as HTMLElement).textContent;
  }

  it('should use French texts and formats', async () => {
    // French groups digits with a narrow no-break space.
    expect(await render('fr')).toBe('Langue|23/12/2026|1\u202f234,56');
    expect(document.documentElement.lang).toBe('fr');
  });

  it('should use English texts and formats', async () => {
    expect(await render('en')).toBe('Language|23/12/2026|1,234.56');
    expect(document.documentElement.lang).toBe('en');
  });
});

describe('translations', () => {
  const keysOf = (node: object, prefix = ''): string[] =>
    Object.entries(node).flatMap(([key, value]) =>
      typeof value === 'object' && value !== null
        ? keysOf(value, `${prefix}${key}.`)
        : `${prefix}${key}`
    );

  it('should have the same keys in every language', () => {
    expect(keysOf(en).sort()).toEqual(keysOf(fr).sort());
  });
});
