import { Component, inject } from '@angular/core';
import { RouterLink, RouterModule, RouterOutlet } from '@angular/router';
import { CourseData } from '../course-data';

@Component({
  imports: [RouterModule, RouterLink, RouterOutlet],
  selector: 'app-cloud',
  styleUrl: './cloud.css',
  templateUrl: './cloud.html',
})
export class Cloud {
  courses=inject(CourseData);
  cloudCourses = this.getCloudCourses();
  getCloudCourses() {
    return this.courses.getCoursesByCategory('Cloud');
  }
}
