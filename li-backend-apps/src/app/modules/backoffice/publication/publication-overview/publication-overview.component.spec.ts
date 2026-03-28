import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PublicationOverviewComponent } from './publication-overview.component';

describe('PublicationOverviewComponent', () => {
  let component: PublicationOverviewComponent;
  let fixture: ComponentFixture<PublicationOverviewComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [PublicationOverviewComponent]
    });
    fixture = TestBed.createComponent(PublicationOverviewComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
