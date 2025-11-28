import { Routes } from '@angular/router';

export const routes: Routes = [
  {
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
];
