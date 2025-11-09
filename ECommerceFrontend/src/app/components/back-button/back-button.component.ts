import { Location } from '@angular/common';
import { Component, Input, OnInit } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-back-button',
  templateUrl: './back-button.component.html',
  styleUrls: ['./back-button.component.css']
})
export class BackButtonComponent {

  @Input() useMenuRedirect: boolean = false;
  @Input() customRoute: string | null = null;

  constructor(private location: Location, private router: Router) {}

  public goBack(): void {
    if (this.customRoute) {
      this.router.navigateByUrl(this.customRoute);
    } else if (this.useMenuRedirect) {
      this.router.navigateByUrl('/menu'); 
    } else {
      this.location.back(); 
    }
  }
}
