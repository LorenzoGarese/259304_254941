import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {

  private userTokenKey = 'token';
  private userRoleKey = 'role';

  constructor() { }

  public getToken(): string | null {
    return sessionStorage.getItem(this.userTokenKey);
  }

  public setToken(token: string): void {
    sessionStorage.setItem(this.userTokenKey, token);
  }

  public removeToken(): void {
    sessionStorage.removeItem(this.userTokenKey);
  }

  public getUserRole(): string | null {
    return sessionStorage.getItem(this.userRoleKey);
  }

  public setUserRole(userRole: string): void {
    sessionStorage.setItem(this.userRoleKey, userRole);
  }

  public removeUserRole(): void {
    sessionStorage.removeItem(this.userRoleKey);
  }

  public isAuthenticated(): boolean {
    const token = this.getToken();
    if(!token) {
      return false;
    }
    return true;
  }

  isAuthorized(expectedRoles: string[]): boolean {
    const userRole = this.getUserRole();
    return expectedRoles.includes(userRole as string);    
  }
}
