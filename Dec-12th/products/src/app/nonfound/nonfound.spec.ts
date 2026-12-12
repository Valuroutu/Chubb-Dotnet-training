import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Nonfound } from './nonfound';

describe('Nonfound', () => {
  let component: Nonfound;
  let fixture: ComponentFixture<Nonfound>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Nonfound],
    }).compileComponents();

    fixture = TestBed.createComponent(Nonfound);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
