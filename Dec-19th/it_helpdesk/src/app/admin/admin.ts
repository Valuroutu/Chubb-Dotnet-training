import { Component, inject } from '@angular/core';
import { Auth } from '../auth';

@Component({
  imports: [],
  selector: 'app-admin',
  styleUrl: './admin.css',
  templateUrl: './admin.html',
})
export class Admin {
  readonly auth = inject(Auth);
}
