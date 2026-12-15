import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { LiveScore } from './live-score/live-score';

@Component({
  imports: [RouterOutlet,LiveScore],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('cricket_score');
}
