import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Temperature } from './temperature';

describe('Temperature', () => {
  let component: Temperature;
  let fixture: ComponentFixture<Temperature>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Temperature],
    }).compileComponents();

    fixture = TestBed.createComponent(Temperature);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
  it('should have initial temperature of 24', () => {
    expect(component.temperature()).toBe(24);
  });

  it('should increment temperature', () => {
    component.increment();
    expect(component.temperature()).toBe(25);
  });

  it('should decrement temperature', () => {
    component.decrement();
    expect(component.temperature()).toBe(23);
  });

  it('should reset temperature', () => {
    component.reset();
    expect(component.temperature()).toBe(24);
  });

  it('increase twice and reset', () => {
    component.increment();
    component.increment();
    expect(component.temperature()).toBe(26);
    component.reset();
    expect(component.temperature()).toBe(24);
  });

  it('should not increment above 30', () => {
    component.temperature.set(30);
    component.increment();
    expect(component.temperature()).toBe(30);
  });


  it('should not decrement below 16', () => {
    component.temperature.set(16);
    component.decrement();
    expect(component.temperature()).toBe(16);
  });

  it('click increment button should increase temperature', () => {
    const incrementButton = fixture.nativeElement.querySelector('#increment');
    incrementButton.click();
    fixture.detectChanges();
    expect(component.temperature()).toBe(25);
  });
  it('click decrement button should decrease temperature', () => {
    const decrementButton = fixture.nativeElement.querySelector('#decrement');
    decrementButton.click();
    fixture.detectChanges();
    expect(component.temperature()).toBe(23);
  });
  it('click reset button should reset temperature', () => {
    const resetButton = fixture.nativeElement.querySelector('#reset');
    resetButton.click();
    fixture.detectChanges();
    expect(component.temperature()).toBe(24);
  });
  it('click reset after incremenent button', () => {
    const incrementButton = fixture.nativeElement.querySelector('#increment');
    const resetButton = fixture.nativeElement.querySelector('#reset');
    incrementButton.click();
    fixture.detectChanges();
    expect(component.temperature()).toBe(25);
    resetButton.click();
    fixture.detectChanges();
    expect(component.temperature()).toBe(24);
  });

});
