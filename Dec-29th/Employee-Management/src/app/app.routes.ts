import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Employees } from './employees/employees';
import { ContactUs } from './contact-us/contact-us';


export const routes: Routes = [
    {path: '', redirectTo: '/home', pathMatch: 'full'},
    {path:'home', component: Home},
    {path:'employees',component: Employees},
    {path:'contact-us', component: ContactUs}
];
