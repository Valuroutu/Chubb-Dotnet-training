import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TicketStore } from '../ticket-store';

@Component({
  imports: [RouterLink],
  selector: 'app-tickets',
  styleUrl: './tickets.css',
  templateUrl: './tickets.html',
})
export class Tickets {
  private readonly ticketStore = inject(TicketStore);
  readonly selectedPriority = signal('All');
  readonly filteredTickets = computed(() => {
    const priority = this.selectedPriority();
    return this.ticketStore.tickets().filter(ticket => priority === 'All' || ticket.priority === priority);
  });

  deleteTicket(id: number) {
    this.ticketStore.deleteTicket(id);
  }
}
