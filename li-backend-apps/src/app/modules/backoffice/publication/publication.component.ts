import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-publication',
  template: '<router-outlet></router-outlet>',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PublicationComponent {

}
