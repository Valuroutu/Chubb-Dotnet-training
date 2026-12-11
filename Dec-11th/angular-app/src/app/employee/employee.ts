import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-employee',
  styleUrl: './employee.css',
  templateUrl: './employee.html',
})
export class Employee {
  /* salary =85000;
  incrementSalary() {
    this.salary += 5000;
  }
  
  decrementSalary() {
    this.salary -= 5000;
  }
  
  resetSalary() {
    this.salary = 85000;
  } */
  employeeId=101;
  employeeName='Santosh kumar';
  designation='Software Engineer';
  salary = 85000;
  experience = 5;
  department='IT';

  updateEmployee() {
    alert('Employee details updated');
    console.log('Employee details updated:', {
      employeeId: this.employeeId,
      employeeName: this.employeeName,
      designation: this.designation,
      salary: this.salary,
      experience: this.experience,
      department: this.department
    });
  }

}
