
export interface Movie {
  id: number;
  name: string;
  poster: string;
  language: string;
  genre: string;
  description: string;
  releaseDate: Date;
  duration: number;
  ticketPrice: number;
  discountPercentage: number;
  rating: number;
  availableSeats: number;
  status: 'Now Showing' | 'Coming Soon' | 'Housefull';
}