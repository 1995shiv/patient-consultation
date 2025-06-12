import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Consultation } from '../models/consultation.model';

@Injectable({
  providedIn: 'root',
})
export class ConsultationService {
  private apiUrl = 'https://localhost:7192/api/Consultations'; // Corrected .NET API URL

  constructor(private http: HttpClient) {}

  getConsultationsByPatient(patientId: number): Observable<Consultation[]> {
    return this.http.get<Consultation[]>(
      `${this.apiUrl}/ByPatient/${patientId}`
    );
  }

  getAllConsultations(): Observable<Consultation[]> {
    return this.http.get<Consultation[]>(this.apiUrl);
  }

  addConsultation(
    consultation: Consultation,
    file: File | null
  ): Observable<Consultation> {
    const formData = new FormData();
    formData.append('patientId', consultation.patientId.toString());
    formData.append('date', consultation.date.toISOString()); // Ensure date is correctly formatted
    formData.append('notes', consultation.notes);
    formData.append('status', consultation.status);
    if (file) {
      formData.append('attachmentFile', file, file.name);
    }

    // Send FormData to the main consultations endpoint
    return this.http.post<Consultation>(this.apiUrl, formData);
  }

  updateConsultation(id: number, consultation: Consultation): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, consultation);
  }

  deleteConsultation(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
