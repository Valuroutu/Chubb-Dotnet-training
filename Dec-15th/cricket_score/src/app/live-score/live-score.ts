import { Component, OnDestroy } from '@angular/core';
import { BehaviorSubject, interval, Subscription } from 'rxjs';
import { AsyncPipe } from '@angular/common'; 

@Component({
  imports: [AsyncPipe],
  selector: 'app-live-score',
  styleUrl: './live-score.css',
  templateUrl: './live-score.html',
})
export class LiveScore implements OnDestroy {
  liveScore = new BehaviorSubject<number>(0);
  notifications = new BehaviorSubject<string>('');
  user1?: Subscription;
  user2?: Subscription;

  subscribeUser1(){
    this.user1?.unsubscribe();
    this.user1=this.notifications.subscribe(message=> {
      console.log('User 1 received message:', message);
      console.log('User 1 notifications:', this.liveScore.value);
    });
  }

  subscribeUser2(){
    this.user2?.unsubscribe();
    this.user2=this.notifications.subscribe(message => {
      console.log('User 2 received message:', message);
      console.log('User 2 notifications:', this.liveScore.value);
    });
  }
  unsubscribeUser1() {
    this.user1?.unsubscribe();
  }

  unsubscribeUser2() {
    this.user2?.unsubscribe();
  }

  
  addOneRun() {
    this.liveScore.next(this.liveScore.value + 1);
    this.addNotification(`Added 1 run, current score: ${this.liveScore.value}`);
  }
  addFourRuns() {
    this.liveScore.next(this.liveScore.value + 4);
    this.addNotification(`Added 4 runs, current score: ${this.liveScore.value}`);
  }
  addSixRuns() {
    this.liveScore.next(this.liveScore.value + 6);
    this.addNotification(`Added 6 runs, current score: ${this.liveScore.value}`);
  }
  resetScore() {
    this.liveScore.next(0);
    this.addNotification(`Score reset, current score: ${this.liveScore.value}`);
  }
  addNotification(notification: string) {
    this.notifications.next(`Score updated: ${notification}`);
  }
  ngOnDestroy() {
    this.user1?.unsubscribe();
    this.user2?.unsubscribe();
    this.liveScore.complete();
    this.notifications.complete();
  }

}
