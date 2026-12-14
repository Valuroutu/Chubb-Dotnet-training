import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-cities',
  styleUrl: './cities.css',
  templateUrl: './cities.html',
})
export class Cities {
  allCities = ['Hyderabad', 'Mumbai', 'Delhi', 'Pune', 'Chennai'];

cities = [...this.allCities];

deleteCity(city: string) {
    this.cities = this.cities.filter(c => c !== city);
}

clearAll() {
    this.cities = [];
    
}

getAllCities() {
    this.cities = [...this.allCities];
}
}
