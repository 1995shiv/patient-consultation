import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { PatientService } from '../services/patient.service';
import { Patient } from '../models/patient.model';

@Component({
  selector: 'app-patient-form',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './patient-form.component.html',
  styleUrls: ['./patient-form.component.scss'],
})
export class PatientFormComponent {
  patient: Patient = { name: '', age: null, gender: '' };

  constructor(private patientService: PatientService) {}

  onSubmit(): void {
    this.patientService.addPatient(this.patient).subscribe((newPatient) => {
      console.log('Patient added:', newPatient);
      // Optionally, reset the form or navigate
      this.patient = { name: '', age: null, gender: '' }; // Reset form
    });
  }
}
