import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { PublisherService } from 'src/app/services/backoffice/publisher/publisher.service';
import { AppConstants } from 'src/app/constants/app.constants';
import { IPublisherResponse } from 'src/app/shared/models/publisher/publisher.response.interface';
import { HttpParams } from '@angular/common/http';
import { Observable, finalize, tap } from 'rxjs';
import { AppMessages } from 'src/app/constants/app.messages';
import { NgxSpinnerService } from 'ngx-spinner';

@Component({
  selector: 'app-publisher-overview',
  templateUrl: './publisher-overview.component.html',
  styleUrls: ['./publisher-overview.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
 
export class PublisherOverviewComponent implements OnInit {
  sortColumn: string = '';
  sortOrder: string = 'default';
  sortInfo: { column: string; order: 'asc' | 'desc' | 'default' } = {
    column: '',
    order: 'default',
  };
  readonly appConstants: typeof AppConstants = AppConstants;
  readonly appMessage: typeof AppMessages = AppMessages;
  filterPublishers: string;
  pageIndex = 1;
  pageCount = 0;
  pageSize = this.appConstants.PAGE_SIZE;
  totalItems = 0;
  publishersResponse$!: Observable<IPublisherResponse>;
  hoveredColumn: string | null = null;
  filterIsFree: boolean | null;
  constructor(
    private publisherService: PublisherService,
    private spinner: NgxSpinnerService
  ) {
    this.filterPublishers = '';
    this.filterIsFree = null;
  }

  ngOnInit(): void {
    this.publishersResponse$ = this.getAllPublishers(
      this.pageIndex,
      this.appConstants.PAGE_SIZE,
      this.filterPublishers
    );
  }

  getAllPublishers(
    currentPage: number,
    pageSize: number,
    searchQuery: string
  ): Observable<IPublisherResponse> {
    this.spinner.show();
    let params = new HttpParams()
      .set('start', currentPage.toString())
      .set('rows', pageSize.toString());
    if (searchQuery !== '') {
      params = params.set('q', searchQuery);
    }
    if (this.sortColumn && this.sortOrder) {
      params = params.set('field', this.sortColumn).set('sort', this.sortOrder);
    }
    if (this.filterIsFree !== null) {
      params = params.set('IsFree', this.filterIsFree);
    }
    return this.publisherService.getAllPublishers(params).pipe(
      tap((res: IPublisherResponse) => {
        this.pageCount = Math.ceil(res.totalItems / this.pageSize);
        this.totalItems = res.totalItems;
      }),
      finalize(() => {
        this.spinner.hide();
      })
    );
  }

  onPreviousArrowClick(): void {
    if (this.pageIndex > 1) {
      this.pageIndex -= 1;
      this.publishersResponse$ = this.getAllPublishers(
        this.pageIndex,
        this.pageSize,
        this.filterPublishers
      );
    }
  }

  onNextArrowClick(): void {
    if (this.pageIndex < this.pageCount) {
      this.pageIndex += 1;
      this.publishersResponse$ = this.getAllPublishers(
        this.pageIndex,
        this.pageSize,
        this.filterPublishers
      );
    }
  }

  onLimitChange(newLimit: number): void {
    this.pageSize = newLimit;
    this.pageIndex = 1;
    this.publishersResponse$ = this.getAllPublishers(
      this.pageIndex,
      this.pageSize,
      this.filterPublishers
    );
  }

  getRangeLabel(): string {
    const startIndex = (this.pageIndex - 1) * this.pageSize + 1;
    const endIndex = Math.min(this.pageIndex * this.pageSize, this.totalItems);
    return `${startIndex} - ${endIndex} of ${this.totalItems} results`;
  }

  onPageClick(page: number): void {
    this.pageIndex = page;
    this.publishersResponse$ = this.getAllPublishers(
      this.pageIndex,
      this.pageSize,
      this.filterPublishers
    );
  }

  applyFilter(): void {
    this.publishersResponse$ = this.getAllPublishers(
      this.pageIndex,
      this.pageSize,
      this.filterPublishers
    );
  }

  resetFilter(): void {
    this.filterPublishers = '';
    this.applyFilter();
  }

  onSort(sortInfo: { column: string; order: 'asc' | 'desc' | 'default' }) {
    this.sortInfo = sortInfo;
    this.sortColumn = this.sortInfo.column;
    this.sortOrder = this.sortInfo.order;
    this.publishersResponse$ = this.getAllPublishers(
      this.pageIndex,
      this.appConstants.PAGE_SIZE,
      this.filterPublishers
    );
  }
}
