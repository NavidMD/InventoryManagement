import { Routes } from '@angular/router';
import { SigninPageComponent } from './features/auth/components/signin-page/signin-page.component';
import { HomeComponent } from './core/layout/home/home.component';

export const routes: Routes = [
  {path: 'home', component: HomeComponent},
  {path: 'signin', component: SigninPageComponent},
  {path: '', component: HomeComponent }
];
