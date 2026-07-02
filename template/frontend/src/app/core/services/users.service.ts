import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse, ApiResponseList } from '../models/api-response.model';
import { User, CreateUserRequest, UpdateUserRequest } from '../models/user.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class UsersService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/api/Users`;

  getAll(): Observable<ApiResponse<ApiResponseList<User>>> {
    return this.http.get<ApiResponse<ApiResponseList<User>>>(this.apiUrl);
  }

  getById(id: string): Observable<ApiResponse<ApiResponse<User>>> {
    return this.http.get<ApiResponse<ApiResponse<User>>>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateUserRequest): Observable<ApiResponse<User>> {
    return this.http.post<ApiResponse<User>>(this.apiUrl, request);
  }

  update(id: string, request: UpdateUserRequest): Observable<ApiResponse<User>> {
    return this.http.put<ApiResponse<User>>(`${this.apiUrl}/${id}`, request);
  }
}
