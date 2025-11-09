import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Product } from '../models/product';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { IProductResponse } from '../interfaces/product-response';
import { ICreateProduct } from '../interfaces/create-product';
import { IProductFilterDTO } from '../interfaces/product-filter-dto';
import { catchError } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private productsBehaviorSubject$: BehaviorSubject<Product[] | undefined>;
  private headers = new HttpHeaders({
    Authorization: sessionStorage.getItem('token') || '',
  });

  constructor(
    private httpClient: HttpClient,
  ) {
    this.productsBehaviorSubject$ = new BehaviorSubject<Product[] | undefined>(undefined);
  }

  public get products$(): Observable<Product[] | undefined> {
    return this.productsBehaviorSubject$.asObservable();
  }

  public getProducts(): Observable<Product[]> {
    const headers = this.getHeadersWithToken();
    return this.httpClient.get<Product[]>(`${environment.API_HOST_URL}Product`, {headers}).pipe(
      tap((products: Product[]) => this.productsBehaviorSubject$.next(products)),
      catchError(error => {
        console.error('Error fetching products:', error);
        return [];
      })
    );
  }
  
  public getProductById(productId: number): Observable<IProductResponse> {
    const headers = this.getHeadersWithToken();
    return this.httpClient.get<IProductResponse>(`${environment.API_HOST_URL}Product/${productId}`, {headers});
  }
  public insertProduct(productToAdd: ICreateProduct): Observable<Product> {
    const headers = this.getHeadersWithToken();
    return this.httpClient.post<Product>(`${environment.API_HOST_URL}Product`, productToAdd, {headers});
  }

  public getProductsFilteredByText(productFilter : IProductFilterDTO): Observable<Product[]> {
    const headers = this.getHeadersWithToken();
    let text = productFilter.text;

    return this.httpClient.get<Product[]>(`${environment.API_HOST_URL}Product/filtered`, {headers});
  }

  private getHeadersWithToken(): HttpHeaders {
    const token = sessionStorage.getItem('token') ?? ''; 
    const headers = new HttpHeaders({
      'token': token
    });
    return headers;
  }

}