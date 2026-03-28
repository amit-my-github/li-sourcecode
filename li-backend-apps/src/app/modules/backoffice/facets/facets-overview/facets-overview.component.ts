import { Component, OnInit } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable, finalize, tap } from 'rxjs';
import { AppMessages } from 'src/app/constants/app.messages';
import { NgxSpinnerService } from 'ngx-spinner';
import { FacetsService } from 'src/app/services/backoffice/facets/facets.service';
import { IFacetsResponse } from 'src/app/shared/models/facets/facets.model';
import { AppConstants } from 'src/app/constants/app.constants';


@Component({
  selector: 'app-facets-overview',
  templateUrl: './facets-overview.component.html',
  })
export class FacetsOverviewComponent implements OnInit {
  readonly appConstants: typeof AppConstants = AppConstants;
  readonly appMessage: typeof AppMessages = AppMessages;
  pageIndex = 1;
  pageCount = 0;
  pageSize = 0; 
  totalItemCount = 0;
  facetsResponse$!: Observable<IFacetsResponse>;
  constructor(
    private facteService: FacetsService,
    private spinner: NgxSpinnerService
  ) {
  this.pageSize = this.appConstants.PAGE_SIZE;
  } 

  ngOnInit(): void {
    this.facetsResponse$ = this.getAllFacets(
      this.pageIndex,
      this.pageSize 
      );
    }

  private getAllFacets(
    currentPage: number,
    pageSize: number
    
  ): Observable<IFacetsResponse> {
    this.spinner.show();
    let params = new HttpParams()
      .set('start', currentPage.toString())
      .set('rows', pageSize.toString());
    return this.facteService.getAllFacets(params).pipe(
      tap((res: IFacetsResponse) => {
        this.pageCount = Math.ceil(res.totalItems / this.pageSize);
        this.totalItemCount = res.totalItems;
      }),
      finalize(() => {
        this.spinner.hide();
      })
    );
  }

  onPreviousArrowClick(): void {
    if (this.pageIndex > 1) {
      this.pageIndex -= 1;
      this.facetsResponse$ = this.getAllFacets(
        this.pageIndex,
        this.pageSize
        );
      }
  }

  onNextArrowClick(): void {
    if (this.pageIndex < this.pageCount) {
      this.pageIndex += 1;
      this.facetsResponse$ = this.getAllFacets(
        this.pageIndex,
        this.pageSize
        );
    }
  }

  onLimitChange(newLimit: number): void {
    this.pageSize = newLimit;
    this.pageIndex = 1;
    this.facetsResponse$ = this.getAllFacets(
      this.pageIndex,
      this.pageSize
      );
  }

  getRangeLabel(): string {
    const startIndex = (this.pageIndex - 1) * this.pageSize + 1;
    const endIndex = Math.min(this.pageIndex * this.pageSize, this.totalItemCount);
    return `${startIndex} - ${endIndex} of ${this.totalItemCount} results`;
  }

  onPageClick(page: number): void {
    this.pageIndex = page;
    this.facetsResponse$ = this.getAllFacets(
      this.pageIndex,
      this.pageSize
      );
  }
  
}
