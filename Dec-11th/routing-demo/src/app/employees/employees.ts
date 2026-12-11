import { Component } from '@angular/core';
import {RouterLink} from '@angular/router';
@Component({
  imports: [RouterLink],
  selector: 'app-employees',
  styleUrl: './employees.css',
  templateUrl: './employees.html',
})
export class Employees {
  employees=[
    {id: 101, name: 'John Doe'},
    {id: 102, name: 'Jane Smith'},
    {id: 103, name: 'Mike Johnson'}
  ];
}
