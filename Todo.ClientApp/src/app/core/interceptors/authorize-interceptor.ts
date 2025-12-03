import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { UserStore } from '../services/user-store';
import { ErrorStore } from '../services/error-store';
import { catchError } from 'rxjs';

export const authorizeInterceptor: HttpInterceptorFn = (req, next) => {
  const userStore = inject(UserStore);
  const errorStore = inject(ErrorStore);

  const authorizedAPI = [
    '/auth/User/me',
    '/todo/TodoItems/CreateTodoItem',
    '/todo/TodoList/DeleteTodoList/',
    '/todo/TodoList/CreateTodoList',
    '/todo/TodoList/GetTodos',
    '/todo/TodoItems/GetTodoItems',
    '/todo/Electron/ask',
  ];
  const tokens = userStore.getTokens();

  if (!tokens?.accessToken || tokens.isTokenExpired) {
    return next(req).pipe(catchError((e) => errorStore.httpErrorHandler(e)));
  }

  const cloneReq = req.clone({
    setHeaders: {
      Authorization: `Bearer ${tokens.accessToken}`,
    },
  });

  if (authorizedAPI.some((api) => req.url.includes(api))) {
    return next(cloneReq).pipe(catchError((e) => errorStore.httpErrorHandler(e)));
  }

  return next(req);
};
