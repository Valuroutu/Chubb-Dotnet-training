import { Component } from '@angular/core';
import { FormArray, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { JsonPipe } from '@angular/common';
@Component({
  imports: [ReactiveFormsModule,JsonPipe],
  selector: 'app-customer-details',
  styleUrl: './customer-details.css',
  templateUrl: './customer-details.html',
})
export class CustomerDetails {
  customerForm=new FormGroup({
    name: new FormControl('', Validators.required),
    phone: new FormControl('', Validators.required),
    cust_address:new FormArray([
      new FormControl('', [Validators.required, Validators.minLength(5)])
    ])
  });

  get cust_address() {
    return this.customerForm.get('cust_address') as FormArray;
  }
  addAddress() {
    this.cust_address.push(new FormControl('', [Validators.required, Validators.min(5)]));
  }
  removeAddress(index: number) {
    this.cust_address.removeAt(index);
  }
  submitForm(){
    if (this.customerForm.valid) {
      console.log(this.customerForm.value);
      alert('Form submitted successfully');
      this.customerForm.reset();
      (this.customerForm.controls.cust_address as FormArray).clear();
    } else {
      console.log('Form is invalid');
    }
  }
  form_reset(){
    this.customerForm.reset();
    (this.customerForm.controls.cust_address as FormArray).clear();
  }
  }



  