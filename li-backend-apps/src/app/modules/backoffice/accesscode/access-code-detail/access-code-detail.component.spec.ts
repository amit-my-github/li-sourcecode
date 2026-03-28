import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AccessCodeDetailComponent } from './access-code-detail.component';

describe('AccessCodeDetailComponent', () => {
  let component: AccessCodeDetailComponent;
  let fixture: ComponentFixture<AccessCodeDetailComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [AccessCodeDetailComponent]
    });
    fixture = TestBed.createComponent(AccessCodeDetailComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
