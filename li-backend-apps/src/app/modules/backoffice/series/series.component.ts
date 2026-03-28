import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-series',
  template: '<router-outlet></router-outlet>',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SeriesComponent {}
