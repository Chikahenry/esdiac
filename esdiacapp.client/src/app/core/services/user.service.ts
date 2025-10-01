import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { User, UpdateUser } from '../../models/user.model';
import { environment } from '../../../../environments/evironment';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private readonly API_URL = environment.baseUrl;

  constructor(private http: HttpClient) { }

  getAllUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${this.API_URL}/users`);
  }

  changePassword(currentPassword: string, newPassword: string): Observable<any> {
    return this.http.post(`${this.API_URL}/users/me/change-password`, {
      currentPassword,
      newPassword
    });
  }
}
