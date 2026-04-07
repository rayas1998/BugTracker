import { Component, OnInit } from '@angular/core';
import { BugService } from '../../services/bug.service';
import { Bug } from '../../models/bug.model';

@Component({
  selector: 'app-bug-dashboard',
  templateUrl: './bug-dashboard.html',
  styleUrl: './bug-dashboard.css',
  standalone: false
})
export class BugDashboard implements OnInit {
  bugs: Bug[] = [];
  filteredBugs: Bug[] = [];
  selectedStatus: string = 'All';
  showModal: boolean = false;
  currentBug: Bug = this.getEmptyBug();
  isEditing: boolean = false;

  statusOptions = ['Open', 'Closed', 'Work In Progress', 'Hold', 'Rejected'];
  priorityOptions = ['Low', 'Medium', 'High', 'Critical'];

  constructor(private bugService: BugService) {}

  ngOnInit(): void {
    this.loadBugs();
  }

  loadBugs(): void {
    this.bugService.getBugs().subscribe({
      next: (data) => {
        this.bugs = data;
        this.filterBugs();
      },
      error: (err) => console.error('Error loading bugs', err)
    });
  }

  filterBugs(): void {
    if (this.selectedStatus === 'All') {
      this.filteredBugs = [...this.bugs];
    } else {
      this.filteredBugs = this.bugs.filter(b => b.status === this.selectedStatus);
    }
  }

  getEmptyBug(): Bug {
    return {
      title: '',
      description: '',
      status: 'Open',
      priority: 'Medium'
    };
  }

  openAddModal(): void {
    this.currentBug = this.getEmptyBug();
    this.isEditing = false;
    this.showModal = true;
  }

  openEditModal(bug: Bug): void {
    this.currentBug = { ...bug };
    this.isEditing = true;
    this.showModal = true;
  }

  saveBug(): void {
    if (this.isEditing && this.currentBug.id) {
      this.bugService.updateBug(this.currentBug.id, this.currentBug).subscribe(() => {
        this.loadBugs();
        this.closeModal();
      });
    } else {
      this.bugService.createBug(this.currentBug).subscribe(() => {
        this.loadBugs();
        this.closeModal();
      });
    }
  }

  deleteBug(id: number | undefined): void {
    if (!id) return;
    if (confirm('Are you sure you want to delete this bug?')) {
      this.bugService.deleteBug(id).subscribe(() => {
        this.loadBugs();
      });
    }
  }

  closeModal(): void {
    this.showModal = false;
  }

  getStatusClass(status: string): string {
    return status.toLowerCase().replace(/ /g, '-');
  }
}
