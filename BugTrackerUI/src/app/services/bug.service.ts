import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Bug } from '../models/bug.model';

@Injectable({
  providedIn: 'root'
})
export class BugService {
  private apiUrl = '/api/Bug'; // Uses proxy configured in proxy.conf.json

  constructor(private http: HttpClient) { }

  getBugs(): Observable<Bug[]> {
    return this.http.get<Bug[]>(this.apiUrl);
  }

  getBug(id: number): Observable<Bug> {
    return this.http.get<Bug>(`${this.apiUrl}/${id}`);
  }

  createBug(bug: Bug): Observable<Bug> {
    return this.http.post<Bug>(this.apiUrl, bug);
  }

  updateBug(id: number, bug: Bug): Observable<Bug> {
    return this.http.put<Bug>(`${this.apiUrl}/${id}`, bug);
  }

  deleteBug(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
