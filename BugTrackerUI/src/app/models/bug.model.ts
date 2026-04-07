export interface Bug {
  id?: number;
  title: string;
  description: string;
  status: 'Open' | 'Closed' | 'Work In Progress' | 'Hold' | 'Rejected';
  priority: 'Low' | 'Medium' | 'High' | 'Critical';
  createdAt?: string;
  updatedAt?: string;
}
