import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { RxjsDemo } from './rxjs-demo/rxjs-demo';
import { TaskRxjs } from './task-rxjs/task-rxjs';

@Component({
  imports: [RouterOutlet,RxjsDemo, TaskRxjs],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('Rxjs-practice');
}
