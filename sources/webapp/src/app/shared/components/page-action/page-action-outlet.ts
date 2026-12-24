import { Service, signal, TemplateRef } from '@angular/core';

/** Carries the main action of the current page up to the page header. */
@Service()
export class PageActionOutlet {
  private readonly template = signal<TemplateRef<unknown> | null>(null);

  readonly current = this.template.asReadonly();

  show(template: TemplateRef<unknown>): void {
    this.template.set(template);
  }

  /** Keeps the action of the next page when it is already shown. */
  hide(template: TemplateRef<unknown>): void {
    this.template.update(current => (current === template ? null : current));
  }
}
