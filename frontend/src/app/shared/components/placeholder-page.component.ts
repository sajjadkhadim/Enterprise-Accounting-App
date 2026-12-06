
import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-placeholder-page',
  standalone: true,
  template: `
    <div class="page-container">
      <h1 class="page-title">{{ title }}</h1>
      <p class="page-description">
        This module is being prepared. Its functionality will be connected
        to the accounting API during development.
      </p>
    </div>
  `
})
export class PlaceholderPageComponent {
  private readonly route = inject(ActivatedRoute);

  readonly title =
    this.route.snapshot.data['title'] as string ?? 'Module';
}
