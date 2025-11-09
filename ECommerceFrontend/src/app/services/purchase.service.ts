import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, catchError, tap } from 'rxjs';
import { environment } from 'src/environments/environment';
import { Purchase } from '../models/purchase';
import { IPurchase } from '../interfaces/purchase-interface';

@Injectable({
  providedIn: 'root'
})
export class PurchaseService {

  private purchasesBehaviorSubject$: BehaviorSubject<Purchase[] | undefined>;
  private headers = new HttpHeaders({
    Authorization: sessionStorage.getItem('token') || '',
  });

  constructor(
    private httpClient: HttpClient,
  ) {
    this.purchasesBehaviorSubject$ = new BehaviorSubject<Purchase[] | undefined>(undefined);
  }

  public get products$(): Observable<Purchase[] | undefined> {
    return this.purchasesBehaviorSubject$.asObservable();
  }

  public getPurchases(): Observable<Purchase[]> {
    const headers = this.getHeadersWithToken();
    return this.httpClient.get<Purchase[]>(`${environment.API_HOST_URL}Purchase`, {headers}).pipe(
      tap((purchases: Purchase[]) => this.purchasesBehaviorSubject$.next(purchases)),
      catchError(error => {
        console.error('Error fetching purchases:', error);
        return [];
      })
    );
  }

  public createPurchase(purchase: IPurchase): Observable<any> {
    const headers = this.getHeadersWithToken();
    return this.httpClient.post<Purchase>(`${environment.API_HOST_URL}Purchase`, purchase ,{headers});
  }

  private getHeadersWithToken(): HttpHeaders {
    const token = sessionStorage.getItem('token') ?? ''; 
    const headers = new HttpHeaders({
      'token': token
    });
    return headers;
  }
}