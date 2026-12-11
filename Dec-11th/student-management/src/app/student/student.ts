import { Component, input, output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-student',
  styleUrl: './student.css',
  templateUrl: './student.html',
})
export class Student {
  
  Mathematics = 0;
  Science = 0;
  English = 0;

  marksChanged = output<{
    Mathematics: number;
    Science: number;
    English: number;
  }>();

  onMarkChange() {
    this.marksChanged.emit({
      Mathematics: this.Mathematics,
      Science: this.Science,
      English: this.English
    });
  }
}
