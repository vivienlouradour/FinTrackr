import { detectLanguage, saveLanguage } from './language';

describe('detectLanguage', () => {
  const browserLanguages = (...tags: string[]) =>
    vi.spyOn(navigator, 'languages', 'get').mockReturnValue(tags);

  beforeEach(() => localStorage.clear());

  afterEach(() => {
    vi.restoreAllMocks();
    localStorage.clear();
  });

  it('should use the saved language before the browser one', () => {
    browserLanguages('fr-FR');
    saveLanguage('en');

    expect(detectLanguage()).toBe('en');
  });

  it('should use the first supported browser language', () => {
    browserLanguages('de-DE', 'en-US', 'fr-FR');

    expect(detectLanguage()).toBe('en');
  });

  it('should fall back to French', () => {
    browserLanguages('de-DE');

    expect(detectLanguage()).toBe('fr');
  });

  it('should ignore an unknown saved language', () => {
    browserLanguages('en-US');
    localStorage.setItem('language', 'xx');

    expect(detectLanguage()).toBe('en');
  });

  it('should still detect a language when storage is blocked', () => {
    browserLanguages('en-US');
    vi.spyOn(Storage.prototype, 'getItem').mockImplementation(() => {
      throw new DOMException('Blocked', 'SecurityError');
    });

    expect(detectLanguage()).toBe('en');
  });
});
