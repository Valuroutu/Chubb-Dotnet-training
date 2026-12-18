import { Routes } from '@angular/router';
import { authGuard } from './auth-guard';
import { Home } from './home/home';
import { Courses } from './courses/courses';
import { Dashboard } from './dashboard/dashboard';
import { Login } from './login/login';
import { All } from './all/all';
import { Development } from './development/development';
import { Cloud } from './cloud/cloud';
import { Database } from './database/database';
import { Profile } from './profile/profile';
import {Progress} from './progress/progress';
import { CourseDetails } from './course-details/course-details';

export const routes: Routes = [
    {path:'',redirectTo:'home',pathMatch:'full'},
    {path:'home',component:Home},
    {path:'courses',component:Courses,
       /*  children: [
            {path:'',redirectTo:'all',pathMatch:'full'},
            {path:'all',component:All},
            {path:'development',component:Development},
            {path:'cloud',component:Cloud},
            {path:'database',component:Database},

        ] */
    },
    {path:'course-details/:id',component:CourseDetails},
    {path:'dashboard',component:Dashboard,canActivate:[authGuard],
        children:[
            {path:'profile',component:Profile},
            {path:'progress',component:Progress}
        ]
    },
    {path:'login',component:Login}
];
