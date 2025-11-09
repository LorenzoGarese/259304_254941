import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Product } from 'src/app/models/product';
import { CartService } from 'src/app/services/cart.service';
import { PurchaseService } from 'src/app/services/purchase.service';
import { UserService } from 'src/app/services/user-service';
import { User } from 'src/app/models/user';
import { IPurchase } from 'src/app/interfaces/purchase-interface';

@Component({
  selector: 'app-purchase-interface',
  templateUrl: './purchase-interface.component.html',
  styleUrls: ['./purchase-interface.component.css']
})
export class PurchaseInterfaceComponent implements OnInit {
  cartItems: Product[] = [];
  totalAmount: number = 0;
  selectedPaymentMethod: string = '';
  user: User | null = null;
  error: string = '';

  constructor(
    private cartService: CartService,
    private purchaseService: PurchaseService,
    private userService: UserService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.cartItems = this.cartService.getCart();
    this.totalAmount = this.cartService.getTotal();

    const userToken = sessionStorage.getItem('token');
    if (userToken) {
      this.userService.getUserByToken(userToken).subscribe(
        (user) => {
          this.user = user;
        },
        (error) => {
          this.error = 'Error fetching user by token', error;
        }
      );
    }
  }

  public completePurchase(): void {
    if (this.selectedPaymentMethod && this.user) {
      const purchaseData: IPurchase = {
        buyer: this.user,
        products: this.cartItems,
        appliedPromotion: 'Promotion',
        purchaseDate: new Date(),
      };

      this.purchaseService.createPurchase(purchaseData).subscribe(
        (purchase) => {
          console.log('Purchase successful:', purchase);
          this.router.navigate(['/']);
        },
        (error) => {
          this.error = 'Error creating purchase:', error;
        }
      );
    } else {
      this.error = 'Error creating purchase.';
    }
  }
}

