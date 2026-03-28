import { Component, ChangeDetectorRef } from '@angular/core';
import { TopNavigationItem, componentApi } from '@wk/components-angular15';
import { Router } from '@angular/router';
import { AppConstants } from '../../constants/app.constants';

@Component({
  selector: 'app-main-layout',
  templateUrl: './main-layout.component.html',
})
export class MainLayoutComponent {
  items!: TopNavigationItem[];
  selectedItem!: string;
  expandedItems!: string[];
  isClassicStyle!: boolean;
  stage!: 'open' | 'closing' | 'closed' | 'opening';
  isMobile!: boolean;
  spineWidth!: number;
  isOpen!: boolean;

  constructor(
    private router: Router,
    private changeDetector: ChangeDetectorRef
  ) { }
  writeState = componentApi.writeState.bind(this);

  ngOnInit(): void {
    this.isOpen = true;
    this.items = [
      {
        id: '1',
        text: AppConstants.STATISTICS,
        icon: 'chart',
      },
      {
        id: '2',
        text: AppConstants.CONTENT_MANGER,
        icon: 'employees',
      },
      {
        id: '3',
        text: AppConstants.ETIKETTA,
        icon: 'document-signed',
      },
      {
        id: '4',
        text: AppConstants.BACK_OFFICE,
        icon: 'portfolios',
        children: [
          {
            text: AppConstants.SOURCES,
            id: '4.1',
            children: [
              {
                text: AppConstants.PUBLISHERS,
                id: '/backoffice/publishers',
                href: '/backoffice/publishers',
              },
              {
                text: AppConstants.PUBLICATION_TITLES,
                id: '/backoffice/publicationtitles',
                href: '/backoffice/publicationtitles',
              },
              {
                text: AppConstants.ACCESSCODES,
                id: '/backoffice/accesscodes',
                href: '/backoffice/accesscodes',
              },
              {
                text: AppConstants.SERIES,
                id: '/backoffice/series',
                href: '/backoffice/series',
              },
            ],
          },
          { text: AppConstants.FACETS, id: '4.2', href: '/backoffice/facets', },
        ],
      },
      { id: '5', text: AppConstants.UPLOAD, icon: 'export' },
    ];
    this.selectedItem = '/backoffice/publishers';
    this.expandedItems = ['4', '4.1'];
    this.isClassicStyle = true;
    this.stage = 'open';
    this.isMobile = false;
    this.spineWidth = 272;
  }

  onSelect(item: TopNavigationItem | null): void {
    if (item !== null && item.id === '4.1.4') {
      this.router.navigate(['backoffice/accesscodes']);
    } else if (item !== null && item.id === '4.1.1') {
      this.router.navigate(['backoffice/publishers']);
    } else if (item !== null && item.id === '4.1.2') {
      this.router.navigate(['backoffice/publicationtitles']);
    } else if (item !== null && item.id === '4.1.3') {
      this.router.navigate(['backoffice/series']);
    }
    else if (item !== null && item.id === '4.2') {
      this.router.navigate(['backoffice/facets']);
  }
}
    open() {
      this.writeState('isOpen', true);
    }

    close() {
      this.writeState('isOpen', false);
    }

    selectItem(item: TopNavigationItem) {
      if (this.selectedItem !== item.id) {
        this.writeState('selectedItem', item.id);
      }
      this.expandItem(item.id);
      if (item.href) {
        this.router.navigateByUrl(item.href);
      }
    }

    expandItem(id: string) {
      const currentlyExpanded = this.expandedItems;
      if (currentlyExpanded.includes(id)) {
        this.writeState(
          'expandedItems',
          currentlyExpanded.filter((item) => item !== id)
        );
      } else {
        this.writeState('expandedItems', currentlyExpanded.concat(id));
      }
    }

    isFill(item: TopNavigationItem) {
      return item.id === this.selectedItem;
    }

    onOpenBegin() {
      this.writeState('stage', 'opening');
    }

    onOpenEnd() {
      this.writeState('stage', 'open');
    }

    onCloseBegin() {
      this.writeState('stage', 'closing');
    }

    onCloseEnd() {
      this.writeState('stage', 'closed');
    }

    onRequest(wantsOpen: any) {
      if (wantsOpen) this.open();
      else this.close();
    }

    getTooltip(item: TopNavigationItem) {
      return item.text;
    }
  }
