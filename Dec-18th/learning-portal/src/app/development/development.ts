import { Component, inject } from '@angular/core';
import { CourseData } from '../course-data';

@Component({
  imports: [],
  selector: 'app-development',
  styleUrl: './development.css',
  templateUrl: './development.html',
})
export class Development {
  courses=inject(CourseData);
  developmentCourses = this.getDevelopmentCourses();
  getDevelopmentCourses() {
    return this.courses.getCoursesByCategory('Development');
  }
}
