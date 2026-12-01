import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { CourseListComponent } from './course-list.component';
import { CourseCardComponent } from '../../components/course-card/course-card.component';
import { RegionChipComponent } from '../../components/region-chip/region-chip.component';
import { StarsPipe } from '../../pipes/stars.pipe';
import { GolfCourse } from '../../models/golf-course';
import { environment } from '../../../environments/environment';

describe('CourseListComponent', () => {
  let component: CourseListComponent;
  let fixture: ComponentFixture<CourseListComponent>;
  let http: HttpTestingController;

  const courses: GolfCourse[] = [
    { id: 1, name: 'Lakeview Golf Club', city: 'Northfield', region: 'North', holes: 18, par: 72, rating: 4.6, address: '12 Lakeview Road', lat: 44.9, lng: -93.2 },
    { id: 3, name: 'Sunrise Links', city: 'Eastport', region: 'East', holes: 18, par: 71, rating: 4.4, address: '88 Sunrise Avenue', lat: 40.7, lng: -73.9 },
  ];

  function rows(): number {
    return fixture.nativeElement.querySelectorAll('app-course-card').length;
  }

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [CourseListComponent, CourseCardComponent, RegionChipComponent, StarsPipe],
      imports: [HttpClientTestingModule, RouterTestingModule],
    });
    fixture = TestBed.createComponent(CourseListComponent);
    component = fixture.componentInstance;
    http = TestBed.inject(HttpTestingController);

    fixture.detectChanges();
    http.expectOne(environment.apiUrl).flush(courses);
    fixture.detectChanges();
  });

  afterEach(() => {
    http.verify();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('shows one row per course', () => {
    expect(rows()).toBe(2);
  });

  it('filters by region', () => {
    component.selectedRegion = 'East';
    fixture.detectChanges();
    expect(rows()).toBe(1);
    expect(fixture.nativeElement.textContent).toContain('Sunrise Links');
  });

  it('shows the empty state when nothing matches', () => {
    component.searchText = 'zzz';
    fixture.detectChanges();
    expect(rows()).toBe(0);
    expect(fixture.nativeElement.textContent).toContain('No courses match your search');
  });
});
