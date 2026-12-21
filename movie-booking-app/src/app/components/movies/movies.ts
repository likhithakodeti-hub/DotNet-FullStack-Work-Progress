
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MovieCard } from '../movie-card/movie-card';
import {Movie} from '../../models/movie.model';

@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MovieCard
  ],
  templateUrl: './movies.html',
  styleUrl: './movies.css'
})
export class Movies {

  selectedLanguage: string = 'All';

  selectedStatus: string = 'All';

  selectedMovie: Movie | null = null;

  languages: string[] = [
    'All',
    'Telugu',
    'Hindi',
    'English',
    'Tamil'
  ];

  statuses: string[] = [
    'All',
    'Now Showing',
    'Coming Soon',
    'Housefull'
  ];

  movies: Movie[] = [

    {
      id: 1,
      name: 'Pushpa 2',
      poster: 'https://placehold.co/400x600/8b4513/ffffff?text=Pushpa+2',
      language: 'Telugu',
      genre: 'Action Drama',
      description: 'Pushpa continues his journey through the world of red sandalwood smuggling and faces new challenges.',
      releaseDate: new Date(2026, 10, 15),
      duration: 200,
      ticketPrice: 250,
      discountPercentage: 0.10,
      rating: 8.8,
      availableSeats: 45,
      status: 'Now Showing'
    },

    {
      id: 2,
      name: 'RRR',
      poster: 'https://placehold.co/400x600/654321/ffffff?text=RRR',
      language: 'Telugu',
      genre: 'Action Adventure',
      description: 'A fictional story about two legendary revolutionaries and their friendship during British rule.',
      releaseDate: new Date(2026, 8, 20),
      duration: 187,
      ticketPrice: 200,
      discountPercentage: 0.15,
      rating: 9.0,
      availableSeats: 30,
      status: 'Now Showing'
    },

    {
      id: 3,
      name: 'Jawan',
      poster: 'https://placehold.co/400x600/333333/ffffff?text=Jawan',
      language: 'Hindi',
      genre: 'Action Thriller',
      description: 'A man driven by a personal vendetta fights against injustice and corruption.',
      releaseDate: new Date(2026, 9, 12),
      duration: 169,
      ticketPrice: 220,
      discountPercentage: 0.05,
      rating: 7.5,
      availableSeats: 20,
      status: 'Now Showing'
    },

    {
      id: 4,
      name: 'Inception',
      poster: 'https://placehold.co/400x600/222244/ffffff?text=Inception',
      language: 'English',
      genre: 'Sci Fi Thriller',
      description: 'A skilled thief enters the dreams of others to steal information and attempts an impossible mission.',
      releaseDate: new Date(2026, 7, 10),
      duration: 148,
      ticketPrice: 300,
      discountPercentage: 0.20,
      rating: 9.2,
      availableSeats: 0,
      status: 'Housefull'
    },

    {
      id: 5,
      name: 'Leo',
      poster: 'https://placehold.co/400x600/444444/ffffff?text=Leo',
      language: 'Tamil',
      genre: 'Action Crime',
      description: 'A quiet cafe owner finds his peaceful life disturbed by people from his mysterious past.',
      releaseDate: new Date(2026, 11, 5),
      duration: 164,
      ticketPrice: 180,
      discountPercentage: 0.10,
      rating: 8.2,
      availableSeats: 55,
      status: 'Now Showing'
    },

    {
      id: 6,
      name: 'Dune Part Three',
      poster: 'https://placehold.co/400x600/996633/ffffff?text=Dune+Part+Three',
      language: 'English',
      genre: 'Science Fiction',
      description: 'A new chapter in the epic science fiction universe of Arrakis and its powerful characters.',
      releaseDate: new Date(2027, 5, 10),
      duration: 165,
      ticketPrice: 350,
      discountPercentage: 0.05,
      rating: 8.7,
      availableSeats: 100,
      status: 'Coming Soon'
    },

    {
      id: 7,
      name: 'Devara',
      poster: 'https://placehold.co/400x600/003344/ffffff?text=Devara',
      language: 'Telugu',
      genre: 'Action Drama',
      description: 'A powerful story about courage, fear and a coastal community protecting its people.',
      releaseDate: new Date(2027, 2, 15),
      duration: 175,
      ticketPrice: 240,
      discountPercentage: 0.10,
      rating: 4.5,
      availableSeats: 80,
      status: 'Coming Soon'
    },

    {
      id: 8,
      name: '3 Idiots',
      poster: 'https://placehold.co/400x600/335533/ffffff?text=3+Idiots',
      language: 'Hindi',
      genre: 'Comedy Drama',
      description: 'Three engineering students discover friendship, passion and the importance of learning.',
      releaseDate: new Date(2026, 6, 18),
      duration: 170,
      ticketPrice: 150,
      discountPercentage: 0.25,
      rating: 8.5,
      availableSeats: 12,
      status: 'Now Showing'
    }

  ];
  
  

  // Filter movies based on language and status

  get filteredMovies(): Movie[] {

    return this.movies.filter(movie => {

      const languageMatch =
        this.selectedLanguage === 'All' ||
        movie.language === this.selectedLanguage;

      const statusMatch =
        this.selectedStatus === 'All' ||
        movie.status === this.selectedStatus;

      return languageMatch && statusMatch;

    });

  }

  // Book a movie ticket

  bookTicket(movie: Movie): void {

    if (movie.availableSeats > 0 &&
        movie.status === 'Now Showing') {

      movie.availableSeats--;

      if (movie.availableSeats === 0) {
        movie.status = 'Housefull';
      }

      alert('Ticket booked successfully for ' + movie.name);

    }

  }

}