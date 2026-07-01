import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Cart, CreateCartRequest, UpdateCartRequest } from '../models/cart.model';
import { ApiResponse, ApiResponseList } from '../models/api-response.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class CartsService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/api/Carts`;

  getAll(): Observable<ApiResponse<ApiResponseList<Cart>>> {
    return this.http.get<ApiResponse<ApiResponseList<Cart>>>(this.apiUrl);
  }

  getById(id: string): Observable<ApiResponse<Cart>> {
    return this.http.get<ApiResponse<Cart>>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateCartRequest): Observable<ApiResponse<Cart>> {
    return this.http.post<ApiResponse<Cart>>(this.apiUrl, request);
  }

  update(id: string, request: UpdateCartRequest): Observable<ApiResponse<Cart>> {
    return this.http.put<ApiResponse<Cart>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: string): Observable<ApiResponse<void>> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${id}`);
  }
}
