/* import { Component, signal } from '@angular/core';
import { Employee } from './employee/employee';

@Component({
  selector: 'app-root',
  imports: [Employee],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  showEmployee = signal(false);

  salary = signal(50000);

  showComponent() {
    this.showEmployee.set(true);
  }

  hideComponent() {
    this.showEmployee.set(false);
  }

  increaseSalary() {
    this.salary.update(value => value + 5000);
  }

} */

/* import { Component } from '@angular/core';
import { Highlight } from './highlight';
import { FontStyle } from './font-style';
import {
  DatePipe,
  UpperCasePipe,
  LowerCasePipe,
  TitleCasePipe,
  CurrencyPipe,
  DecimalPipe,
  PercentPipe,
  SlicePipe,
  JsonPipe,
  AsyncPipe,
  KeyValuePipe
} from '@angular/common';
@Component({
  selector: 'app-root',
  imports: [Highlight, FontStyle, DatePipe, UpperCasePipe, LowerCasePipe, TitleCasePipe, CurrencyPipe, DecimalPipe, PercentPipe, SlicePipe, JsonPipe, AsyncPipe, KeyValuePipe],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
    selectedHighlight = 'yellow';
    name = 'John Doe';
    salary = 50000;
    joiningDate = new Date();
    performance = 0.85;
    rating = 4.5;
    employee = { id: 1, name: 'John Doe', salary: 50000 };
} */


  import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { MaskPipe } from './mask-pipe';
import { GradePipe } from './grade-pipe';
import { FileSizePipe } from './file-size-pipe';
import { DiscountPipe } from './discount-pipe';
import { Card } from './card/card'; 

@Component({
  selector: 'app-root',
  imports: [CommonModule, MaskPipe, GradePipe, FileSizePipe, DiscountPipe, Card],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  name = 'john doe';
  salary = 50000;
  joiningDate = '2024-01-15';
  performance = 0.85;
  rating = 4.5;

  employee = {
    name: this.name,
    salary: this.salary,
    joiningDate: this.joiningDate,
    performance: this.performance,
    rating: this.rating,
  };

  policyNumber = '1234567890';
  accountNumber = '9876543210';
  mobileNumber = '1234567890';

  grade = 85;


}