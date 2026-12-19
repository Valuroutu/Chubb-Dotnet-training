import { Routes } from '@angular/router';
import { authGuard } from './auth-guard';
import { adminGuard } from './admin-guard';
import { Home } from './home/home';     
import { Dashboard } from './dashboard/dashboard';
import { Admin } from './admin/admin';
import { Login } from './login/login';
import { Tickets } from './tickets/tickets';
import { TicketDetails } from './ticket-details/ticket-details';
import { Summary } from './summary/summary';
export const routes: Routes = [
    { path: '', redirectTo: '/home', pathMatch: 'full' },
    { path: 'home', component: Home },
    {path:'dashboard', component: Dashboard,
        canActivate: [authGuard],
        children: [
            {path:'', redirectTo:'ticket', pathMatch:'full'},
            {path:'ticket/:id',component:TicketDetails},
            {path:'ticket',component:Tickets},
            {path:'Summary',component:Summary, canActivate: [adminGuard]}
        ]
    },
    {path:'admin',component:Admin, canActivate: [adminGuard]},
    {path:'login',component:Login}
];
