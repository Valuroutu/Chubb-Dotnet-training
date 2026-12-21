
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Product } from './product';
import { Discount } from '../discount';

describe('Product', () => {

  let component: Product;
  let fixture: ComponentFixture<Product>;
  let mockDiscountService: any;

  beforeEach(async () => {

    mockDiscountService = {
      getDiscountPercentage: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [Product],
      providers: [
        { provide: Discount, useValue: mockDiscountService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Product);
    component = fixture.componentInstance;

  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should calculate final price with 10% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(10);

    expect(component.calculateFinalPrice()).toBe(1800);
  });

  it('should calculate final price with 25% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(25);

    expect(component.calculateFinalPrice()).toBe(1500);
  });

  it('should calculate final price with 0% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(0);

    expect(component.calculateFinalPrice()).toBe(2000);
  });

  it('should calculate final price with 50% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(50);

    expect(component.calculateFinalPrice()).toBe(1000);
  });

  it('should calculate final price with 100% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(100);

    expect(component.calculateFinalPrice()).toBe(0);
  });

});
