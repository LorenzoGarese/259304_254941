import { User } from "./user";
import { Product } from "./product";


export class Purchase {
  id: number;
  buyer: User;
  products: Product[];
  appliedPromotion: string;
  purchaseDate: Date;

  constructor(id: number, buyer: User, products: Product[], appliedPromotion: string, purchaseDate: Date){
    this.id = id;
    this.buyer = buyer;
    this.products = products;
    this.appliedPromotion = appliedPromotion;
    this.purchaseDate = purchaseDate;

  }
}