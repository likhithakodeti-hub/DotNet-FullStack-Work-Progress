
import { Component, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Appointment } from '../../models/appointment.model';
import { AppointmentForm } from '../../components/appointment-form/appointment-form';
import { AppointmentList } from '../../components/appointment-list/appointment-list';
import { AppointmentSummary } from '../../components/appointment-summary/appointment-summary';

@Component({
  selector: 'app-appointments',
  standalone: true,
  imports: [
    CommonModule,
    AppointmentForm,
    AppointmentList,
    AppointmentSummary
  ],
  templateUrl: './appointments.html',
  styleUrl: './appointments.css'
})
export class Appointments {

  appointments: Appointment[] = [];

  @ViewChild(AppointmentForm)
  appointmentForm!: AppointmentForm;

  addAppointment(appointment: Appointment): void {
    this.appointments = [...this.appointments, appointment];
  }

  cancelAppointment(id: number): void {

    this.appointments = this.appointments.map(appointment => {

      if (appointment.id === id) {
        return {
          ...appointment,
          status: 'Cancelled'
        };
      }

      return appointment;

    });

  }

  focusBookingForm(): void {
    this.appointmentForm.focusPatientName();
  }

}
