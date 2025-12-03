import { Injectable, signal } from '@angular/core';
import { TodoListDto } from './todo-store';
import { httpResource } from '@angular/common/http';

export type AIResponse = Partial<{
  id: string;
  sender: 'assistant' | 'user';
  textResponse: string;
  todos: TodoListDto[];
  suggestedOperations: string[];
}>;

@Injectable({
  providedIn: 'root',
})
export class Electron {
  public userPrompt = signal<string>('');

  public chat = httpResource<AIResponse | null>(
    () => (this.userPrompt() ? `/todo/Electron/ask?userPrompt=${this.userPrompt()}` : undefined),
    { defaultValue: null }
  );
}
