import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () =>
      import('./auth/login.component').then((m) => m.LoginComponent),
  },
  {
    path: 'candidates',
    canActivate: [authGuard],
    children: [
      {
        path: 'live-data',
        loadComponent: () =>
          import('./candidates/live-data.component').then(
            (m) => m.LiveDataComponent
          ),
      },
    ],
  },
  { path: '**', redirectTo: '/login' },
];
