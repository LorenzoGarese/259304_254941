import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Product } from 'src/app/models/product';
import { ProductService } from 'src/app/services/product-service';
import { CartService } from 'src/app/services/cart.service'; 
import { getProductFormUrl } from 'src/app/utils/routes';

@Component({
  selector: 'app-item-product',
  templateUrl: './item-product.component.html',
  styleUrls: ['./item-product.component.css']
})
export class ItemProductComponent {

  productId: number = 0; 
  @Input() public product: Product | undefined;
  @Output() public delete: EventEmitter<Product> = new EventEmitter<Product>();
  @Output() public productClicked: EventEmitter<Product> = new EventEmitter<Product>();

  constructor(
    private _router: Router,
    private route: ActivatedRoute,
    private productService: ProductService,
    private cartService: CartService 
  ) {}

  public addProductToCart(product: Product): void {
    this.cartService.addProductToCart(product); 
    console.log(this.cartService.getCart().length); 
  }

  public navigateToProductDetails(product: Product): void {  
    const productId = product.id;  
    this._router.navigate(['/product', productId]);
  }
}

