import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConsultationService } from '../services/consultation.service';
import { Consultation } from '../models/consultation.model';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-consultation-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './consultation-list.component.html',
  styleUrls: ['./consultation-list.component.scss'],
})
export class ConsultationListComponent implements OnInit {
  consultations: Consultation[] = [];

  constructor(
    private consultationService: ConsultationService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe((params) => {
      const patientIdParam = params.get('patientId');
      if (patientIdParam) {
        this.getConsultationsByPatientId(+patientIdParam);
      } else {
        this.getAllConsultations();
      }
    });
  }

  private getConsultationsByPatientId(patientId: number): void {
    this.consultationService
      .getConsultationsByPatient(patientId)
      .subscribe((consultations) => {
        this.consultations = consultations;
      });
  }

  private getAllConsultations(): void {
    this.consultationService
      .getAllConsultations()
      .subscribe((consultations) => {
        this.consultations = consultations;
      });
  }
}
