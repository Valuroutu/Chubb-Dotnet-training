import { Component, signal } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-temperature',
  styleUrl: './temperature.css',
  templateUrl: './temperature.html',
})
export class Temperature {
  temperature = signal(24);
  increment() {
    if(this.temperature()<30)
      this.temperature.update(t => t + 1);
  }
  decrement() {
    if(this.temperature()>16)
      this.temperature.update(t => t - 1);
  }
  reset(){
    this.temperature.set(24);
  }
}
