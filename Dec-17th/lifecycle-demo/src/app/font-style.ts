import { Directive, input, signal } from '@angular/core';

@Directive({
  selector: '[appFontStyle]',
  host: {
    '(mouseenter)': 'isHovered.set(true)',
    '(mouseleave)': 'isHovered.set(false)',
    '[style.fontSize]': 'isHovered() ? appFontStyle() : null'
  }
})
export class FontStyle {
  
  appFontStyle = input('200px');
  isHovered = signal(false);

}

