import { Component, inject } from '@angular/core';
import { UserStore } from '../../../core/services/user-store';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { FloatLabel } from 'primeng/floatlabel';
import { ButtonDirective } from 'primeng/button';
import { InputText } from 'primeng/inputtext';

@Component({
  selector: 'app-login',
  imports: [FormsModule, ReactiveFormsModule, FloatLabel, ButtonDirective, InputText],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private _userStore = inject(UserStore);
  private _fb = inject(FormBuilder);

  protected loginForm = this._fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  protected loader = this._userStore.loader;

  get email() {
    return this.loginForm.get('email');
  }

  get password() {
    return this.loginForm.get('password');
  }

  public login() {
    const email = this.email?.value;
    const password = this.password?.value;
    if (email && password) {
      this._userStore.login({ email, password }).subscribe();
    }
  }
}
