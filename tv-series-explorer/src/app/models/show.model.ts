
export interface Show {
  id: number;
  name: string;
  language: string | null;
  genres: string[];
  rating: {
    average: number | null;
  };
  runtime: number | null;
  status: string | null;
  premiered: string | null;
  officialSite: string | null;
  summary: string | null;
  image: {
    medium: string;
    original: string;
  } | null;
}

export interface SearchResult {
  score: number;
  show: Show;
}