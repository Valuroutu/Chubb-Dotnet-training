import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Policies } from './policies/policies';
import { PoliciesDetails } from './policies-details/policies-details';
import { About } from './about/about';
import { NotFound } from './not-found/not-found';

export const routes: Routes = [
    {path:'home',component:Home},
    {path:'policies',component:Policies},
    {path:'policies-details/:policyId',component:PoliciesDetails},
    {path:'about',component:About},
    {path:'',redirectTo:'home',pathMatch:'full'},
    {path:'**',component:NotFound}
];
