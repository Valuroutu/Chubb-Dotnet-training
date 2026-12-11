import { TestBed } from '@angular/core/testing';
import { Calservice } from './calservice';

describe('Calservice', () => {
  let service: Calservice;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Calservice);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
