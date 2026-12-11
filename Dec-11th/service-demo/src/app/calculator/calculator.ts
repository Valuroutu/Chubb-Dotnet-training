import { Component, inject } from '@angular/core';
import { Calservice } from '../calservice';

@Component({
  imports: [],
  selector: 'app-calculator',
  styleUrl: './calculator.css',
  templateUrl: './calculator.html',
})
export class Calculator {
    calculator_service=inject(Calservice);
     get result() {
        return this.calculator_service.result;
    } 
    add=(a: number, b: number) => this.calculator_service.add_numbers(a, b);
    subtract=(a: number, b: number) => this.calculator_service.subtract_numbers(a, b);
    multiply=(a: number, b: number) => this.calculator_service.multiply_numbers(a, b);
    divide=(a: number, b: number) => this.calculator_service.divide_numbers(a, b);

}
