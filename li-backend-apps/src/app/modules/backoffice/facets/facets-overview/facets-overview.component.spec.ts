import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FacetsOverviewComponent } from './facets-overview.component';

describe('FacetsOverviewComponent', () => {
  let component: FacetsOverviewComponent;
  let fixture: ComponentFixture<FacetsOverviewComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [FacetsOverviewComponent]
    });
    fixture = TestBed.createComponent(FacetsOverviewComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
