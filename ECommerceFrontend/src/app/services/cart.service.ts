import { Injectable } from '@angular/core';
import { Product } from '../models/product';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private cart: Product[] = [];

  public addProductToCart(product: Product): void {
    this.cart.push(product);
  }

  public removeProductFromCart(product: Product): void {
    const index = this.cart.indexOf(product);
    if (index !== -1) {
      this.cart.splice(index, 1);
    }
  }

  public getCart(): Product[] {
    return this.cart;
  }

  public getTotal(): number {
    return this.cart.reduce((total, product) => total + product.price, 0);
  }
}

