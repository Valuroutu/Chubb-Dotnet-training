import { Component, signal } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
/* import { Products } from './products/products';
import { Home } from './home/home';
import { ContactUs } from './contact-us/contact-us';
import { AboutUs } from './about-us/about-us';
import { ProductDetails } from './product-details/product-details'; */

@Component({
  imports: [RouterOutlet,RouterLink],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('retail-website');
}
