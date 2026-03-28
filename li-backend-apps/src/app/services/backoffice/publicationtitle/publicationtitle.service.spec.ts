import { TestBed } from '@angular/core/testing';

import { PublicationTitleService } from './publicationtitle.service';

describe('PublicationtitleService', () => {
  let service: PublicationTitleService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PublicationTitleService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
