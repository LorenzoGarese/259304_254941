import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { catchError, of, take } from 'rxjs';
import { IUserInterface } from 'src/app/interfaces/user-interface';
import { User } from 'src/app/models/user';
import { UserService } from 'src/app/services/user-service';
import { ValidateString } from 'src/app/validators/string.validator';

@Component({
  selector: 'app-administration-module',
  templateUrl: './administration-module.component.html',
  styleUrls: ['./administration-module.component.css']
})
export class AdministrationModule {
  userId!: number;
  token: string = '';
  role: string = '';
  user!: any;
  error: string = '';
  isOwnProfile: boolean = false;
  showEditPopup = false;
  isButtonDisabled = false;
  showConfirmation = false;
  showPasswordPopup = false;
  userToUpdate!: IUserInterface;
  isAdmin: boolean = false;
  users: User[] = [];

  public userForm = new FormGroup({
    email: new FormControl('', [Validators.required, ValidateString])!,
    address: new FormControl('', [Validators.required, ValidateString]),
  });

  constructor(
    private _route: ActivatedRoute,
    private _userService: UserService,
    private _router: Router
  ) { }

  ngOnInit(): void {
      this._userService.getUsers().pipe(
        take(1),
        catchError((err) => {
          console.log({err});
          return of(err);
        }),
      )
      .subscribe((users: User[]) => {
        this.setUsers(users);
      });
      
    this._route.params.subscribe(params => {
      this.userId = +params['id'];
      this.token = sessionStorage.getItem('token') ?? '';
      this.role = sessionStorage.getItem('role') ?? '';
      if(this.role == "0" || this.role == "2"){
        this.isAdmin = true;
      }else{
        this.disableButtons();
      }
      if (this.userId) {
        this.getUserById(this.userId as number);
      } else if (this.token) {
        this.getUserByToken(this.token);
        this.isOwnProfile = true;
      }
    });
  }
  

  private setUsers = (users: User[] | undefined) => {
    if (!users) {
      this.users = [];
    } else {
      this.users = users;
    }
  };

  public getUserById(userId: number): void {
    this._userService.getUserById(userId)
      .subscribe((user: any) => {
        this.user = user;
      });
  }

  public getUserByToken(token: string): void {
    this._userService.getUserByToken(token)
      .subscribe((user: any) => {
        this.user = user;
      });
    this.isOwnProfile = true;
  }

  public updateUser(): void {
    if (this.userToUpdate.id) {
      if (!this.userToUpdate.email || !this.userToUpdate.address) {
        this.error = 'Please, complete all the fields.';
        return;
      }else if(this.userToUpdate.role != "Administrator" && this.userToUpdate.role != "Client" && this.userToUpdate.role != "Both"){
        this.error = 'Please, select a valid Role.';
        return;
      }
      this._userService.updateUser(this.userToUpdate.id, this.userToUpdate).subscribe(
        () => {
          this.cancelEdit();
          this.ngOnInit();
        },
        error => {
          if (error.error && error.message) {
            this.error = error.error.message;
          } else {
            this.error = `Error: ${error.status} - ${error.message}`;
          }
        }
      );
    }
    this.enableButtons();
  }
  

  public cancelEdit() {
    this.error = '';
    this.showEditPopup = false;
    this.enableButtons();
  }

  public deleteUser(): void {
    if (this.userId) {
      this._userService.deleteUser(this.userId).subscribe(
        () => {
          this.cancelDelete();
        },
        (error: any) => {
          this.cancelDelete();
        }
      );
    }
    this.enableButtons();
  }

  public navigateToLogin(): void {
    this._router.navigateByUrl(`/login`);
  };

  public showEditForm(user: User) {
    this.userToUpdate = {
      id: user.id,
      email: user.email,
      address: user.address,
      role: user.role.toString(),  
    };
    this.showEditPopup = true;
    this.disableButtons();
  }

  public confirmDelete(userId: number): void {
    this.userId = userId;
    this.showConfirmation = true;
    this.disableButtons();
  }

  public cancelDelete(): void {
    this.showConfirmation = false;
    this.enableButtons();
  }

  public disableButtons() {
    this.isButtonDisabled = true;
  }

  public enableButtons() {
    this.isButtonDisabled = false;
  }


}
