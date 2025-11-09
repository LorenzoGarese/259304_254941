import { User } from "../models/user";
import { Product } from "../models/product";

export class IPurchase {
  buyer: User;
  products: Product[];
  appliedPromotion: string;
  purchaseDate: Date;

  constructor(buyer: User, products: Product[], appliedPromotion: string, purchaseDate: Date){
    this.buyer = buyer;
    this.products = products;
    this.appliedPromotion = appliedPromotion;
    this.purchaseDate = purchaseDate;

  }
}