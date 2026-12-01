import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { CourseCardComponent } from './course-card.component';
import { StarsPipe } from '../../pipes/stars.pipe';
import { GolfCourse } from '../../models/golf-course';

describe('CourseCardComponent', () => {
  let component: CourseCardComponent;
  let fixture: ComponentFixture<CourseCardComponent>;

  const course: GolfCourse = {
    id: 3, name: 'Sunrise Links', city: 'Eastport', region: 'East',
    holes: 18, par: 71, rating: 4.4, address: '88 Sunrise Avenue', lat: 40.7, lng: -73.9,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [CourseCardComponent, StarsPipe],
      imports: [RouterTestingModule],
    });
    fixture = TestBed.createComponent(CourseCardComponent);
    component = fixture.componentInstance;
    component.course = course;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('shows the course name', () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.textContent).toContain('Sunrise Links');
  });

  it('links to the course detail page', () => {
    const link: HTMLAnchorElement = fixture.nativeElement.querySelector('a');
    expect(link.getAttribute('href')).toBe('/courses/3');
  });
});
