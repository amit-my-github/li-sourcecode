import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AccessCodeListComponent } from './access-code-overview.component';

describe('AccessCodeListComponent', () => {
  let component: AccessCodeListComponent;
  let fixture: ComponentFixture<AccessCodeListComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [AccessCodeListComponent]
    });
    fixture = TestBed.createComponent(AccessCodeListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
