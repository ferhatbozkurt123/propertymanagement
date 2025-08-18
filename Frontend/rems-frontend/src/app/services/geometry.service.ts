import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Geometry, GeometryOperation, AreaAnalysisResult } from '../models/geometry.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class GeometryService {
  private apiUrl = `${environment.apiUrl}/geometry`;

  constructor(private http: HttpClient) { }

  saveGeometry(name: string, coordinates: number[][], area: number): Observable<Geometry> {
    return this.http.post<Geometry>(this.apiUrl, {
      name,
      coordinates,
      area
    });
  }

  getGeometries(): Observable<Geometry[]> {
    return this.http.get<Geometry[]>(this.apiUrl);
  }

  computeIntersection(geometryA: number[][], geometryB: number[][]): Observable<AreaAnalysisResult> {
    return this.http.post<AreaAnalysisResult>(`${this.apiUrl}/intersection`, {
      geometryA,
      geometryB
    });
  }

  computeUnion(geometries: number[][][]): Observable<AreaAnalysisResult> {
    return this.http.post<AreaAnalysisResult>(`${this.apiUrl}/union`, {
      geometries
    });
  }

  deleteGeometry(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
