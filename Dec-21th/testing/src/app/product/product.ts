import { Component, inject, signal } from '@angular/core';
import { Discount } from '../discount';

@Component({
  imports: [],
  selector: 'app-product',
  styleUrl: './product.css',
  templateUrl: './product.html',
})
export class Product {
  productPrice=signal(2000);
  discountService=inject(Discount);
  calculateFinalPrice() {
    const discountPercentage = this.discountService.getDiscountPercentage();
    return this.productPrice() - (this.productPrice() * discountPercentage / 100);
  }

}
