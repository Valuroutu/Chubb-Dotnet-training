import { provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from './app.routes';
import { Auth } from './auth';

describe('dashboard and admin routes', () => {
  beforeEach(() => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('role');
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideRouter(routes)]
    });
  });

  afterEach(() => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('role');
  });

  it('allows admins to open the summary', async () => {
    const auth = TestBed.inject(Auth);
    auth.token.set('token');
    auth.role.set('admin');
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/dashboard/Summary');
    expect(TestBed.inject(Router).url).toBe('/dashboard/Summary');
    expect(harness.routeNativeElement?.textContent).toContain('Ticket Summary');
  });

  it('redirects non-admin users away from the summary', async () => {
    const auth = TestBed.inject(Auth);
    auth.token.set('token');
    auth.role.set('user');
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/dashboard/Summary');
    expect(TestBed.inject(Router).url).toBe('/dashboard/ticket');
    expect(harness.routeNativeElement?.textContent).not.toContain('Ticket Summary');
  });

  it('redirects logged-out users to login', async () => {
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/dashboard/Summary');
    expect(TestBed.inject(Router).url).toBe('/login');
  });

  it('opens the dashboard with all tickets', async () => {
    TestBed.inject(Auth).token.set('token');
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/dashboard');
    expect(TestBed.inject(Router).url).toBe('/dashboard/ticket');
    expect(harness.routeNativeElement?.querySelector('select')?.value).toBe('All');
    expect(harness.routeNativeElement?.querySelectorAll('tbody tr').length).toBe(6);
  });

  it('allows admins to open the administration page', async () => {
    const auth = TestBed.inject(Auth);
    auth.token.set('token');
    auth.role.set('admin');
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/admin');
    expect(TestBed.inject(Router).url).toBe('/admin');
    expect(harness.routeNativeElement?.textContent).toContain('Admin Page');
    auth.logout();
    harness.detectChanges();
    expect(harness.routeNativeElement?.textContent).not.toContain('Admin Page');
  });

  it('redirects non-admin users away from administration', async () => {
    const auth = TestBed.inject(Auth);
    auth.token.set('token');
    auth.role.set('user');
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/admin');
    expect(TestBed.inject(Router).url).toBe('/dashboard/ticket');
  });

  it('redirects logged-out users away from administration', async () => {
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/admin');
    expect(TestBed.inject(Router).url).toBe('/login');
  });
});
