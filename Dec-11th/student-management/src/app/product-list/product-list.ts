import { Component } from '@angular/core';

@Component({
  selector: 'app-product-list',
  imports: [],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css',
})
export class ProductList {
   showProducts = true ;

   products = [
    { id: 1, name: 'Laptop', price: 1000, stock: 10},
    { id: 2, name: 'Chair', price: 50, stock: 5},
    { id: 3, name: 'Watch', price: 200, stock: 0}, 
    { id: 4, name: 'Table', price: 150, stock: 3},
    { id : 5, name: 'Headphones', price: 100, stock: 8}
   ]

   clearProducts() {
       this.products = [];
   }

   toggleProducts() {
       this.showProducts = !this.showProducts;
   }

   deleteProduct(id: number) {
       this.products = this.products.filter(product => product.id !== id);
   }

   selectedCategory = '';

   changeProduct(category: string) {
       this.selectedCategory = category;
   }

   
}