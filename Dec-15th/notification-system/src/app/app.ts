import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { RxjsDemo } from './rxjs-demo/rxjs-demo';
import { ShoppingCart } from './shopping-cart/shopping-cart';

@Component({
  imports: [RouterOutlet,RxjsDemo,ShoppingCart],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('notification-system');
}
