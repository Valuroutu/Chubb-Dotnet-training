import { Component, inject } from '@angular/core';
import { RouterLink, RouterModule } from '@angular/router';
import { Auth } from '../auth';

@Component({
  imports: [RouterModule,RouterLink],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard {
  readonly auth = inject(Auth);
}
