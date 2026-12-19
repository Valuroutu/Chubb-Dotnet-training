import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TicketStore } from '../ticket-store';

@Component({
  selector: 'app-ticket-details',
  imports: [RouterLink],
  templateUrl: './ticket-details.html',
})
export class TicketDetails {
  private readonly route = inject(ActivatedRoute);
  private readonly ticketStore = inject(TicketStore);
  private readonly params = toSignal(this.route.paramMap, {
    initialValue: this.route.snapshot.paramMap,
  });

  readonly ticket = computed(() => {
    const id = this.params().get('id');
    return this.ticketStore.tickets().find(ticket => String(ticket.id) === id);
  });
}
