
import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {

  private router = inject(Router);

  hospitalName = 'GreenCare Hospital';

  tagline = 'Compassionate Care, Healthier Lives';

  description = 'At GreenCare Hospital, we are committed to providing quality healthcare through experienced doctors, modern facilities and personalized patient care. Your health and well-being are our priority.';

  hospitalImageUrl = 'https://www.ucihealth.org/-/media/images/services/content-images/sustainability/sustainability-1400x900.jpg';

  bookAppointment(): void {
    this.router.navigate(['/appointments']);
  }

}
