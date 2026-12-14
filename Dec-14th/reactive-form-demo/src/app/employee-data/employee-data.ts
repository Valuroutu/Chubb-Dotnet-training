import { Component } from '@angular/core';
import { FormGroup, FormControl, ReactiveFormsModule,Validators,FormArray } from '@angular/forms';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-employee-data',
  styleUrl: './employee-data.css',
  templateUrl: './employee-data.html',
})
export class EmployeeData {
  Employee_data= new FormGroup({
    name: new FormControl('', Validators.required),
    email: new FormControl('', [Validators.required, Validators.email]),
    experience: new FormArray([
      this.createExperience()
    ])
    
  })
  createExperience() {
    return new FormGroup({
      company_name: new FormControl('', Validators.required),
      designation: new FormControl('', Validators.required),
      years_of_experience: new FormControl('', Validators.required),
      previous_salary: new FormControl('', Validators.required)
    })
}
  get experience() {
    return this.Employee_data.controls.experience;
  }
  addExperience() {
    this.experience.push(this.createExperience());
  }
  removeExperience(index: number) {
    this.experience.removeAt(index);
  }
  submitForm(){
    console.log(this.Employee_data.value);
    alert('Form submitted successfully');
  }
  resetForm(){
    this.Employee_data.reset();
    this.experience.clear();

  }
  totalExperience() {
    let total=0;
    for (let exp of this.experience.controls) {
      total += Number(exp.get('years_of_experience')?.value) || 0;
    }
    return total;
}
totalCompanies(){
  let total=0;
  for (let exp of this.experience.controls) {
    if (exp.get('company_name')?.value) {
      total += 1;
    }
  }
  return total;
}
}


