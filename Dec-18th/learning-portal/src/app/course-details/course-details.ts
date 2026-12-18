import { Component, inject } from '@angular/core';
import { CourseData } from '../course-data';
import { ActivatedRoute, RouterLink, RouterOutlet } from '@angular/router';
@Component({
  imports: [RouterLink,RouterOutlet],
  selector: 'app-course-details',
  styleUrl: './course-details.css',
  templateUrl: './course-details.html',
})
export class CourseDetails {
  courseData = inject(CourseData);
  route = inject(ActivatedRoute);  
  courseId = this.route.snapshot.paramMap.get('id');
  course = this.courseData.courses.find(c => c.id === Number(this.courseId));
}
