import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-contact-us',
  styleUrl: './contact-us.css',
  templateUrl: './contact-us.html',
})
export class ContactUs {
  user_name:string = '';
  user_email:string = '';
  user_phone:string = '';
  user_message:string = '';
  user_subject:string = '';
  welcomeMessage:boolean = false;
  submitForm() {
    if (this.user_name && this.user_email && this.user_phone && this.user_message && this.user_subject) {
      console.log('Form submitted successfully!');
      this.welcomeMessage = true;
      // You can add your form submission logic here
    } else {
      console.log('Form is invalid.');
    }
  }
}
      