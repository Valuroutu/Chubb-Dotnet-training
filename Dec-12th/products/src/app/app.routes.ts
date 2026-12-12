import { Routes } from '@angular/router';
import { ProductsInfo } from './products-info/products-info';
import { ProductsDetails } from './products-details/products-details';
import { Nonfound } from './nonfound/nonfound';
import { Home } from './home/home';

export const routes: Routes = [
   { path: '', redirectTo: 'home', pathMatch: 'full' },
   { path: 'home', component: Home },
  { path: 'products', component: ProductsInfo },
  { path: 'product-details/:id/:name', component: ProductsDetails },
  { path: 'product-details/:id', component: ProductsDetails },
  { path: 'product-details', component: ProductsDetails },
  { path: '**', component: Nonfound }
];