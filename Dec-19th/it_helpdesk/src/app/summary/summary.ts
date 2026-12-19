import { Component, computed, inject } from '@angular/core';
import { Auth } from '../auth';
import { TicketStore } from '../ticket-store';

@Component({
  imports: [],
  selector: 'app-summary',
  styleUrl: './summary.css',
  templateUrl: './summary.html',
})
export class Summary {
  readonly auth = inject(Auth);
  private readonly ticketStore = inject(TicketStore);
  readonly totalTickets = computed(() => this.ticketStore.tickets().length);
  readonly openTickets = computed(() => this.ticketStore.tickets().filter(ticket => ticket.status === 'Open').length);
  readonly resolvedTickets = computed(() => this.ticketStore.tickets().filter(ticket => ticket.status === 'Resolved').length);
}
