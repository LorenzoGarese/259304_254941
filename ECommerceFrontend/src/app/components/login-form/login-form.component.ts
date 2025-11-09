import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ILoginUserInterface } from '../../interfaces/login-user.interface';
import { UserService } from 'src/app/services/user-service';
import { AuthenticationService } from 'src/app/services/authentication-service';


@Component({
  selector: 'app-login-form',
  templateUrl: './login-form.component.html',
  styleUrls: ['./login-form.component.scss']
})
export class LoginFormComponent implements OnInit {
  email: string = "";
  error: string = "";
  role: string = "";
  token: string = "";

  constructor(
    private _router: Router,
    private _userService: UserService,
    private _authService: AuthenticationService
  ) { }

  ngOnInit(): void {
  }

  public login() {
    if (!this.email) {
      this.error = 'Please enter an email';
      return;
    }
    const login: ILoginUserInterface = {
      Email: this.email,
    };
    this._userService.login(login).subscribe(
      token => {
        if (token) {
          this._authService.setToken(token);
          this._userService.getUserByToken(token).subscribe((user: any) => {
          this._authService.setUserRole(user.role)
          });
          this._router.navigate(['/menu']);
        }
      },
      error => {
        if (error.error) {
          const errorObj = JSON.parse(error.error);
          if (errorObj && errorObj.message) {
            this.error = errorObj.message;
          }
        } else {
          this.error = `Error: ${error.status} - ${error.message}`;
        }
      }
    );
  }
}
