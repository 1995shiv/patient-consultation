import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ConsultationService } from '../services/consultation.service';
import { Consultation } from '../models/consultation.model';
import { Patient } from '../models/patient.model';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-consultation-form',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './consultation-form.component.html',
  styleUrls: ['./consultation-form.component.scss'],
})
export class ConsultationFormComponent implements OnInit {
  @Input() selectedPatientId: number | null = null;
  @Output() consultationAdded = new EventEmitter<Consultation>();

  consultation: Consultation = {
    patientId: 0,
    date: new Date(),
    notes: '',
    status: 'Pending',
    attachments: '',
  };

  constructor(private consultationService: ConsultationService) {}

  ngOnInit(): void {
    if (this.selectedPatientId) {
      this.consultation.patientId = this.selectedPatientId;
    }
  }

  onSubmit(): void {
    if (this.selectedPatientId) {
      this.consultation.patientId = this.selectedPatientId;
      this.consultationService
        .addConsultation(this.consultation)
        .subscribe((newConsultation) => {
          console.log('Consultation added:', newConsultation);
          this.consultationAdded.emit(newConsultation);
          this.resetForm();
        });
    } else {
      console.error('No patient selected for consultation.');
    }
  }

  resetForm(): void {
    this.consultation = {
      patientId: this.selectedPatientId || 0,
      date: new Date(),
      notes: '',
      status: 'Pending',
      attachments: '',
    };
  }
}
