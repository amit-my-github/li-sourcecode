import { HttpParams } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { NgxSpinnerService } from 'ngx-spinner';
import { Observable, finalize, tap } from 'rxjs';
import { AppConstants } from 'src/app/constants/app.constants';
import { AppMessages } from 'src/app/constants/app.messages';
import { AccessCodeService } from 'src/app/services/backoffice/accesscode/accesscode.service';
import { AccessCodeList } from 'src/app/shared/models/accesscode/accesscode.model';

@Component({
  selector: 'app-access-code-overview',
  templateUrl: './access-code-overview.component.html',
  styleUrls: ['./access-code-overview.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AccessCodeListComponent implements OnInit {
  readonly appConstants: typeof AppConstants = AppConstants;
  readonly appMessages: typeof AppMessages = AppMessages;
  currentPage = 1;
  totalPages = 1;
  accessCodesPerPage = this.appConstants.PAGE_SIZE;
  pages: (string | number)[] = [];
  filterAccessCode: string = '';
  totalAccessCode: number = 0;
  accessCodes$: Observable<AccessCodeList>;
  filterIsFree!: boolean | null;
  sortColumn: string = '';
  sortOrder: string = AppConstants.SORT_DEFAULT;
  sortInfo: { column: string; order: 'asc' | 'desc' | 'default' } = {
    column: '',
    order: AppConstants.SORT_DEFAULT,
  };
  hoveredColumn: string | null = null;

  constructor(
    private accessCodeService: AccessCodeService,
    private spinner: NgxSpinnerService, private router: Router
  ) {
    this.accessCodes$ = new Observable<AccessCodeList>();
  }

  ngOnInit(): void {
    this.refreshAccessCodes();
  }

  getAccessCodes(
    currentPage: number,
    pageSize: number
  ): Observable<AccessCodeList> {
    this.spinner.show();
    let params = new HttpParams()
      .set('start', currentPage.toString())
      .set('rows', pageSize.toString());
    if (this.filterAccessCode !== '') {
      params = params.set('q', this.filterAccessCode);
    }
    if (this.sortColumn && this.sortOrder) {
      params = params.set('field', this.sortColumn).set('sort', this.sortOrder);
    }

    if (this.filterIsFree != null) {
      params = params.set('isFree', this.filterIsFree ? 'true' : 'false');
    }

    return this.accessCodeService.getAllAccessCodes(params).pipe(
      tap((res: AccessCodeList) => {
        this.totalPages = Math.ceil(res.totalItems / this.accessCodesPerPage);
        this.totalAccessCode = res.totalItems;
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
    this.accessCodes$ = this.getAccessCodes(
      this.currentPage,
      this.accessCodesPerPage
    );
  }

  onPreviousArrowClick(): void {
    if (this.currentPage > 1) {
      this.currentPage -= 1;
      this.accessCodes$ = this.getAccessCodes(
        this.currentPage,
        this.accessCodesPerPage
      );
    }
  }

  onNextArrowClick(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage += 1;
      this.accessCodes$ = this.getAccessCodes(
        this.currentPage,
        this.accessCodesPerPage
      );
    }
  }

  onLimitChange(newLimit: number): void {
    this.accessCodesPerPage = newLimit;
    this.currentPage = 1;
    this.accessCodes$ = this.getAccessCodes(
      this.currentPage,
      this.accessCodesPerPage
    );
  }

  getRangeLabel(): string {
    const startIndex = (this.currentPage - 1) * this.accessCodesPerPage + 1;
    const endIndex = Math.min(
      this.currentPage * this.accessCodesPerPage,
      this.totalAccessCode
    );
    return `${startIndex} - ${endIndex} of ${this.totalAccessCode} results`;
  }

  onPageClick(page: number): void {
    this.currentPage = page;
    this.accessCodes$ = this.getAccessCodes(
      this.currentPage,
      this.accessCodesPerPage
    );
  }

  applyFilter(): void {
    this.refreshAccessCodes();
  }

  resetFilter(): void {
    this.filterAccessCode = '';
    this.filterIsFree = null;
    this.applyFilter();
  }

  private refreshAccessCodes(): void {
    this.accessCodes$ = this.getAccessCodes(
      this.currentPage,
      this.accessCodesPerPage
    );
  }

  navigateToDetail(accessCode: string) {
    this.router.navigate(['backoffice/accesscodes', accessCode, 'publicationtitles']);
  }
  
}
