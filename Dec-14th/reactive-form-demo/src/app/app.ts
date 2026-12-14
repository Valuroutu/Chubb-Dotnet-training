import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ReactiveEmployee } from './reactive-employee/reactive-employee';
import { EmployeeSkills } from './employee-skills/employee-skills';
import { CustomerDetails } from './customer-details/customer-details';
import { PurchaseOrder } from './purchase-order/purchase-order';
import { EmployeeData } from './employee-data/employee-data';
import { AccountRegistration } from './account-registration/account-registration';

@Component({
  imports: [RouterOutlet,ReactiveEmployee, EmployeeSkills,CustomerDetails,PurchaseOrder,EmployeeData,AccountRegistration],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('reactive-form-demo');
}
