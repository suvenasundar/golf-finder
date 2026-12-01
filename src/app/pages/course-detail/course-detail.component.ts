
import { Component } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { catchError, switchMap, of, Observable, tap } from 'rxjs';
import { GolfCourse } from 'src/app/models/golf-course';
import { CourseService } from 'src/app/services/course.service';

@Component({
  selector: 'app-course-detail',
  templateUrl: './course-detail.component.html',
  styleUrls: ['./course-detail.component.scss'],
})
export class CourseDetailComponent {
  course$: Observable<GolfCourse | undefined>;  
  loading = true;
  notFound = false;

  constructor(private route: ActivatedRoute, private courseService: CourseService, private router: Router) {
    this.course$ = this.route.paramMap.pipe(
      switchMap(params => {
        const id = Number(params.get('id'));
        this.loading = true;
        this.notFound = false;

        return this.courseService.getCourseById(id).pipe(
          catchError(() => {
            this.notFound = true;
            return of(undefined);
          }),
          tap(() => this.loading = false)
        );
      })
    );
  }

  deleteCourse(course: GolfCourse): void{
    if(!confirm(`Delete ${course.name}?`)){
      return
    }
    this.courseService.deleteCourseById(course.id).subscribe(()=>{
      this.router.navigate(['/courses'])
    })
  }

  mapUrl(course: GolfCourse): string{
    return 'https://www.google.com/maps/search/?api=1&query=' + course.lat+ ',' + course.lng;
  }
}