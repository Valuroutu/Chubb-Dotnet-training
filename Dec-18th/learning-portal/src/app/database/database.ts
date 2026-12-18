import { Component, inject } from '@angular/core';
import { CourseData } from '../course-data';

@Component({
  imports: [],
  selector: 'app-database',
  styleUrl: './database.css',
  templateUrl: './database.html',
})
export class Database {
  courses=inject(CourseData);
  databaseCourses = this.getDatabaseCourses();
  getDatabaseCourses() {
    return this.courses.getCoursesByCategory('Database');
  }
}
