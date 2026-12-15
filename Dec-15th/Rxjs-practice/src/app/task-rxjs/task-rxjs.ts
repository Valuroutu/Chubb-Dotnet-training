import { Component } from '@angular/core';
import { of,map,filter,take,from,interval } from 'rxjs';



@Component({
  imports: [],
  selector: 'app-task-rxjs',
  styleUrl: './task-rxjs.css',
  templateUrl: './task-rxjs.html',
})
export class TaskRxjs {
  startObservable() {
    console.log('Starting Observable');
    console.log('Starting Numbers Observable');
    let number = of(1, 2, 3, 4, 5);
    let salaries = from([100000, 20000, 3000000, 4000000, 5000]);
    number.pipe(

      map(value => value * value)
    ).subscribe(value => {
      console.log(value);
    });
    console.log('Starting Salaries Observable');
    salaries.pipe(
      filter(value => value > 50000)
    ).subscribe(value => {
      console.log(value);
    });

    console.log('Starting Interval Observable');
    interval(1000).pipe(
      take(10)
    ).subscribe(value => {
      console.log(value);
    });

    console.log('starting multliple of 5');
    //need to stop after 10 multiples of 5
    interval(1000).pipe(
      map(value => (value + 1) * 5),
      take(10)
    ).subscribe(value => {
      console.log(value);
    });

    console.log('generating numbers every and filtering the odd one')
    interval(1000).pipe(
      filter(value => value % 2 !== 0),
      map(value => value * value),
      take(5)
    ).subscribe(value => {
      console.log('Filtered and doubled odd number:');
      console.log(value);
    });
  }
}
