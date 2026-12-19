import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Tickets } from './tickets';

describe('Tickets', () => {
  let component: Tickets;
  let fixture: ComponentFixture<Tickets>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Tickets],
      providers: [provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(Tickets);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('filters tickets by priority and restores all tickets', () => {
    const select: HTMLSelectElement = fixture.nativeElement.querySelector('select');
    const rows = () => fixture.nativeElement.querySelectorAll('tbody tr') as NodeListOf<HTMLTableRowElement>;

    fixture.detectChanges();
    expect(rows().length).toBe(6);

    for (const priority of ['High', 'Medium', 'Low']) {
      select.value = priority;
      select.dispatchEvent(new Event('change'));
      fixture.detectChanges();
      expect(rows().length).toBe(2);
      rows().forEach(row => expect(row.cells[3].textContent).toContain(priority));
    }

    select.value = 'All';
    select.dispatchEvent(new Event('change'));
    fixture.detectChanges();
    expect(rows().length).toBe(6);
  });

  it('shows an empty message when no tickets match', () => {
    component.deleteTicket(101);
    component.deleteTicket(102);
    component.selectedPriority.set('High');
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('No tickets match this priority.');
  });
});
