import { Routes } from '@angular/router';
import { Products } from './products/products';
import { Home } from './home/home';
import { ContactUs } from './contact-us/contact-us';
import { AboutUs } from './about-us/about-us';
import { Nonfound } from './nonfound/nonfound';
import { ProductDetails } from './product-details/product-details';
import { SearchProducts } from './search-products/search-products';


export const routes: Routes = [
    {path:'',redirectTo:'home',pathMatch:'full'},
    {path:'products',component:Products},
    {path:'products/:name',component:ProductDetails},
    {path:'search-products',component:SearchProducts},
    {path:'home',component:Home},
    {path:'contact-us',component:ContactUs},
    {path:'about-us',component:AboutUs},
    {path:'**',component:Nonfound}
];
