import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-publishers',
  template: '<router-outlet></router-outlet>',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PublishersComponent {}
