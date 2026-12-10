import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-employee',
  styleUrl: './employee.css',
  templateUrl: './employee.html',
})
export class Employee {
  employeeId=101;
  employeeName='Santosh';
  designation='Developer';
  experience=18;
  salary=85000;
  department='IT';
  isDisabled=false;
  website='https://angular.com';

}
