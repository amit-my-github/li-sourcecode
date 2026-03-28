import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddPublicationTitleComponent } from './add-publication-title.component';

describe('AddPublicationTitleComponent', () => {
  let component: AddPublicationTitleComponent;
  let fixture: ComponentFixture<AddPublicationTitleComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [AddPublicationTitleComponent]
    });
    fixture = TestBed.createComponent(AddPublicationTitleComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
