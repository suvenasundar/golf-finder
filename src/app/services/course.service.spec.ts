import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { CourseService } from './course.service';
import { GolfCourse } from '../models/golf-course';
import { environment } from '../../environments/environment';

describe('CourseService', () => {
  let service: CourseService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
    });
    service = TestBed.inject(CourseService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('gets one course by id', () => {
    const fake = { id: 3, name: 'Sunrise Links' } as GolfCourse;
    let result: GolfCourse | undefined;

    service.getCourseById(3).subscribe(course => result = course);

    const req = http.expectOne(`${environment.apiUrl}/3`);
    expect(req.request.method).toBe('GET');
    req.flush(fake);

    expect(result).toEqual(fake);
  });

  it('deletes a course by id', () => {
    service.deleteCourseById(3).subscribe();

    const req = http.expectOne(`${environment.apiUrl}/3`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });
});
