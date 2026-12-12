import { Component,inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
@Component({
  imports: [RouterLink],
  selector: 'app-products-details',
  styleUrl: './products-details.css',
  templateUrl: './products-details.html',
})
export class ProductsDetails {
  route = inject(ActivatedRoute);

  productId = this.route.snapshot.paramMap.get('id');
  productName = this.route.snapshot.paramMap.get('name');

  products = [
    { id: 101, name: 'Laptop' },
    { id: 102, name: 'Smartphone' },
    { id: 103, name: 'Monitor' },
    { id: 104, name: 'Keyboard' },
    { id: 105, name: 'Mouse' }
  ];

  product = this.products.find(
    p => p.id === Number(this.productId)
  );

}
