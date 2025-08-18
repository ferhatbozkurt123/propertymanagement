import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Property, PropertyFilter } from '../models/property.model';
import { AuthService } from './auth.service';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PropertyService {
  private apiUrl = `${environment.apiUrl}/property`; // Changed from /properties to /property

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) { }

  getProperties(filter?: PropertyFilter, page: number = 1, pageSize: number = 10): Observable<Property[]> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());

    if (filter) {
      if (filter.city) params = params.set('city', filter.city);
      if (filter.district) params = params.set('district', filter.district);
      if (filter.neighborhood) params = params.set('neighborhood', filter.neighborhood);
      if (filter.parcelNumber) params = params.set('parcelNumber', filter.parcelNumber);
      if (filter.lotNumber) params = params.set('lotNumber', filter.lotNumber);
      if (filter.address) params = params.set('address', filter.address);
      if (filter.propertyType) params = params.set('propertyType', filter.propertyType);
      if (filter.owner) params = params.set('owner', filter.owner);
    }

    if (this.authService.isAdmin()) {
      return this.http.get<Property[]>(`${this.apiUrl}/all`, { params });
    } else {
      return this.http.get<Property[]>(`${this.apiUrl}/my-properties`, { params });
    }
  }

  getPropertyById(id: number): Observable<Property> {
    return this.http.get<Property>(`${this.apiUrl}/${id}`);
  }

  createProperty(property: Property): Observable<Property> {
    return this.http.post<Property>(this.apiUrl, property);
  }

  updateProperty(id: number, property: Property): Observable<Property> {
    return this.http.put<Property>(`${this.apiUrl}/${id}`, property);
  }

  deleteProperty(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  deleteMultipleProperties(ids: number[]): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/delete-multiple`, { ids });
  }

  exportToExcel(filter?: PropertyFilter): Observable<Blob> {
    let params = new HttpParams();
    if (filter) {
      Object.keys(filter).forEach(key => {
        const value = filter[key as keyof PropertyFilter];
        if (value !== undefined && value !== null && value !== '') {
          params = params.set(key, value.toString());
        }
      });
    }
    return this.http.get(`${this.apiUrl}/export/excel`, { 
      params, 
      responseType: 'blob' 
    });
  }

  exportToPdf(filter?: PropertyFilter): Observable<Blob> {
    let params = new HttpParams();
    if (filter) {
      Object.keys(filter).forEach(key => {
        const value = filter[key as keyof PropertyFilter];
        if (value !== undefined && value !== null && value !== '') {
          params = params.set(key, value.toString());
        }
      });
    }
    return this.http.get(`${this.apiUrl}/export/pdf`, { 
      params, 
      responseType: 'blob' 
    });
  }

  importFromExcel(file: File): Observable<{ message: string, count: number }> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ message: string, count: number }>(`${this.apiUrl}/import`, formData);
  }

  uploadImage(propertyId: number, file: File): Observable<{ imageUrl: string }> {
    const formData = new FormData();
    formData.append('image', file);
    return this.http.post<{ imageUrl: string }>(`${this.apiUrl}/${propertyId}/image`, formData);
  }
}
