import { Router } from '@angular/router';
import { Component } from '@angular/core';
import { UserService } from 'src/app/services/user-service';
import { IRegisterUserInterface } from 'src/app/interfaces/register-user';

@Component({
  selector: 'app-register-user',
  templateUrl: './register-user.component.html',
  styleUrls: ['./register-user.component.css']
})
export class RegisterUserComponent {
  selectedRole: string = '';
  email: string = '';
  address: string = '';
  error: string = '';

  roles: string[] = ["Administrator", "Client", "Both"];

  constructor(
    private _userService: UserService,
    private _router: Router,
  ) {}

  onSubmit() {
    if (!this.isFormValid() || !this.selectedRole) {
      this.error = 'Please, complete all the fields.';
      return;
    }

    const user: IRegisterUserInterface = {
      email: this.email,
      address: this.address,
      role: this.selectedRole,
    };
    this._userService.register(user).subscribe(
      response => {
        this._router.navigate(['/login']);
      },
      error => {
        this.error = error;
      }
    );
  }

  private isFormValid(): boolean {
    return this.email.trim() !== '' && this.address.trim() !== '';
  }
}