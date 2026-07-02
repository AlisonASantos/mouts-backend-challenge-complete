import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse, ApiResponseList } from '../models/api-response.model';
import { Product } from '../models/product.model';
import { environment } from '../../../environments/environment';

export interface CreateProductRequest {
  title: string;
  description: string;
  price: number;
  isActive?: boolean;
}

export interface UpdateProductRequest {
  title: string;
  description: string;
  price: number;
  isActive?: boolean;
}

@Injectable({ providedIn: 'root' })
export class ProductsService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/api/Products`;

  getAll(): Observable<ApiResponse<ApiResponseList<Product>>> {
    return this.http.get<ApiResponse<ApiResponseList<Product>>>(this.apiUrl);
  }

  getById(id: string): Observable<ApiResponse<Product>> {
    return this.http.get<ApiResponse<Product>>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateProductRequest): Observable<ApiResponse<Product>> {
    return this.http.post<ApiResponse<Product>>(this.apiUrl, request);
  }

  update(id: string, request: UpdateProductRequest): Observable<ApiResponse<Product>> {
    return this.http.put<ApiResponse<Product>>(`${this.apiUrl}/${id}`, request);
  }
}
