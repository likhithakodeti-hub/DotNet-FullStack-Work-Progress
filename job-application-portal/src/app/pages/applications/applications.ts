import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { ApplicationService } from '../../services/application';
import { Application } from '../../models/application.model';

@Component({
  selector: 'app-applications',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './applications.html',
  styleUrl: './applications.css'
})
export class Applications implements OnInit {

  applications: Application[] = [];

  searchText: string = '';
  selectedRole: string = '';

  constructor(private applicationService: ApplicationService) {}

  ngOnInit(): void {
    this.loadApplications();
  }

  // Get all applications
  loadApplications(): void {
    this.applications = this.applicationService.getAllApplications();
  }

  // Search and filter applications
  get filteredApplications(): Application[] {
    return this.applications.filter(application => {

      const name = application.personalInformation.fullName.toLowerCase();

      const matchesName = name.includes(this.searchText.toLowerCase());

      const matchesRole =
        this.selectedRole === '' ||
        application.professionalInformation.jobRole === this.selectedRole;

      return matchesName && matchesRole;
    });
  }

  // Delete application
  deleteApplication(id: number): void {
    const confirmDelete = confirm(
      'Are you sure you want to delete this application?'
    );

    if (confirmDelete) {
      this.applicationService.deleteApplication(id);
      this.loadApplications();
    }
  }

}