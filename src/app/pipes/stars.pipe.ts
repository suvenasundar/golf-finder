import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'stars'
})
export class StarsPipe implements PipeTransform {

  transform(value: number): string {
    const full = Math.floor(value);
    return '★'.repeat(full) + '☆'.repeat(5 - full);
  }

}
