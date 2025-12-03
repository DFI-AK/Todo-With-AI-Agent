import { Routes } from '@angular/router';
import { appGuard } from './core/guards/app-guard';
import { identityGuard } from './core/guards/identity-guard';

export const routes: Routes = [
  {
    canActivate: [appGuard],
    path: '',
    loadComponent: () => import('./pages/home/home').then((c) => c.Home),
    title: 'Todo',
    children: [
      {
        path: ':listId',
        loadComponent: () => import('./core/ui/todo-item/todo-item').then((c) => c.TodoItem),
      },
    ],
  },
  {
    canActivate: [identityGuard],
    path: 'identity',
    children: [
      {
        path: 'login',
        loadComponent: () => import('./pages/identity/login/login').then((c) => c.Login),
        title: 'Login',
      },
      {
        path: 'signup',
        loadComponent: () => import('./pages/identity/signup/signup').then((c) => c.Signup),
        title: 'Create free account',
      },
    ],
  },
  {
    path: '**',
    loadComponent: () => import('./pages/not-found/not-found').then((c) => c.NotFound),
    title: 'Page not found',
  },
];
