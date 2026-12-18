import { Component,inject } from '@angular/core';
import { Auth } from '../auth';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {

  username = '';
  password = '';
  authservice=inject(Auth);
  router=inject(Router);
  login() {
    if(this.authservice.login(this.username,this.password)) {
      this.router.navigate(['/dashboard']);
    } else {
      alert('Invalid credentials');
    }
  }

  logout() {
    this.authservice.logout();
    this.router.navigate(['/login']);
  }
  checkLoggedIn() {
    return this.authservice.checkLoggedIn();
  }

}
