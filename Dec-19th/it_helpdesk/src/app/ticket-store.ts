import { Injectable, signal } from '@angular/core';

export type TicketPriority = 'High' | 'Medium' | 'Low';

export interface Ticket {
  id: number;
  issue: string;
  department: string;
  priority: TicketPriority;
  status: string;
}

@Injectable({ providedIn: 'root' })
export class TicketStore {
  private readonly ticketState = signal<Ticket[]>([
    { id: 101, issue: 'Laptop not working', department: 'IT', priority: 'High', status: 'Resolved' },
    { id: 102, issue: 'VPN connection failed', department: 'Finance', priority: 'High', status: 'Resolved' },
    { id: 103, issue: 'Password reset', department: 'HR', priority: 'Low', status: 'Resolved' },
    { id: 104, issue: 'Printer not responding', department: 'HR', priority: 'Medium', status: 'Open' },
    { id: 105, issue: 'Software installation', department: 'IT', priority: 'Low', status: 'Resolved' },
    { id: 106, issue: 'Email access issue', department: 'Finance', priority: 'Medium', status: 'Open' }
  ]);

  readonly tickets = this.ticketState.asReadonly();

  deleteTicket(id: number) {
    this.ticketState.update(tickets => tickets.filter(ticket => ticket.id !== id));
  }
}
