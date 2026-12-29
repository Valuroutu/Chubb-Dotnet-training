
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EmployeeService } from '../employee-service';

export interface Employee {
  id: number;
  name: string;
  position: string;
  salary: number;
}

@Component({
  selector: 'app-employees',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employees.html',
  styleUrl: './employees.css',
})
export class Employees {

  employees: Employee[] = [];

  constructor(private employeeService: EmployeeService) {}

  // GET: Fetch all employees
  getEmployees(): void {
    console.log('Fetching employees...');

    this.employeeService.getEmployees().subscribe({
      next: (data) => {
        this.employees = data;
        console.log('Employees loaded:', this.employees);
      },
      error: (error) => {
        console.error('Error fetching employees:', error);
      }
    });
  }

  // POST: Add employee
  addEmployee(employee: Employee): void {
    this.employeeService.addEmployee(employee).subscribe({
      next: (data) => {
        this.employees = [...this.employees, data];
        console.log('Employee added:', data);
      },
      error: (error) => {
        console.error('Error adding employee:', error);
      }
    });
  }

  // DELETE: Delete employee
  deleteEmployee(id: number): void {
    this.employeeService.deleteEmployee(id).subscribe({
      next: () => {
        this.employees = this.employees.filter(
          emp => emp.id !== id
        );
        console.log('Employee deleted:', id);
      },
      error: (error) => {
        console.error('Error deleting employee:', error);
      }
    });
  }
}
