
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './footer.html',
  styleUrl: './footer.css'
})
export class Footer {

  hospitalName = 'GreenCare Hospital';

  phone = '+91 98765 43210';

  email = 'contact@greencarehospital.com';

  address = 'Gudivada, Andhra Pradesh, India';

  currentYear = new Date().getFullYear();

}
