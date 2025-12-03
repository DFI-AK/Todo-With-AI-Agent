import { Component, effect, inject, model } from '@angular/core';
import { FloatLabel } from 'primeng/floatlabel';
import { InputText } from 'primeng/inputtext';
import { Button } from 'primeng/button';
import { Dialog } from 'primeng/dialog';
import { FormControl, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { TodoListDto, TodoStore } from '../../core/services/todo-store';
import { ListboxChangeEvent, ListboxModule } from 'primeng/listbox';
import { ProgressSpinner } from 'primeng/progressspinner';
import { Router, RouterOutlet } from '@angular/router';
import { Electron } from '../../core/services/electron';
import { Chatbot } from '../../core/ui/chatbot/chatbot';
import { UserStore } from '../../core/services/user-store';

@Component({
  selector: 'app-home',
  imports: [
    FloatLabel,
    InputText,
    Button,
    Dialog,
    ReactiveFormsModule,
    FormsModule,
    ListboxModule,
    ProgressSpinner,
    RouterOutlet,
    Chatbot,
  ],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  private _todoStore = inject(TodoStore);
  private _userStore = inject(UserStore);
  private _router = inject(Router);
  private _electron = inject(Electron);

  protected addDialogToggler = model(false);

  protected selectedTaskList = model<Partial<TodoListDto>>({});

  protected todoTitle = new FormControl('', [Validators.required]);

  protected todoList = this._todoStore.todoList;

  protected createLoder = this._todoStore.listLoader;

  constructor() {
    effect(() => {
      const chat = this._electron.chat.value();
      if (chat) {
        this.todoList.reload();
      }
    });
  }

  protected createTodoList() {
    if (this.todoTitle.value)
      this._todoStore.createTodoList(this.todoTitle.value).subscribe({
        complete: () => {
          this.addDialogToggler.set(false);
          this.todoTitle.reset('');
        },
        error: (e) => {
          console.log(e);
        },
      });
  }

  protected deleteTodoList() {
    const id = this.selectedTaskList()?.id;
    if (id) {
      this._todoStore.deleteTodoList(id).subscribe({
        complete: () => {
          this.selectedTaskList.set({});
        },
        error: (e) => {
          console.log(e);
        },
      });
    }
  }

  protected onChange(event: ListboxChangeEvent) {
    const { value } = event;
    const list: TodoListDto = value;
    this._router.navigateByUrl('/' + list.id);
  }

  logout() {
    this._userStore.logout();
  }
}
