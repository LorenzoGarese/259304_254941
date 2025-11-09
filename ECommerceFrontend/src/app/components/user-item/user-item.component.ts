import { Component, EventEmitter, Input, Output } from '@angular/core';
import { User } from 'src/app/models/user';

@Component({
  selector: 'app-user-item',
  templateUrl: './user-item.component.html',
  styleUrls: ['./user-item.component.css']
})
export class UserItemComponent {
  @Input() public user: User | undefined;
  @Output() public userClicked: EventEmitter<User> = new EventEmitter<User>();

  constructor() { }
  
  ngOnInit(): void {
  }

  public onUserClicked(): void {
    this.userClicked.emit(this.user);
  }
}
