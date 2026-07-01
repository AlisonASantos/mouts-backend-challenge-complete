import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse, ApiResponseList } from '../models/api-response.model';
import { Sale, CreateSaleRequest, UpdateSaleRequest } from '../models/sale.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class SalesService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/api/Sales`;

  getAll(): Observable<ApiResponse<ApiResponseList<Sale>>> {
    return this.http.get<ApiResponse<ApiResponseList<Sale>>>(this.apiUrl);
  }

  getById(id: string): Observable<ApiResponse<ApiResponse<Sale>>> {
    return this.http.get<ApiResponse<ApiResponse<Sale>>>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateSaleRequest): Observable<ApiResponse<Sale>> {
    return this.http.post<ApiResponse<Sale>>(this.apiUrl, request);
  }

  update(id: string, request: UpdateSaleRequest): Observable<ApiResponse<ApiResponse<Sale>>> {
    return this.http.put<ApiResponse<ApiResponse<Sale>>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: string): Observable<ApiResponse<void>> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${id}`);
  }

  cancelItem(saleId: string, itemId: string): Observable<ApiResponse<void>> {
    return this.http.patch<ApiResponse<void>>(
      `${this.apiUrl}/${saleId}/items/${itemId}/cancel`, {}
    );
  }
}
