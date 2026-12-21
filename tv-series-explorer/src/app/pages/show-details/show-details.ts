
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show.model';

import { RatingStatusPipe } from '../../pipes/rating-status-pipe';
import { RuntimeFormatPipe } from '../../pipes/runtime-format-pipe';
import { GenreFormatPipe } from '../../pipes/genre-format-pipe';
import { ShowStatusPipe } from '../../pipes/show-status-pipe';
import { ShortDescriptionPipe } from '../../pipes/short-description-pipe';

@Component({
  selector: 'app-show-details',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RatingStatusPipe,
    RuntimeFormatPipe,
    GenreFormatPipe,
    ShowStatusPipe,
    ShortDescriptionPipe
  ],
  templateUrl: './show-details.html',
  styleUrl: './show-details.css'
})
export class ShowDetails implements OnInit {

  private route = inject(ActivatedRoute);
  private showService = inject(ShowService);
  private cdr = inject(ChangeDetectorRef);

  show: Show | null = null;
  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(id) || id <= 0) {
      this.errorMessage = 'Invalid TV show ID.';
      return;
    }

    this.loadShow(id);
  }

  loadShow(id: number): void {

    this.loading = true;
    this.errorMessage = '';

    this.showService.getShowById(id).subscribe({

      next: (data) => {
        console.log('Show data received:', data);

        this.show = data;
        this.loading = false;

        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Show API error:', error);

        this.errorMessage =
          'Unable to load show details. Please try again.';

        this.loading = false;

        this.cdr.detectChanges();
      }

    });
  }
}
