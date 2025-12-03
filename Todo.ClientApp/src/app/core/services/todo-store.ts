import { HttpClient, httpResource } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { catchError, finalize, tap } from 'rxjs';
import { ErrorStore } from './error-store';

export type TodoListDto = {
  id: string;
  title: string;
};

export type TodoItemDto = TodoListDto & {
  listId: string;
  content: string;
  done: boolean;
  created: Date;
};

@Injectable({
  providedIn: 'root',
})
export class TodoStore {
  private _http = inject(HttpClient);
  private _errorStore = inject(ErrorStore);

  private _listLoader = signal(false);
  public listLoader = this._listLoader.asReadonly();
  private _itemLoader = signal(false);
  public itemLoader = this._itemLoader.asReadonly();

  public todoListId = signal<string>('');
  public todoItems = httpResource<TodoItemDto[]>(
    () =>
      this.todoListId() ? `/todo/TodoItems/GetTodoItems?listId=${this.todoListId()}` : undefined,
    {
      defaultValue: [],
    }
  );

  public todoList = httpResource<TodoListDto[]>(() => `/todo/TodoList/GetTodos`, {
    defaultValue: [],
  });

  public createTodoList = (title: string) => {
    this._listLoader.set(true);

    return this._http.post<TodoListDto>('/todo/TodoList/CreateTodoList', { title }).pipe(
      tap((list) => this.todoList.update((prev) => [list, ...prev])),
      finalize(() => this._listLoader.set(false)),
      catchError((e) => this._errorStore.httpErrorHandler(e))
    );
  };

  public deleteTodoList = (listId: string) => {
    this._listLoader.set(true);
    return this._http.delete('/todo/TodoList/DeleteTodoList/' + listId).pipe(
      tap((_) => {
        this.todoList.update((prev) => prev.filter((x) => x.id != listId));
      }),
      finalize(() => this._listLoader.set(false)),
      catchError((e) => this._errorStore.httpErrorHandler(e))
    );
  };

  public createTodoItems = (request: {
    listId: string;
    title: string;
    content: string;
    priority: string;
  }) => {
    this._itemLoader.set(true);

    return this._http.post<void>('/todo/TodoItems/CreateTodoItem', { ...request }).pipe(
      finalize(() => this._itemLoader.set(false)),
      catchError((e) => this._errorStore.httpErrorHandler(e))
    );
  };
}
