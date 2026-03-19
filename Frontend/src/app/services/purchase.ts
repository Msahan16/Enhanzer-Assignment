import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PurchaseService {
  private apiUrl = 'http://localhost:5231/api/Auth'; // For locations
  private purchaseUrl = 'http://localhost:5231/api/Purchase'; // For submission

  constructor(private http: HttpClient) { }

  getLocations(): Observable<any> {
    return this.http.get(`${this.apiUrl}/locations`);
  }

  submitBill(bill: any): Observable<any> {
    return this.http.post(`${this.purchaseUrl}/submit`, bill);
  }
}
