import { BrowserModule, bootstrapApplication } from '@angular/platform-browser';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { providePrimeNG } from 'primeng/config';

import { importProvidersFrom, provideZonelessChangeDetection } from '@angular/core';
import { App } from './app/app';
import { provideRouter } from '@angular/router';
import { routes } from './app/app.routing';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { MessageService } from 'primeng/api';
import { authorizeInterceptor } from './app/core/interceptors/authorize-interceptor';
import { themePreset } from './app/core/utils/themePreset';

bootstrapApplication(App, {
  providers: [
    importProvidersFrom(BrowserModule),
    provideRouter(routes),
    provideZonelessChangeDetection(),
    provideHttpClient(withInterceptors([authorizeInterceptor])),
    provideAnimationsAsync(),
    providePrimeNG({
      theme: {
        preset: themePreset,
      },
      ripple: true,
      inputVariant: 'filled',
    }),
    MessageService,
  ],
}).catch((err) => console.error(err));
