import { Component, effect, inject, model } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { Listbox } from 'primeng/listbox';
import { ProgressSpinner } from 'primeng/progressspinner';
import { TodoStore } from '../../services/todo-store';
import { Button } from 'primeng/button';
import { Dialog } from 'primeng/dialog';
import { FloatLabel } from 'primeng/floatlabel';
import { InputText } from 'primeng/inputtext';
import { Textarea } from 'primeng/textarea';
import { Select } from 'primeng/select';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

const priorities = ['Low', 'Medium', 'High'] as const;

type Priority = (typeof priorities)[number];

@Component({
  selector: 'app-todo-item',
  imports: [
    Listbox,
    ProgressSpinner,
    Button,
    Dialog,
    FloatLabel,
    InputText,
    Textarea,
    Select,
    FormsModule,
    ReactiveFormsModule,
  ],
  templateUrl: './todo-item.html',
  styleUrl: './todo-item.css',
})
export class TodoItem {
  private _activatedRoute = inject(ActivatedRoute);
  private _todoStore = inject(TodoStore);

  protected todoItems = this._todoStore.todoItems;
  protected createLoader = this._todoStore.itemLoader;

  protected createModal = model<boolean>(false);

  private _activatedRouteParamSignal = toSignal(this._activatedRoute.params);

  protected priorities = [...priorities];
  protected todoListId = this._todoStore.todoListId;
  protected selectedPriority = model<Priority>('Low');
  protected title = model<string>('');
  protected content = model<string>('');

  constructor() {
    effect(() => {
      const params = this._activatedRouteParamSignal();
      if (params) this.todoListId.set(params['listId']);
    });
  }

  protected createItem() {
    this._todoStore
      .createTodoItems({
        content: this.content(),
        listId: this.todoListId(),
        priority: this.selectedPriority(),
        title: this.title(),
      })
      .subscribe({
        complete: () => {
          this.todoItems.reload();
          this.createModal.set(false);
          this.title.set('');
          this.content.set('');
          this.selectedPriority.set('Low');
        },
        error: (e) => console.log(e),
      });
  }
}
