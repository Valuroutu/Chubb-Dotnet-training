import { Routes } from '@angular/router';
import { Cities } from './cities/cities';
import { Days } from './days/days';
import { Products } from './products/products';
import { Student } from './student/student';


export const routes: Routes = [
    { path: 'cities', component: Cities },
    { path: 'days', component: Days },
    {path:'products', component: Products },
    {path:'student', component: Student }
];
