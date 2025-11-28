import { HttpErrorResponse } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { MessageService } from 'primeng/api';
import { throwError } from 'rxjs';

interface IProblemDetails {
  type: string;
  title: string;
  detail: string;
  status: number;
  [key: string]: any;
}

export class ProblemDetails implements IProblemDetails {
  [key: string]: any;
  type: string = '';
  title: string = '';
  detail: string = '';
  status: number = 0;
}

@Injectable({
  providedIn: 'root',
})
export class ErrorStore {
  private _messageService = inject(MessageService);

  public httpErrorHandler = (error: HttpErrorResponse) => {
    const severity = error.status === 400 || error.status === 404 ? 'warn' : 'error';

    const errorObj: IProblemDetails = error.error;

    this._messageService.add({
      severity,
      detail: errorObj.detail,
      summary: errorObj.title ?? 'Internal server error',
      life: 4200,
      closable: false,
    });

    return throwError(() => errorObj);
  };
}
