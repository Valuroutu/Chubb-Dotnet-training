import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { ProductService, ProductModel } from '../product-service';

@Component({
  selector: 'app-product',
  standalone: true,
  templateUrl: './product.html',
  styleUrl: './product.css'
})
export class Product implements OnInit {

  products: ProductModel[] = [];
  loading = true;
  error = '';

  constructor(
    private productService: ProductService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.getProducts();
  }

  getProducts(): void {
    this.productService.getProducts().subscribe({
      next: (data) => {
        console.log('Products received:', data);

        this.products = data;
        this.loading = false;

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('API Error:', err);
        this.error = 'Unable to load products';
        this.loading = false;

        this.cdr.detectChanges();
      }
    });
  }
}