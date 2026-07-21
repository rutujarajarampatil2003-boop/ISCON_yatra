import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private http = inject(HttpClient);
  private baseUrl = 'http://localhost:5206/api';

  getAll<T>(endpoint: string): Observable<T[]> {
    return this.http.get<T[]>(`${this.baseUrl}/${endpoint}`);
  }

  getById<T>(endpoint: string, id: string | number): Observable<T> {
    return this.http.get<T>(`${this.baseUrl}/${endpoint}/${encodeURIComponent(id)}`);
  }

  create<T>(endpoint: string, item: T): Observable<T> {
    return this.http.post<T>(`${this.baseUrl}/${endpoint}`, item);
  }

  update<T>(endpoint: string, id: string | number, item: T): Observable<any> {
    return this.http.put(`${this.baseUrl}/${endpoint}/${encodeURIComponent(id)}`, item);
  }

  delete(endpoint: string, id: string | number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${endpoint}/${encodeURIComponent(id)}`);
  }

  // Helper for composite keys (e.g. YatriAttendance, YatriSeat, YatriBed)
  getComposite<T>(endpoint: string, key1: string | number, key2: string | number): Observable<T> {
    return this.http.get<T>(`${this.baseUrl}/${endpoint}/${key1}/${key2}`);
  }

  updateComposite<T>(endpoint: string, key1: string | number, key2: string | number, item: T): Observable<any> {
    return this.http.put(`${this.baseUrl}/${endpoint}/${key1}/${key2}`, item);
  }

  deleteComposite(endpoint: string, key1: string | number, key2: string | number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${endpoint}/${key1}/${key2}`);
  }
}
