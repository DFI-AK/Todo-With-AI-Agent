import { Component, computed, effect, ElementRef, inject, signal, ViewChild } from '@angular/core';
import { Button } from 'primeng/button';
import { FloatLabel } from 'primeng/floatlabel';
import { AIResponse, Electron } from '../../services/electron';
import { FormControl, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ChatBubble } from '../chat-bubble/chat-bubble';
import { InputText } from 'primeng/inputtext';
import { InputGroup } from 'primeng/inputgroup';
import { InputGroupAddonModule } from 'primeng/inputgroupaddon';

@Component({
  selector: 'app-chatbot',
  imports: [
    Button,
    FloatLabel,
    ReactiveFormsModule,
    FormsModule,
    ChatBubble,
    InputText,
    InputGroup,
    InputGroupAddonModule,
  ],
  templateUrl: './chatbot.html',
  styleUrl: './chatbot.css',
})
export class Chatbot {
  private _electron = inject(Electron);

  public collapse = signal<boolean>(true);

  public toggleClass = computed(() => (this.collapse() ? 'translate-y-[440px]' : 'translate-y-0'));

  protected chats = signal<AIResponse[]>([]);
  protected userPrompt = new FormControl<string>('', [Validators.required]);
  protected chat = this._electron.chat;

  @ViewChild('chatMessages') chatMessages!: ElementRef<HTMLDivElement>;

  constructor() {
    this.initializeChatMessage();
    effect(() => {
      const chat = this.chat.value();
      if (chat) {
        this.chats.update((prev) => [...prev, chat]);
        queueMicrotask(() => {
          this.scrollToBottom();
        });
      }
    });
  }

  public ask() {
    const userPrompt = this.userPrompt.value ?? '';
    this.chats.update((prev) => [...prev, { sender: 'user', textResponse: userPrompt }]);
    this._electron.userPrompt.set(userPrompt);
    this.userPrompt.reset('');
  }

  private scrollToBottom() {
    const el = this.chatMessages.nativeElement;
    if (el) {
      el.scrollTo({
        top: el.scrollHeight,
        behavior: 'smooth',
      });
    }
  }

  private initializeChatMessage() {
    this.chats.set([
      {
        sender: 'assistant',
        textResponse:
          "Hi, I'm electron, Your TODO app AI Agent, My capabilities are to perform below tasks",
        todos: [
          { title: 'Create new Todo list', id: crypto.randomUUID() },
          { title: 'Read Todo list', id: crypto.randomUUID() },
          { title: 'Update Todo list', id: crypto.randomUUID() },
          { title: 'Delete Todo list', id: crypto.randomUUID() },
        ],
      },
    ]);
  }
}
