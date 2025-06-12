export interface Consultation {
  id?: number;
  patientId: number;
  date: Date;
  notes: string;
  status: string; // e.g., "Pending", "Completed", "Canceled"
  attachments: string; // Storing as a string for simplicity
}
