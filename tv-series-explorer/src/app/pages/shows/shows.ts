
import { Component, OnInit, inject,ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show.model';
import { ShowCard } from '../../components/show-card/show-card';

@Component({
  selector: 'app-shows',
  standalone: true,
  imports: [CommonModule, FormsModule, ShowCard],
  templateUrl: './shows.html',
  styleUrl: './shows.css'
})
export class Shows implements OnInit {

  private showService = inject(ShowService);
  private cdr = inject(ChangeDetectorRef);

  shows: Show[] = [];
  filteredShows: Show[] = [];

  searchText = '';
  selectedLanguage = '';
  selectedGenre = '';
  selectedRating = '';
  selectedStatus = '';

  languages: string[] = [];
  genres: string[] = [];
  statuses: string[] = [];

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadShows();
  }

  // Fetch shows from TVmaze
  loadShows(): void {
  this.loading = true;
  this.errorMessage = '';

  this.showService.getAllShows().subscribe({

    next: (data) => {
      this.shows = data;

      this.languages = [
        ...new Set(
          this.shows
            .map(show => show.language)
            .filter((language): language is string => !!language)
        )
      ].sort();

      this.updateFilters();
      this.applyFilters();
      this.loading = false;

      this.cdr.markForCheck();
    },

    error: () => {
      this.shows = [];
      this.filteredShows = [];
      this.errorMessage = 'Unable to load TV shows. Please try again.';
      this.loading = false;

      this.cdr.markForCheck();
    }

  });
}

  // Update genre and status dropdown values
  updateFilters(): void {
    this.genres = [
      ...new Set(this.shows.flatMap(show => show.genres))
    ].sort();

    this.statuses = [
      ...new Set(
        this.shows
          .map(show => show.status)
          .filter((status): status is string => !!status)
      )
    ].sort();
  }

  // Search shows

searchShows(): void {
  const searchValue = this.searchText.trim();

  if (!searchValue) {
    this.loadShows();
    return;
  }

  this.loading = true;
  this.errorMessage = '';

  this.showService.searchShows(searchValue).subscribe({

    next: (data) => {
      this.shows = data.map(item => item.show);

      this.languages = [
        ...new Set(
          this.shows
            .map(show => show.language)
            .filter((language): language is string => !!language)
        )
      ].sort();

      this.updateFilters();
      this.applyFilters();

      this.loading = false;
      this.cdr.markForCheck();
    },

    error: (error) => {
      console.error('Search error:', error);

      this.shows = [];
      this.filteredShows = [];
      this.errorMessage = 'Unable to search TV shows. Please try again.';

      this.loading = false;
      this.cdr.markForCheck();
    }

  });
}


  // Apply all filters
 
  // Apply all filters
  applyFilters(): void {

    this.filteredShows = this.shows.filter(show => {

      const languageMatch =
        !this.selectedLanguage ||
        show.language === this.selectedLanguage;

      const genreMatch =
        !this.selectedGenre ||
        show.genres?.includes(this.selectedGenre);

      const statusMatch =
        !this.selectedStatus ||
        show.status === this.selectedStatus;

      const rating = show.rating?.average;

      let ratingMatch = true;

      if (this.selectedRating === 'high') {
        ratingMatch = rating !== null &&
          rating !== undefined && rating >= 8;
      }

      if (this.selectedRating === 'medium') {
        ratingMatch = rating !== null &&
          rating !== undefined && rating >= 6 && rating < 8;
      }

      if (this.selectedRating === 'low') {
        ratingMatch = rating !== null &&
          rating !== undefined && rating < 6;
      }

      return languageMatch &&
        genreMatch &&
        statusMatch &&
        ratingMatch;
    });

    this.cdr.markForCheck();
  }

  // Clear all filters
  clearFilters(): void {
    this.searchText = '';
    this.selectedLanguage = '';
    this.selectedGenre = '';
    this.selectedRating = '';
    this.selectedStatus = '';

    this.loadShows();
  }
}
