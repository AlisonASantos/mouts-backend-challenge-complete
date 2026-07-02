import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse, ApiResponseList } from '../models/api-response.model';
import { environment } from '../../../environments/environment';

export interface Company {
  id: string;
  name: string;
  cnpj: string;
  socialReason: string;
}

export interface CreateCompanyRequest {
  name: string;
  cnpj: string;
  socialReason: string;
}

@Injectable({ providedIn: 'root' })
export class CompaniesService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/api/Companies`;

  getAll(): Observable<ApiResponse<ApiResponseList<Company>>> {
    return this.http.get<ApiResponse<ApiResponseList<Company>>>(this.apiUrl);
  }

  create(request: CreateCompanyRequest): Observable<ApiResponse<Company>> {
    return this.http.post<ApiResponse<Company>>(this.apiUrl, request);
  }

  update(id: string, request: CreateCompanyRequest): Observable<ApiResponse<Company>> {
    return this.http.put<ApiResponse<Company>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: string): Observable<ApiResponse<void>> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${id}`);
  }
}
