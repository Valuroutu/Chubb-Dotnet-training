import { Component, OnDestroy } from '@angular/core';
import { BehaviorSubject, interval, Subscription } from 'rxjs';
import { AsyncPipe } from '@angular/common';    
@Component({
  imports: [AsyncPipe],
  selector: 'app-shopping-cart',
  styleUrl: './shopping-cart.css',
  templateUrl: './shopping-cart.html',
})
export class ShoppingCart implements OnDestroy {

  cart = new BehaviorSubject<number>(0);

  notifications = new BehaviorSubject<string>('');

  user1?: Subscription;
  user2?: Subscription;

  subscribeUser1() {

    this.user1?.unsubscribe();

    this.user1 = this.notifications.subscribe(message => {
      console.log('User 1:', message);
      console.log('Cart value:', this.cart.value);
    });

  }

  subscribeUser2() {

    this.user2?.unsubscribe();

    this.user2 = this.notifications.subscribe(message => {

      console.log('User 2:', message);
      console.log('Cart value:', this.cart.value);
    });

  }

  sendNotification() {

    this.notifications.next('New order received');

  }

  unsubscribeUser1() {

    this.user1?.unsubscribe();

  }

  unsubscribeUser2() {

    this.user2?.unsubscribe();

  }

  ngOnDestroy() {

    this.user1?.unsubscribe();
    this.user2?.unsubscribe();
    this.notifications.complete();

  }
  addToCart() {
    this.cart.next(this.cart.value + 1);
    this.sendNotification();
  }

  removeFromCart() {
    this.cart.next(this.cart.value - 1);
    this.sendNotification();
  }

  clearCart() {
    this.cart.next(0);
    this.sendNotification();
  }

} 