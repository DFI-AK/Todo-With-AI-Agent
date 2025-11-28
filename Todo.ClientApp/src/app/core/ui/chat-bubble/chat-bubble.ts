import { Component, computed, input } from '@angular/core';
import { AIResponse as AiResponse } from '../../services/electron';

@Component({
  selector: 'app-chat-bubble',
  imports: [],
  templateUrl: './chat-bubble.html',
  styleUrl: './chat-bubble.css',
})
export class ChatBubble {
  bubble = input<AiResponse>();

  bubbleClass = computed(() =>
    this.bubble()?.sender === 'user'
      ? 'ml-auto bg-slate-200 text-slate-800'
      : 'mr-auto bg-primary text-white'
  );
}
