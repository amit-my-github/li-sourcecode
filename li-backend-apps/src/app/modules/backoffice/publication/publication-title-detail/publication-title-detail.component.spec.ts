import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PublicationTitleDetailComponent } from './publication-title-detail.component';

describe('PublicationTitleDetailComponent', () => {
  let component: PublicationTitleDetailComponent;
  let fixture: ComponentFixture<PublicationTitleDetailComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [PublicationTitleDetailComponent]
    });
    fixture = TestBed.createComponent(PublicationTitleDetailComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
