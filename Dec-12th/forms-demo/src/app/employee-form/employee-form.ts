import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-employee-form',
  styleUrl: './employee-form.css',
  templateUrl: './employee-form.html',
})
export class EmployeeForm {
  employee = {
    name: '' as string,
    email: '' as string,
    department: '' as string,
    salary: null as number | null
  };
  submitted = false;

  registerEmployee() {
    this.submitted = true;
    console.log(this.employee);
  }
}
