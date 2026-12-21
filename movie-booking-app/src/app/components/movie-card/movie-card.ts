
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Movie } from '../../models/movie.model';
import { MovieHighlight } from '../../directives/movie-highlight';
import { TrendingMovie } from '../../directives/trending-movie';
import { DiscountPricePipe } from '../../pipes/discount-price-pipe';

@Component({
  selector: 'app-movie-card',
  standalone: true,
  imports: [
    CommonModule,
    MovieHighlight,
    TrendingMovie,
    DiscountPricePipe,
  ],
  templateUrl: './movie-card.html',
  styleUrl: './movie-card.css'
})
export class MovieCard {

  @Input() movie!: Movie;

  @Output() bookMovie = new EventEmitter<Movie>();

  @Output() selectMovie = new EventEmitter<Movie>();

  showTimings: string[] = [
    '10:00 AM',
    '02:00 PM',
    '06:00 PM',
    '09:00 PM'
  ];

  getRatingColor(): string {

    if (this.movie.rating >= 8) {
      return 'green';
    }
    else if (this.movie.rating >= 5) {
      return 'orange';
    }
    else {
      return 'red';
    }

  }

  getPriceColor(): string {

    if (this.movie.discountPercentage > 0) {
      return 'green';
    }
    else {
      return 'red';
    }

  }

  getBadgeClass(): string {

    switch (this.movie.status) {

      case 'Now Showing':
        return 'bg-success';

      case 'Coming Soon':
        return 'bg-warning text-dark';

      case 'Housefull':
        return 'bg-danger';

      default:
        return 'bg-secondary';

    }

  }

}