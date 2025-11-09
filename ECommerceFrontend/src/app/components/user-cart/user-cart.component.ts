import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CartService } from 'src/app/services/cart.service';
import { Product } from 'src/app/models/product';

@Component({
  selector: 'app-user-cart',
  templateUrl: './user-cart.component.html',
  styleUrls: ['./user-cart.component.css']
})
export class UserCartComponent {
  cartItems: Product[] = [];
  totalAmount: number = 0;

  constructor(private cartService: CartService, private _router: Router) {
    this.cartItems = this.cartService.getCart();
    this.totalAmount = this.cartService.getTotal();
  }

  public navigatePurchaseInterface(): void {
    this._router.navigate(['/purchase-interface']);
  }

  public emptyCart(): void {
    this.cartItems = []; 
    this.totalAmount = 0; 
  }
}
