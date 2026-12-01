import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { ActivatedRoute, convertToParamMap } from '@angular/router';
import { of } from 'rxjs';
import { CourseDetailComponent } from './course-detail.component';
import { StarsPipe } from '../../pipes/stars.pipe';
import { GolfCourse } from '../../models/golf-course';
import { environment } from '../../../environments/environment';

describe('CourseDetailComponent', () => {
  let component: CourseDetailComponent;
  let fixture: ComponentFixture<CourseDetailComponent>;
  let http: HttpTestingController;

  const course: GolfCourse = {
    id: 3, name: 'Sunrise Links', city: 'Eastport', region: 'East',
    holes: 18, par: 71, rating: 4.4, address: '88 Sunrise Avenue', lat: 40.7, lng: -73.9,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [CourseDetailComponent, StarsPipe],
      imports: [HttpClientTestingModule, RouterTestingModule],
      providers: [
        { provide: ActivatedRoute, useValue: { paramMap: of(convertToParamMap({ id: '3' })) } },
      ],
    });
    fixture = TestBed.createComponent(CourseDetailComponent);
    component = fixture.componentInstance;
    http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
  });

  afterEach(() => {
    http.verify();
  });

  it('should create', () => {
    http.expectOne(`${environment.apiUrl}/3`).flush(course);
    expect(component).toBeTruthy();
  });

  it('shows loading until the course arrives', () => {
    expect(fixture.nativeElement.textContent).toContain('Loading');
    http.expectOne(`${environment.apiUrl}/3`).flush(course);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).not.toContain('Loading');
  });

  it('shows the course from the route id', () => {
    http.expectOne(`${environment.apiUrl}/3`).flush(course);
    fixture.detectChanges();
    const text = fixture.nativeElement.textContent;
    expect(text).toContain('Sunrise Links');
    expect(text).toContain('88 Sunrise Avenue');
  });

  it('shows not found when the server answers 404', () => {
    http.expectOne(`${environment.apiUrl}/3`).flush({}, { status: 404, statusText: 'Not Found' });
    fixture.detectChanges();
    expect(component.notFound).toBeTrue();
    expect(fixture.nativeElement.textContent).toContain('Course not found');
  });
});
