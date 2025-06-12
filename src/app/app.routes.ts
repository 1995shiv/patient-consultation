import { Routes } from '@angular/router';
import { PatientFormComponent } from './patient-form/patient-form.component';
import { PatientListComponent } from './patient-list/patient-list.component';
import { ConsultationFormComponent } from './consultation-form/consultation-form.component';
import { ConsultationListComponent } from './consultation-list/consultation-list.component';

export const routes: Routes = [
  { path: 'patients/add', component: PatientFormComponent },
  { path: 'patients', component: PatientListComponent },
  {
    path: 'consultations/schedule/:patientId',
    component: ConsultationFormComponent,
  },
  { path: 'consultations/schedule', component: ConsultationFormComponent },
  { path: 'consultations/all', component: ConsultationListComponent },
  {
    path: 'consultations/patient/:patientId',
    component: ConsultationListComponent,
  },
  { path: '', redirectTo: 'patients', pathMatch: 'full' }, // Default route
  { path: '**', redirectTo: 'patients' }, // Wildcard route for 404
];
