import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-days',
  styleUrl: './days.css',
  templateUrl: './days.html',
})
export class Days {
  selectedDay: string = '';
  day(value: string) {
    this.selectedDay = value;
  }
}
