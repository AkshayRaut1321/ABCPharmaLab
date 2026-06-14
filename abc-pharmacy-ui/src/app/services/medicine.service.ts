import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';
import { Medicine } from '../models/medicine.model';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class MedicineService {

  constructor(private http: HttpClient) {

  }

  getMedicines(): Observable<Medicine[]> {
    return this.http.get<Medicine[]>(`${environment.apiUrl}/medicines`);
  }

  addMedicine(medicine: Medicine): Observable<Medicine> {
    return this.http.post<Medicine>(`${environment.apiUrl}/medicines`, medicine);
  }
}
