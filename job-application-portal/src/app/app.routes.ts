import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { JobApplication } from './pages/job-application/job-application';
import { Applications } from './pages/applications/applications';
import { ApplicationDetails } from './pages/application-details/application-details';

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
    path: 'apply',
    component: JobApplication
  },

  {
    path: 'applications',
    component: Applications
  },

  {
    path: 'applications/:id',
    component: ApplicationDetails
  },

  {
    path: '**',
    redirectTo: 'home'
  }

];