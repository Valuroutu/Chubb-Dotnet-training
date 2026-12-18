/* import { Component,inject } from '@angular/core';
import { CourseData } from '../course-data';
import { RouterLink, RouterModule, RouterOutlet } from '@angular/router';
@Component({
  imports: [RouterModule, RouterLink, RouterOutlet], 
  selector: 'app-courses',
  styleUrl: './courses.css',
  templateUrl: './courses.html',
})
export class Courses {
  courseData = inject(CourseData);
  getAllCourses() {
    return this.courseData.getAllCourses();
  }
  getCoursesByCategory(category: string) {
    return this.courseData.getCoursesByCategory(category);
  }
  getCourseById(id: number) {
    return this.courseData.getCourseById(id);
  }
} */


import { Component, inject, OnInit } from '@angular/core';
import { CourseData } from '../course-data';
import { ActivatedRoute, RouterLink, RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterLink, RouterOutlet],
  selector: 'app-courses',
  styleUrl: './courses.css',
  templateUrl: './courses.html',
})
export class Courses implements OnInit {

  courseData = inject(CourseData);
  route = inject(ActivatedRoute);

  courses: any[] = [];

  ngOnInit() {
    this.route.queryParamMap.subscribe(params => {

      const category = params.get('category');

      if (!category || category === 'all') {
        this.courses = this.courseData.getAllCourses();
      }
      else {
        this.courses = this.courseData.getCoursesByCategory(category);
      }

    });
  }

  getCourseById(id: number) {
    return this.courseData.getCourseById(id);
  }

  deleteCourse(id: number) {
    this.courses = this.courses.filter(course => course.id !== id);
  }
}
