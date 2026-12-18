import { Component,inject } from '@angular/core';
import { CourseData } from '../course-data';
import { RouterLink, RouterModule, RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterModule,RouterLink,RouterOutlet],
  selector: 'app-all',
  styleUrl: './all.css',
  templateUrl: './all.html',
})
export class All {
  courseData = inject(CourseData);
  courses = this.getAllCourses();
  getAllCourses() {
    return this.courseData.getAllCourses();
  }
}
