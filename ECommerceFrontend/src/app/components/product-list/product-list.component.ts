import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, of, take } from 'rxjs';
import { IProductFilterDTO } from 'src/app/interfaces/product-filter-dto';
import { Product } from 'src/app/models/product';
import { AuthenticationService } from 'src/app/services/authentication-service';
import { ProductService } from 'src/app/services/product-service';
import { UserService } from 'src/app/services/user-service';
import { ADD_PRODUCT_URL, getProductFormUrl } from 'src/app/utils/routes';


@Component({
  selector: 'app-product-list',
  templateUrl: './product-list.component.html',
  styleUrls: ['./product-list.component.css']
})
export class ProductListComponent {

  public filterValue: string = '';
  public products: Product[] = [];
  public isClient = false;
  public isAdmin = false;
  public userRole: string = '';
  public searchTimeout: any;
  public userCart: Product[] = [];
  isButtonDisabled = false;

  constructor(
    private _productService: ProductService,
    private _userService: UserService,
    public _authService: AuthenticationService,
    private _router: Router,
  ) { }

  public ngOnInit(): void {
    this.userRole = sessionStorage.getItem('role') ?? '';
      if(this.userRole == "2" || this.userRole == "0"){
        this.isAdmin = true;
        this.enableButtons();
    }
    this._productService.getProducts().pipe(
      take(1),
      catchError((err) => {
        console.log({err});
        return of(err);
      }),
    )
    .subscribe((products: Product[]) => {
      this.setProducts(products);
    });
  }


  public navigateToAddUsers() {
    this._router.navigateByUrl(`/addUser`)
  }

  public navigateToUsers() {
    this._router.navigateByUrl(`/users`)
  }

  public navigateToPromotionList(){
    this._router.navigateByUrl('/promotion-list')
  }

  private setProducts = (products: Product[] | undefined) => {
    if (!products) {
      this.products = [];
    } else {
      this.products = products;
    }
  };

  public navigateToUserProfile(): void {
    this._router.navigate(['/user']);
  }

  public navigateToUserLogin(): void {
    this._router.navigate(['/login']);
  }

  public logout(): void {
    this._userService.logout().subscribe(() => {
      this._authService.removeToken();
      this._router.navigateByUrl(`/login`);
    });
  }

  public navigateUserCart(): void {
    this._router.navigate(['/user-cart']);
  }

  public onSearchChange(query: string): void {
      clearTimeout(this.searchTimeout);
  
    this.searchTimeout = setTimeout(() => {
      const productFilter: IProductFilterDTO = { text: query, userId: 1 };
      console.log(query);
      this._productService.getProductsFilteredByText(productFilter)
        .subscribe({
          next: (products: Product[]) => {
            this.setProducts(products);
          },
          error: (error) => {
            this.setProducts([]);
          }
        });
    }, 50);
  }

  public addToProductCart(product: Product): void {
    this.userCart.push(product);
  }
  
  public disableButtons() {
    this.isButtonDisabled = true;
  }

  public enableButtons() {
    this.isButtonDisabled = false;
  }

  
}
