import { Pipe, PipeTransform } from '@angular/core';
import { Bug } from '../models/bug.model';

@Pipe({
  name: 'countByStatus',
  standalone: false
})
export class CountByStatusPipe implements PipeTransform {
  transform(bugs: Bug[], status: string): number {
    if (!bugs) return 0;
    return bugs.filter(b => b.status === status).length;
  }
}
