import { TestBed } from '@angular/core/testing';
import { RatingStatusPipe } from './rating-status-pipe';

describe('RatingStatusPipe', () => {
  let pipe: RatingStatusPipe;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [RatingStatusPipe]
    });

    pipe = TestBed.inject(RatingStatusPipe);
  });

  it('should be created', () => {
    expect(pipe).toBeTruthy();
  });
});