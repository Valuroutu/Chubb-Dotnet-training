/* import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Auth } from '../auth';

@Component({
  selector: 'app-login',
  imports: [],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  auth = inject(Auth);
  router = inject(Router);

  errorMessage = signal('');

  login(username: string, password: string) {

    if (this.auth.login(username, password)) {

      this.router.navigate(['/payroll']);

    } else {

      this.errorMessage.set('Invalid username or password');

    }

  }

} */


import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Auth } from '../auth';

@Component({
  selector: 'app-login',
  imports: [],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  auth = inject(Auth);
  router = inject(Router);

  errorMessage = signal('');

  login(username: string, password: string) {

    this.errorMessage.set('');

    this.auth.login(username, password).subscribe({

      next: response => {

        console.log('Login successful');

        this.router.navigate(['/dashboard']);

      },

      error: err => {

        this.errorMessage.set('Login failed');

      }

    });

  }

}