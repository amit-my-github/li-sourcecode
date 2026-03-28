import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PublisherOverviewComponent } from './publisher-overview.component';

describe('PublisherOverviewComponent', () => {
  let component: PublisherOverviewComponent;
  let fixture: ComponentFixture<PublisherOverviewComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [PublisherOverviewComponent]
    });
    fixture = TestBed.createComponent(PublisherOverviewComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
