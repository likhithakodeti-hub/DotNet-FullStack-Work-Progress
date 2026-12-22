import { Injectable } from '@angular/core';
import { Application } from '../models/application.model';

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {

  private applications: Application[] = [];
  private nextId = 1;

  addApplication(application: Omit<Application, 'id'>): Application {

    const newApplication: Application = {
      ...application,
      id: this.nextId++
    };

    this.applications.push(newApplication);

    return newApplication;
  }

  getAllApplications(): Application[] {
    return this.applications;
  }

  getApplicationById(id: number): Application | undefined {
    return this.applications.find(app => app.id === id);
  }

  deleteApplication(id: number): void {
    this.applications = this.applications.filter(app => app.id !== id);
  }
}