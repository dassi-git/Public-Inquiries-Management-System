import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Appeal } from '../models/appeal.model';

@Injectable({
  providedIn: 'root'
})
export class AppealsService {
  private apiUrl = 'https://localhost:7096/api/Appeals';

  constructor(private http: HttpClient) { }

  getAllAppeals(): Observable<Appeal[]> {
    return this.http.get<Appeal[]>(this.apiUrl);
  }

  updateAppealStatus(id: number): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}/status`, { status: 'In Treatment' });
  }
}
