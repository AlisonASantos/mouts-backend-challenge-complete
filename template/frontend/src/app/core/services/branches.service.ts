import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse, ApiResponseList } from '../models/api-response.model';
import { environment } from '../../../environments/environment';

export interface Branch {
  id: string;
  name: string;
  address: string;
  city: string;
  state: string;
  cnpj: string;
  companyId: string;
}

export interface CreateBranchRequest {
  name: string;
  address: string;
  city: string;
  state: string;
  cnpj: string;
  companyId: string;
}

@Injectable({ providedIn: 'root' })
export class BranchesService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/api/Branches`;

  getAll(): Observable<ApiResponse<ApiResponseList<Branch>>> {
    return this.http.get<ApiResponse<ApiResponseList<Branch>>>(this.apiUrl);
  }

  create(request: CreateBranchRequest): Observable<ApiResponse<Branch>> {
    return this.http.post<ApiResponse<Branch>>(this.apiUrl, request);
  }

  update(id: string, request: CreateBranchRequest): Observable<ApiResponse<Branch>> {
    return this.http.put<ApiResponse<Branch>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: string): Observable<ApiResponse<void>> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${id}`);
  }
}
