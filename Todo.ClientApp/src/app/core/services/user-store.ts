import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { catchError, finalize, tap } from 'rxjs';
import { ErrorStore } from './error-store';

export type AccessTokenResponse = {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
};

export type TokenWithIsExpired = Omit<AccessTokenResponse, 'expiresIn'> & {
  isTokenExpired: boolean;
};

export type UserDto = {
  email: string;
  displayName: string;
  phoneNumber: string;
  photoProfile: string;
};

export type CreateAccountCommand = UserDto & { password: string };
export type LoginRequest = { email: string; password: string };

interface IResult {
  succeeded: boolean;
  errors: string[];
}

export class Result implements IResult {
  succeeded: boolean = false;
  errors: string[] = [];
}

@Injectable({
  providedIn: 'root',
})
export class UserStore {
  private _http = inject(HttpClient);
  private _router = inject(Router);
  private _activatedRoute = inject(ActivatedRoute);
  private _errorStore = inject(ErrorStore);

  private _loader = signal(false);
  public loader = this._loader.asReadonly();

  public login(request: LoginRequest) {
    this._loader.set(true);

    return this._http.post<AccessTokenResponse>('/auth/User/signin', request).pipe(
      tap(({ accessToken, expiresIn, refreshToken }) => {
        const tokens: AccessTokenResponse = {
          accessToken,
          refreshToken,
          expiresIn: Date.now() + expiresIn * 1000,
        };

        localStorage.setItem('auth_token', JSON.stringify(tokens));
        const { ReturnUrl } = this._activatedRoute.snapshot.queryParams;
        this._router.navigate([ReturnUrl]);
      }),
      finalize(() => this._loader.set(false)),
      catchError((e) => this._errorStore.httpErrorHandler(e))
    );
  }

  public createAccount(command: CreateAccountCommand) {
    this._loader.set(true);
    return this._http.post<IResult>('/auth/User/signup', command).pipe(
      tap((result) => {
        if (result.succeeded) {
          this._router.navigate(['/identity', 'login']);
        }
      }),
      finalize(() => this._loader.set(false)),
      catchError((e) => this._errorStore.httpErrorHandler(e))
    );
  }

  public logout = () => {
    localStorage.removeItem('auth_token');
    this._router.navigate(['/identity', 'login']);
  };

  public getTokens(): TokenWithIsExpired | null {
    const storedToken = localStorage.getItem('auth_token');
    if (!storedToken) return null;
    const { accessToken, expiresIn, refreshToken }: AccessTokenResponse = JSON.parse(storedToken);
    return {
      accessToken,
      refreshToken,
      isTokenExpired: Date.now() > expiresIn,
    };
  }
}
