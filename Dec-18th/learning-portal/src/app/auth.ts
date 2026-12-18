import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Auth {
  isLoggedIn = signal(false);

  login(username: string, password: string): boolean {
    this.isLoggedIn.set(
      username === 'admin' && password === '1234'
    );

    return this.isLoggedIn();
  }

  logout() {
    this.isLoggedIn.set(false);
  }

  checkLoggedIn(): boolean {
    return this.isLoggedIn();
  }
}