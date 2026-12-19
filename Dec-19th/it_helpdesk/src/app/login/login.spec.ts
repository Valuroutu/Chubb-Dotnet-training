import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { vi } from 'vitest';
import { appConfig } from '../app.config';
import { Auth } from '../auth';
import { Login } from './login';

describe('Login', () => {
  let component: Login;
  let fixture: ComponentFixture<Login>;
  let http: HttpTestingController;

  beforeEach(async () => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('role');
    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [...appConfig.providers, provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(Login);
    component = fixture.componentInstance;
    http = TestBed.inject(HttpTestingController);
    await fixture.whenStable();
  });

  afterEach(() => {
    http.verify();
    localStorage.removeItem('accessToken');
    localStorage.removeItem('role');
  });

  it('logs in and navigates to the dashboard when the button is clicked', () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    const inputs = fixture.nativeElement.querySelectorAll('input') as NodeListOf<HTMLInputElement>;
    inputs[0].value = 'emilys';
    inputs[1].value = 'password';

    fixture.nativeElement.querySelector('button').click();

    const login = http.expectOne('https://dummyjson.com/auth/login');
    expect(login.request.body).toEqual({ username: 'emilys', password: 'password' });
    login.flush({ accessToken: 'test-token' });

    const profile = http.expectOne('https://dummyjson.com/auth/me');
    expect(profile.request.headers.get('Authorization')).toBe('Bearer test-token');
    profile.flush({ username: 'emilys', firstName: 'Emily', role: 'admin' });

    expect(TestBed.inject(Auth).isLoggedIn()).toBe(true);
    expect(TestBed.inject(Auth).role()).toBe('admin');
    expect(navigate).toHaveBeenCalledWith(['/dashboard']);
  });

  it('displays an error and clears authentication when the profile request fails', () => {
    component.login('emilys', 'password');
    http.expectOne('https://dummyjson.com/auth/login').flush({ accessToken: 'test-token' });
    http.expectOne('https://dummyjson.com/auth/me').flush(
      { message: 'Unauthorized' },
      { status: 401, statusText: 'Unauthorized' }
    );

    expect(component.errorMessage()).toBe('Login failed');
    expect(TestBed.inject(Auth).isLoggedIn()).toBe(false);
    expect(localStorage.getItem('accessToken')).toBeNull();
  });
});
