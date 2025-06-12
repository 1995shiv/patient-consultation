import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ConsultationService } from '../services/consultation.service';
import { Consultation } from '../models/consultation.model';
import { Patient } from '../models/patient.model';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-consultation-form',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './consultation-form.component.html',
  styleUrls: ['./consultation-form.component.scss'],
})
export class ConsultationFormComponent implements OnInit {
  @Output() consultationAdded = new EventEmitter<Consultation>();

  consultation: Consultation = {
    patientId: 0,
    date: new Date(),
    notes: '',
    status: 'Pending',
    attachments: '',
  };
  selectedFile: File | null = null;

  constructor(
    private consultationService: ConsultationService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe((params) => {
      const patientIdParam = params.get('patientId');
      if (patientIdParam) {
        this.consultation.patientId = +patientIdParam;
      } else {
        console.warn('No patientId found in route parameters.');
      }
    });
  }

  onFileSelected(event: Event): void {
    const element = event.currentTarget as HTMLInputElement;
    let fileList: FileList | null = element.files;
    if (fileList && fileList.length > 0) {
      this.selectedFile = fileList[0];
    } else {
      this.selectedFile = null;
    }
  }

  onSubmit(): void {
    if (!this.consultation.patientId) {
      console.error(
        'No patient selected for consultation. (via route param check)'
      );
      return;
    }

    this.addConsultation(); // Now calls the private helper method
  }

  private addConsultation(): void {
    // Ensure consultation.date is a Date object before sending
    const consultationToSend = { ...this.consultation }; // Create a shallow copy
    if (typeof consultationToSend.date === 'string') {
      consultationToSend.date = new Date(consultationToSend.date); // Convert string to Date object
    }

    this.consultationService
      .addConsultation(consultationToSend, this.selectedFile)
      .subscribe(
        (newConsultation) => {
          console.log('Consultation added:', newConsultation);
          this.consultationAdded.emit(newConsultation);
          this.resetForm();
        },
        (error) => {
          console.error('Error adding consultation or uploading file:', error);
          // Handle error, e.g., show a message to the user
        }
      );
  }

  resetForm(): void {
    this.consultation = {
      patientId: this.consultation.patientId || 0,
      date: new Date(),
      notes: '',
      status: 'Pending',
      attachments: '',
    };
  }
}
