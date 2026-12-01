import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { CourseFormComponent } from './course-form.component';

describe('CourseFormComponent', () => {
  let component: CourseFormComponent;
  let fixture: ComponentFixture<CourseFormComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [CourseFormComponent],
      imports: [HttpClientTestingModule, RouterTestingModule, ReactiveFormsModule],
    });
    fixture = TestBed.createComponent(CourseFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('starts in add mode with an invalid form', () => {
    expect(component.editId).toBeNull();
    expect(component.form.invalid).toBeTrue();
    expect(fixture.nativeElement.textContent).toContain('Add a course');
  });

  it('flags a name shorter than 3 characters', () => {
    component.form.controls.name.setValue('Pi');
    expect(component.form.controls.name.hasError('minlength')).toBeTrue();
  });

  it('becomes valid when every field is filled correctly', () => {
    component.form.setValue({
      name: 'Pine Valley', city: 'Riverside', region: 'West', holes: 18, par: 72,
      address: '1 Valley Road', lat: 36.5, lng: -121.9,
    });
    expect(component.form.valid).toBeTrue();
  });

  it('rejects a latitude above 90', () => {
    component.form.controls.lat.setValue(95);
    expect(component.form.controls.lat.hasError('max')).toBeTrue();
  });
});
