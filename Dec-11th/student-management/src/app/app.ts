import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Student } from './student/student';
import { EmployeeList } from './employee-list/employee-list';
import { ProductList } from './product-list/product-list';

@Component({
  imports: [RouterOutlet,ProductList],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  studentName = 'Santosh';

  totalMarks = 0;
  average = 0;
  result = 'Enter marks';

  receiveMarks(marks: {
    Mathematics: number;
    Science: number;
    English: number;
  }) {

    this.totalMarks =
      marks.Mathematics +
      marks.Science +
      marks.English;

    this.average = this.totalMarks / 3;

    if (
      marks.Mathematics >= 35 &&
      marks.Science >= 35 &&
      marks.English >= 35
    ) {
      this.result = 'Pass';
    }
    else {
      this.result = 'Fail';
    }
  }
}
