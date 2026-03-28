import { HttpParams } from '@angular/common/http';
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { NgxSpinnerService } from 'ngx-spinner';
import { Observable, finalize, tap } from 'rxjs';
import { AppConstants } from 'src/app/constants/app.constants';
import { AppMessages } from 'src/app/constants/app.messages';
import { SeriesService } from 'src/app/services/backoffice/series/series.service';
import { SeriesList } from 'src/app/shared/models/series/series.model';

@Component({
  selector: 'app-series-overview',
  templateUrl: './series-overview.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})

export class SeriesOverviewComponent implements OnInit {
  readonly appConstants: typeof AppConstants = AppConstants;
  readonly appMessages: typeof AppMessages = AppMessages;
  totalPages = 1;
  currentPage = 1;
  seriesPerPage = this.appConstants.PAGE_SIZE;
  totalSeries: number = 0;
  series$: Observable<SeriesList>;
  sortColumn: string = '';
  sortOrder: string = AppConstants.SORT_DEFAULT;
  sortInfo: { column: string; order: 'asc' | 'desc' | 'default' } = {
    column: '',
    order: AppConstants.SORT_DEFAULT,
  };
  hoveredColumn: string | null = null;
  rangeLabel: string = '';

  constructor(private seriesService: SeriesService, private spinner: NgxSpinnerService, private cdr: ChangeDetectorRef  ) {
    this.series$ = new Observable<SeriesList>();
  }

  ngOnInit(): void {
    this.series$ = this.getSeries(this.currentPage, this.seriesPerPage);
  }

  getSeries(
    currentPage: number,
    pageSize: number
  ): Observable<SeriesList> {
    this.spinner.show();
    let params = new HttpParams()
      .set('start', currentPage.toString())
      .set('rows', pageSize.toString());

    if (this.sortColumn && this.sortOrder) {
      params = params.set('field', this.sortColumn).set('sort', this.sortOrder);
    }

    return this.seriesService.getAllSeries(params).pipe(
      tap((res: SeriesList) => {
        this.totalPages = Math.ceil(res.totalItems / this.seriesPerPage);
        this.totalSeries = res.totalItems;
        this.cdr.detectChanges();
        this.getRangeLabel();
      }),
      finalize(() => {
        this.spinner.hide();
      })
    );
  }

  onSort(sortInfo: { column: string; order: 'asc' | 'desc' | 'default' }) {
    this.sortInfo = sortInfo;
    this.sortColumn = this.sortInfo.column;
    this.sortOrder = this.sortInfo.order;
    this.series$ = this.getSeries(
      this.currentPage,
      this.seriesPerPage
    );
  }

  onPreviousArrowClick(): void {
    if (this.currentPage > 1) {
      this.currentPage -= 1;
      this.series$ = this.getSeries(
        this.currentPage,
        this.seriesPerPage
      );
    }
  }

  onNextArrowClick(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage += 1;
      this.series$ = this.getSeries(
        this.currentPage,
        this.seriesPerPage
      );
    }
  }

  onLimitChange(newLimit: number): void {
    this.seriesPerPage = newLimit;
    this.currentPage = 1;
    this.series$ = this.getSeries(
      this.currentPage,
      this.seriesPerPage
    );
  }

  private getRangeLabel(): void {
    const startIndex = (this.currentPage - 1) * this.seriesPerPage + 1;
    const endIndex = Math.min(
      this.currentPage * this.seriesPerPage,
      this.totalSeries
    );
   this.rangeLabel = `${startIndex} - ${endIndex} of ${this.totalSeries} results`;
  }

  onPageClick(page: number): void {
    this.currentPage = page;
    this.series$ = this.getSeries(
      this.currentPage,
      this.seriesPerPage
    );
  }
}