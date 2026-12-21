
import { Directive, HostListener, ElementRef } from '@angular/core';
@Directive({
  selector: '[appMovieHighlight]',
  standalone: true
})
export class MovieHighlight {

  @HostListener('mouseenter')
  onMouseEnter() {
    this.element.nativeElement.style.backgroundColor = '#fff3cd';
  }

  @HostListener('mouseleave')
  onMouseLeave() {
    this.element.nativeElement.style.backgroundColor = 'white';
  }

  constructor(private element: ElementRef) {}
}