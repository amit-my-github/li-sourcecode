import { Directive, EventEmitter, HostListener, Input, Output } from '@angular/core';
import { AppConstants } from 'src/app/constants/app.constants';

@Directive({
  selector: '[appSorting]',
})
export class SortingDirective {
  @Input() appSorting: { column: string; order: 'asc' | 'desc'| 'default' } = {
    column: '',
    order: AppConstants.SORT_DEFAULT
  };

  @Output() appSortingChange = new EventEmitter<{
    column: string;
    order: 'asc' | 'desc' | 'default';
  }>();

  @HostListener('click', ['$event'])
  onClick(event: MouseEvent) {
    const target = event.target as HTMLElement;
    const columnHeader = this.getHeaderName(target);

    if (this.appSorting.column === columnHeader) {
      if (this.appSorting.order === AppConstants.SORT_ASC) {
        this.appSorting.order = AppConstants.SORT_DESC
      } else if (this.appSorting.order === AppConstants.SORT_DESC) {
        this.appSorting.order = AppConstants.SORT_DEFAULT;
      } else {
        this.appSorting.order = AppConstants.SORT_ASC;
      }
    } else {
      this.appSorting.column = columnHeader;
      this.appSorting.order = AppConstants.SORT_ASC;
    }
    this.appSortingChange.emit(this.appSorting);
  }

  private getHeaderName(target: HTMLElement): string {
    const thElement = target.closest('th');
    return thElement?.textContent?.trim() ?? '';
  }
}
