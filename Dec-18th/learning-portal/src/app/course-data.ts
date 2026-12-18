import { Service } from '@angular/core';

@Service()
export class CourseData {
    courses = [
    {
      id: 101,
      courseName: 'Angular Fundamentals',
      category: 'Development',
      duration: '40 hours',
      fee: 5000,
      description: 'Learn Angular components, routing, services and forms.'
    },
    {
      id: 102,
      courseName: 'Azure Fundamentals',
      category: 'Cloud',
      duration: '24 hours',
      fee: 4000,
      description: 'Learn cloud computing concepts and Microsoft Azure.'
    },
    {
      id: 103,
      courseName: 'Python Programming',
      category: 'Development',
      duration: '30 hours',
      fee: 3500,
      description: 'Learn Python programming from basics to advanced concepts.'
    },
    {
      id: 104,
      courseName: 'AWS Fundamentals',
      category: 'Cloud',
      duration: '25 hours',
      fee: 4500,
      description: 'Understand AWS cloud services and infrastructure.'
    },
    {
      id: 105,
      courseName: 'SQL Fundamentals',
      category: 'Database',
      duration: '20 hours',
      fee: 3000,
      description: 'Learn SQL queries, joins and database operations.'
    },
    {
      id: 106,
      courseName: 'MongoDB',
      category: 'Database',
      duration: '15 hours',
      fee: 2500,
      description: 'Learn NoSQL database concepts and MongoDB operations.'
    }
  ];

  getAllCourses() {
    return this.courses;
  }

  getCourseById(id: number) {
    return this.courses.find(course => course.id === id);
  }
  getCoursesByCategory(category: string) {
    return this.courses.filter(course => course.category === category);
  }
}
