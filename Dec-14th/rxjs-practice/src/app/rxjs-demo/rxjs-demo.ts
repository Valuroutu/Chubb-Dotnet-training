import { Component } from '@angular/core';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-rxjs-demo',
  imports: [],
  templateUrl: './rxjs-demo.html',
  styleUrl: './rxjs-demo.css'
})
export class RxjsDemo {

  startObservable() {

  console.log('Step 1: Creating Observable');

  let observable = new Observable<number>(subscriber => {

    console.log('Step 3: Observable started');

    subscriber.next(10);
    subscriber.next(20);
    subscriber.complete();
    subscriber.next(30);
    subscriber.next(40);

   

  });

  console.log('Step 2: Subscribing');

  observable.subscribe(value => {
    console.log('Received:', value);
  });//Lazy subscription, Observable starts only when subscribed 

  console.log('Step 4: Finished');

}

}