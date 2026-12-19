import { provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from '../app.routes';
import { Auth } from '../auth';
import { TicketStore } from '../ticket-store';

describe('ticket details', () => {
  beforeEach(() => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('role');
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideRouter(routes)],
    });
  });

  afterEach(() => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('role');
  });

  it('opens the selected ticket from View and returns to the list', async () => {
    TestBed.inject(Auth).token.set('token');
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/dashboard/ticket');
    harness.routeNativeElement!.querySelector<HTMLButtonElement>('tbody button')!.click();
    await harness.fixture.whenStable();
    harness.detectChanges();

    expect(TestBed.inject(Router).url).toBe('/dashboard/ticket/101');
    expect(harness.routeNativeElement?.textContent).toContain('Laptop not working');
    expect(harness.routeNativeElement?.textContent).toContain('Department: IT');
    expect(harness.routeNativeElement?.textContent).toContain('Priority: High');
    expect(harness.routeNativeElement?.textContent).toContain('Status: Resolved');

    harness.routeNativeElement!.querySelector('app-ticket-details a')!.dispatchEvent(
      new MouseEvent('click', { bubbles: true, cancelable: true })
    );
    await harness.fixture.whenStable();
    expect(TestBed.inject(Router).url).toBe('/dashboard/ticket');
  });

  it('updates when the route changes and handles missing or deleted tickets', async () => {
    TestBed.inject(Auth).token.set('token');
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/dashboard/ticket/101');
    await harness.navigateByUrl('/dashboard/ticket/104');
    expect(harness.routeNativeElement?.textContent).toContain('Printer not responding');

    TestBed.inject(TicketStore).deleteTicket(104);
    harness.detectChanges();
    expect(harness.routeNativeElement?.textContent).toContain('Ticket not found.');

    await harness.navigateByUrl('/dashboard/ticket/invalid');
    expect(harness.routeNativeElement?.textContent).toContain('Ticket not found.');
  });

  it('requires login for a direct details URL', async () => {
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/dashboard/ticket/101');
    expect(TestBed.inject(Router).url).toBe('/login');
  });
});
