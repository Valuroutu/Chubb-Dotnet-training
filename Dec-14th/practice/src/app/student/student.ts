import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-student',
  styleUrl: './student.css',
  templateUrl: './student.html',
})
export class Student {
  students = [
{ name: 'Rahul', marks: 85 },
{ name: 'Priya', marks: 72 },
{ name: 'David', marks: 45 },
{ name: 'Sneha', marks: 30 },
{ name: 'Arjun', marks: 95 }
];
}
