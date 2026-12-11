import { Service } from '@angular/core';

@Service()
export class Calservice {
    result: number = 0;
    add_numbers(a: number, b: number) {
        this.result = a + b;
        return this.result;
    }
    subtract_numbers(a: number, b: number) {
        this.result = a - b;
        return this.result;
    }
    multiply_numbers(a: number, b: number) {
        this.result = a * b;
        return this.result;
    }
    divide_numbers(a: number, b: number) {
        this.result = a / b;
        return this.result;
    }
}
