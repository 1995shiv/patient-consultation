import { Component } from '@angular/core';
import { RouterModule, RouterOutlet } from '@angular/router';
import { PatientFormComponent } from './patient-form/patient-form.component';
import { PatientListComponent } from './patient-list/patient-list.component';
import { ConsultationFormComponent } from './consultation-form/consultation-form.component';
import { ConsultationListComponent } from './consultation-list/consultation-list.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    RouterModule,
    RouterOutlet,
    PatientFormComponent,
    PatientListComponent,
    ConsultationFormComponent,
    ConsultationListComponent,
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
})
export class AppComponent {
  title = 'sproject';
}
