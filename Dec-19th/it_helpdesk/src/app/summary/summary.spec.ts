import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { Auth } from '../auth';
import { TicketStore } from '../ticket-store';
import { Summary } from './summary';

describe('Summary', () => {
  let fixture: ComponentFixture<Summary>;

  beforeEach(async () => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('role');
    await TestBed.configureTestingModule({
      imports: [Summary],
      providers: [provideHttpClient()],
    }).compileComponents();

    fixture = TestBed.createComponent(Summary);
    await fixture.whenStable();
  });

  afterEach(() => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('role');
  });

  it('shows ticket totals and updates them after tickets are deleted', () => {
    const auth = TestBed.inject(Auth);
    auth.token.set('token');
    auth.role.set('admin');
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Total Tickets: 6');
    expect(fixture.nativeElement.textContent).toContain('Open Tickets: 2');
    expect(fixture.nativeElement.textContent).toContain('Resolved Tickets: 4');

    TestBed.inject(TicketStore).deleteTicket(101);
    TestBed.inject(TicketStore).deleteTicket(104);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Total Tickets: 4');
    expect(fixture.nativeElement.textContent).toContain('Open Tickets: 1');
    expect(fixture.nativeElement.textContent).toContain('Resolved Tickets: 3');

    auth.logout();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).not.toContain('Ticket Summary');
  });
});
