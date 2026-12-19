/* import { Injectable, signal, inject } from '@angular/core';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class Auth {

  isLoggedIn = signal(false);

  router = inject(Router);

  login(username: string, password: string) {

    if (username === 'admin' && password === '1234') {

      this.isLoggedIn.set(true);

      console.log('User logged in successfully');

      this.router.navigate(['/home']);
    }
    else {
      alert('Invalid username or password');
    }
  }

  logout() {

    this.isLoggedIn.set(false);

    console.log('User logged out successfully');

    this.router.navigate(['/login']);
  }
} */


import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap, switchMap, catchError, throwError } from 'rxjs';

interface LoginResponse {
  accessToken: string;
}

interface UserProfile {
  username: string;
  firstName: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {

  http = inject(HttpClient);

  token = signal(localStorage.getItem('accessToken') ?? '');

  role = signal(localStorage.getItem('role') ?? '');

  isLoggedIn = computed(() => this.token() !== '');

  login(username: string, password: string) {

    return this.http.post<LoginResponse>(
      'https://dummyjson.com/auth/login',
      { username, password }
    ).pipe(

      tap(response => {

        localStorage.setItem('accessToken', response.accessToken);

        this.token.set(response.accessToken);

      }),

      switchMap(() =>

        this.http.get<UserProfile>(
          'https://dummyjson.com/auth/me'
        )

      ),

      tap(user => {

        this.role.set(user.role);

        localStorage.setItem('role', user.role);

      }),

      catchError(error => {

        this.logout();

        return throwError(() => error);

      })

    );

  }

  logout() {

    localStorage.removeItem('accessToken');
    localStorage.removeItem('role');

    this.token.set('');
    this.role.set('');

  }

}
