import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Medicine } from '../models/medicine.model';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { Sale } from '../models/sale.model';

@Injectable({
  providedIn: 'root'
})
export class SaleService {

  constructor(private http: HttpClient) {

  }

  recordSale(sale: Sale): Observable<Medicine> {
    return this.http.post<Medicine>(`${environment.apiUrl}/sales`, sale);
  }
}
