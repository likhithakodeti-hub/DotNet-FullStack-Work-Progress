
import { Directive, ElementRef, Input, OnChanges } from '@angular/core';

@Directive({
  selector: '[appTrendingMovie]',
  standalone: true
})
export class TrendingMovie implements OnChanges {

  @Input() appTrendingMovie: number = 0;

  constructor(private element: ElementRef) {}

  ngOnChanges() {
    if (this.appTrendingMovie >= 8.5) {
      this.element.nativeElement.style.border = '3px solid gold';
    } else {
      this.element.nativeElement.style.border = '1px solid #ddd';
    }
  }
}