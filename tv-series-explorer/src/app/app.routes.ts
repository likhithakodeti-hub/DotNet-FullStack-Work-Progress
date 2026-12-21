
import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { Shows } from './pages/shows/shows';
import { ShowDetails } from './pages/show-details/show-details';
import { Episodes } from './pages/episodes/episodes';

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
    path: 'shows',
    component: Shows
  },

  {
    path: 'shows/:id',
    component: ShowDetails
  },

  {
    path: 'shows/:id/episodes',
    component: Episodes
  },

  {
    path: '**',
    redirectTo: 'home'
  }

];