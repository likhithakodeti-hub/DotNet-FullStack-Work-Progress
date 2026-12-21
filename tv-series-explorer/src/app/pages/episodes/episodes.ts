
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { ShowService } from '../../services/show';
import { Episode } from '../../models/episode.model';

import { RuntimeFormatPipe } from '../../pipes/runtime-format-pipe';
import { ShortDescriptionPipe } from '../../pipes/short-description-pipe';

@Component({
  selector: 'app-episodes',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    RuntimeFormatPipe,
    ShortDescriptionPipe
  ],
  templateUrl: './episodes.html',
  styleUrl: './episodes.css'
})
export class Episodes implements OnInit {

  private route = inject(ActivatedRoute);
  private showService = inject(ShowService);

  episodes: Episode[] = [];
  filteredEpisodes: Episode[] = [];

  seasons: number[] = [];
  selectedSeason = '';

  showId = 0;

  loading = false;
  errorMessage = '';

  ngOnInit(): void {

    this.showId = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (!Number.isInteger(this.showId) || this.showId <= 0) {
      this.errorMessage = 'Invalid show ID.';
      return;
    }

    this.loadEpisodes();

  }

  // Fetch episodes
  loadEpisodes(): void {

    this.loading = true;
    this.errorMessage = '';

    this.showService.getEpisodesByShowId(this.showId)
      .subscribe({

        next: (data) => {

          this.episodes = data;
          this.filteredEpisodes = data;

          this.seasons = [
            ...new Set(data.map(episode => episode.season))
          ].sort((a, b) => a - b);

          this.loading = false;

        },

        error: () => {

          this.errorMessage =
            'Unable to load episodes. Please try again later.';

          this.loading = false;

        }

      });

  }

  // Filter by season
  filterBySeason(): void {

    if (!this.selectedSeason) {

      this.filteredEpisodes = this.episodes;

      return;

    }

    this.filteredEpisodes = this.episodes.filter(
      episode => episode.season === Number(this.selectedSeason)
    );

  }

}