import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { IUserInterface } from 'src/app/interfaces/user-interface';
import { UserService } from 'src/app/services/user-service';
import { ValidateString } from 'src/app/validators/string.validator';

@Component({
  selector: 'app-client-edit',
  templateUrl: './client-edit.component.html',
  styleUrls: ['./client-edit.component.css']
})
export class ClientEditComponent implements OnInit {
  userId!: number;
  token: string = '';
  role: string = '';
  user!: any;
  error: string = '';
  isOwnProfile: boolean = false;
  showEditPopup = false;
  isButtonDisabled = false;
  showConfirmation = false;
  public userToUpdate!: IUserInterface;


  constructor(
    private route: ActivatedRoute,
    private userService: UserService,
    private _router: Router
  ) { }

  public userForm = new FormGroup({
    email: new FormControl('', [Validators.required, ValidateString]),
    address: new FormControl('', [Validators.required, ValidateString]),
    role: new FormControl('', [Validators.required, ValidateString]),
  });
  

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      this.userId = +params['id'];
      this.token = sessionStorage.getItem('token') ?? '';
      this.role = sessionStorage.getItem('role') ?? '';
      if (this.userId) {
        this.getUserById(this.userId as number);
      } else if (this.token) {
        this.getUserByToken(this.token);
        this.isOwnProfile = true;
      }
    });
  }

  getUserById(userId: number): void {
    this.userService.getUserById(userId)
      .subscribe((user: any) => {
        this.user = user;
      });
  }

  getUserByToken(token: string): void {
    this.userService.getUserByToken(token)
      .subscribe((user: any) => {
        this.user = user;
      });
    this.isOwnProfile = true;
  }

  updateUser(): void {
    if (this.userToUpdate.id) {
      if (!this.userToUpdate.email || !this.userToUpdate.address) {
        this.error = 'Please, complete all the fields.';
        return;
      }else if(this.userToUpdate.role != "Administrator" && this.userToUpdate.role != "Client" && this.userToUpdate.role != "Both"){
        this.error = 'Please, select a valid Role.';
        return;
      }
      this.userService.updateUser(this.userToUpdate.id, this.userToUpdate).subscribe(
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

  cancelEdit() {
    this.error = '';
    this.showEditPopup = false;
    this.enableButtons();
  }


  navigateToLogin(): void {
    this._router.navigateByUrl(`/login`);
  };


  showEditForm(user: IUserInterface) {
    this.userToUpdate =
    {
      id: user.id,
      email: user.email,
      address: user.address,
      role: user.role,
    };
    this.showEditPopup = true;
    this.disableButtons();
  }

  confirmDelete(userId: number): void {
    this.userId = userId;
    this.showConfirmation = true;
    this.disableButtons();
  }

  cancelDelete(): void {
    this.showConfirmation = false;
    this.enableButtons();
  }

  disableButtons() {
    this.isButtonDisabled = true;
  }

  public enableButtons() {
    this.isButtonDisabled = false;
  }

  goBack(): void {
    window.history.back();
  }
}
