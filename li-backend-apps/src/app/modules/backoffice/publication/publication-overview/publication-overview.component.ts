import { HttpParams } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { NgxSpinnerService } from 'ngx-spinner';
import { Observable, finalize, tap } from 'rxjs';
import { AppConstants } from 'src/app/constants/app.constants';
import { AppMessages } from 'src/app/constants/app.messages';
import { PublicationTitleService } from 'src/app/services/backoffice/publicationtitle/publicationtitle.service';
import { IPublicationResponse } from 'src/app/shared/models/publications/publicationtitle.response.interface';
import { ActivatedRoute, Router } from '@angular/router';
import { AccessCodeService } from 'src/app/services/backoffice/accesscode/accesscode.service';

@Component({
  selector: 'app-publication-overview',
  templateUrl: './publication-overview.component.html',
  styleUrls: ['./publication-overview.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PublicationOverviewComponent implements OnInit {
  sortColumn: string = '';
  sortOrder: string = 'default';
  sortInfo: { column: string; order: 'asc' | 'desc' | 'default' } = {
    column: '',
    order: 'default',
  };
  readonly appConstants: typeof AppConstants = AppConstants;
  readonly appMessages: typeof AppMessages = AppMessages;
  filterPublicationTitles: string | null;
  pageIndex = 1;
  pageCount = 1;
  pageSize = this.appConstants.PAGE_SIZE;
  totalItems = 0;
  publicationsTitleResponse$!: Observable<IPublicationResponse>;
  hoveredColumn: string | null = null;
  externalCode: string | null;
  isActive: boolean | null;
  isFeed:boolean|null;
  isFree: boolean | null;
  types = [this.appConstants.PUBLICATION_TYPE_ANY, 'BLOG', 'BOOK', 'COLLECTION', 'COMMENT', 'DIGIBIEB', 'GOVMNT', 'INTERNAL', 'JOURNAL', 'MODEL', 'NEWSLETTER', 'OTHER', 'REF_GUIDE', 'TOOL', 'TOPIC', 'WEBSITE'];
  accessCode!: string
  typeSelected: string | null;
  constructor(
    private publicationService: PublicationTitleService,
    private accessCodeService: AccessCodeService,
    private spinner: NgxSpinnerService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.filterPublicationTitles = null;
    this.isActive = null;
    this.typeSelected = this.appConstants.PUBLICATION_TYPE_ANY;
    this.externalCode = null;
    this.isFree =null;
    this.isFeed= null;
    this.route.params.subscribe(params => {
      this.accessCode = params['accessCode'];
    })
  }

  ngOnInit(): void {
    this.loadPublicationTitlesData();
  }

  onPreviousArrowClick(): void {
    if (this.pageIndex > 1) {
      this.pageIndex -= 1;
      this.loadPublicationTitlesData();
    }
  }

  onNextArrowClick(): void {
    if (this.pageIndex < this.pageCount) {
      this.pageIndex += 1;
      this.loadPublicationTitlesData();
    }
  }

  onLimitChange(newLimit: number): void {
    this.pageSize = newLimit;
    this.pageIndex = 1;
    this.loadPublicationTitlesData();
  }

  getRangeLabel(): string {
    const startIndex = (this.pageIndex - 1) * this.pageSize + 1;
    const endIndex = Math.min(this.pageIndex * this.pageSize, this.totalItems);
    return `${startIndex} - ${endIndex} of ${this.totalItems} results`;
  }

  onPageClick(page: number): void {
    this.pageIndex = page;
    this.loadPublicationTitlesData();
  }

  applyFilter(): void {
    this.loadPublicationTitlesData();
  }

  resetFilter(): void {
    this.filterPublicationTitles = '';
    this.isActive = null;
    this.isFeed = null;
    this.applyFilter();
  }

  onSort(sortInfo: { column: string; order: 'asc' | 'desc' | 'default' }) {
    this.sortInfo = sortInfo;
    this.sortColumn = this.sortInfo.column;
    this.sortOrder = this.sortInfo.order;
    this.loadPublicationTitlesData();
  }

  navigateToDetail(id: number) {
    this.router.navigate(['backoffice/publication-titles', id]);
  }

  loadPublicationTitles(): Observable<IPublicationResponse> {
    this.spinner.show();
    let params = new HttpParams()
      .set('start', this.pageIndex.toString())
      .set('rows', this.pageSize.toString());

    if (this.filterPublicationTitles !== null) {
      params = params.set('q', this.filterPublicationTitles);
    }
    if (this.sortColumn && this.sortOrder) {
      params = params.set('field', this.sortColumn).set('sort', this.sortOrder);
    }
    if (this.externalCode !== null) {
      params = params.set('extcode', this.externalCode);
    }
    if (this.typeSelected !== null && this.typeSelected !== this.appConstants.PUBLICATION_TYPE_ANY) {
      params = params.set('type', this.typeSelected)
    }
    if (this.isFree !== null) {
      params = params.set('isFree', this.isFree);
    }
    if (this.isActive !== null) {
      params = params.set('isActive', this.isActive);
    }
    if (this.isFeed !== null) {
      params = params.set('isFeed', this.isFeed);
    }
    const observable = this.accessCode ? 
    this.accessCodeService.getPublicationTitles(`${this.accessCode}/publicationtitles`, params) :
    this.publicationService.getAllPublication(params);
    return observable.pipe(
        tap((data) => {
          this.pageCount = Math.ceil(data.totalItems / this.pageSize);
          this.totalItems = data.totalItems;

        }),
        finalize(() => {
          this.spinner.hide();
        })
      );
  }

  onTypeSelected(event: string): void {
    this.typeSelected = event;
  }

  private loadPublicationTitlesData(): void {
    this.publicationsTitleResponse$ = this.loadPublicationTitles();
  }

}

