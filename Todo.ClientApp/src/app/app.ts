import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Toast } from 'primeng/toast';
import { Chatbot } from "./core/ui/chatbot/chatbot";

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
  imports: [RouterOutlet, Toast, Chatbot],
})
export class App {
  protected readonly title = signal('Todo.ClientApp');
}
