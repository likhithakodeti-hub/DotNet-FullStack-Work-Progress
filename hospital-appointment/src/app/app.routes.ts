
import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { Appointments } from './pages/appointments/appointments';

export const routes: Routes = [

  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },

  {
    path: 'home',
    component: Home
  },

  {
    path: 'appointments',
    component: Appointments
  },

  {
    path: '**',
    redirectTo: 'home'
  }

];
