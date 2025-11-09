import { ENVIRONMENT_INITIALIZER, Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, throwError } from 'rxjs';
import { environment } from 'src/environments/environment';
import { IRegisterUserInterface } from '../interfaces/register-user';
import { IUserInterface } from '../interfaces/user-interface';
import { User } from '../models/user';
import { ILoginUserInterface } from '../interfaces/login-user.interface';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private readonly baseUrl: string = environment.API_HOST_URL + 'User/';
  private _usersBehaviorSubject$: BehaviorSubject<User[] | undefined>;

  constructor(
    private _httpClient: HttpClient,
  ) {
    this._usersBehaviorSubject$ = new BehaviorSubject<User[] | undefined>(undefined);
  }

  public get users$(): Observable<User[] | undefined> {
    return this._usersBehaviorSubject$.asObservable();
  }

  public getUsers(): Observable<User[]> {
    const token = sessionStorage.getItem('token') ?? ''; 
    const headers = new HttpHeaders({
      'token': token
    });
    headers.append('token', token);
    return this._httpClient.get<User[]>(`${environment.API_HOST_URL}User`, {headers});
  }

  getUserByEmail(email: string): Observable<User> {
    const token = sessionStorage.getItem('token') ?? '';
    const headers = new HttpHeaders({
      'token': token
    });
    const url = `${environment.API_HOST_URL}User?email=${email}`;
    return this._httpClient.get<User>(url, { headers }).pipe(
      catchError((error: any) => {
        return throwError(error);
      })
    );
  }
  
  register(request: IRegisterUserInterface) : Observable<any> {
    return this._httpClient.post(`${environment.API_HOST_URL}User`, request).pipe(
      catchError(this.handleError)
    );
  }

  login(login: ILoginUserInterface): Observable<string> {
    return this._httpClient.post(`${environment.API_HOST_URL}User/session`, login , { responseType: 'text' });
  }

  logout(): Observable<any> {
    const token = sessionStorage.getItem('token') ?? '';
    const headers = new HttpHeaders({
      'token': token
    });
    sessionStorage.clear()
    return this._httpClient.delete(`${environment.API_HOST_URL}User/session`, { headers });
  }

  getUserById(id: number): Observable<any> {
    const token = sessionStorage.getItem('token') ?? '';
    const headers = new HttpHeaders({
      'token': token
    });
    const url = `${environment.API_HOST_URL}User/${id}`;
    return this._httpClient.get<any>(url, {headers});
  }


  getUserByToken(token: string) {
    const headers = new HttpHeaders({
      'token': token
    });
    const url = `${environment.API_HOST_URL}User/token`;
    return this._httpClient.get<any>(url,{headers});
  }

  deleteUser(userId: number): Observable<any> {
    const url = `${this.baseUrl}${userId}`;
    const headers = this.getHeadersWithToken();
    return this._httpClient.delete(url, { headers });
  }

  
  updateUser(userId: number, userToUpdate: IUserInterface): Observable<any> {
    const url = `${this.baseUrl}${userId}`;
    const headers = this.getHeadersWithToken();
    return this._httpClient.put(url, userToUpdate, { headers }).pipe(
      catchError((error: any) => {
        return throwError(error);
      })
    );
  }

  private getHeadersWithToken(): HttpHeaders {
    const token = sessionStorage.getItem('token') ?? ''; 
    const headers = new HttpHeaders({
      'token': token
    });
    return headers;
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = 'An error occurred on the server.';
    
    if (error.error instanceof ErrorEvent) {
      console.error(error);
      errorMessage = `Client error: ${error.error.message}`;
    } else if (error.status) {
      console.error(error);
      errorMessage = `Server error: ${error.status} - ${error.error.message}`;
    }

    return throwError(errorMessage);
  }
}