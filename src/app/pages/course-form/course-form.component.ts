import { Component,OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { GolfCourse, Region } from 'src/app/models/golf-course';
import { CourseService } from 'src/app/services/course.service';
import { ActivatedRoute, Router } from '@angular/router';
@Component({
  selector: 'app-course-form',
  templateUrl: './course-form.component.html',
  styleUrls: ['./course-form.component.scss']
})
export class CourseFormComponent implements OnInit{
  constructor (private courseService: CourseService, private router: Router, private route: ActivatedRoute){}
  form = new FormGroup({
    name:new FormControl('', {nonNullable:true, validators: [Validators.required, Validators.minLength(3)]}),
    city:new FormControl('', {nonNullable:true, validators:[Validators.required]}),
    region:new FormControl <Region>('North', {nonNullable:true}),
    holes:new FormControl(18, {nonNullable:true, validators: [Validators.required, Validators.min(1)]} ),
    par:new FormControl(72, {nonNullable:true, validators: [Validators.required, Validators.min(2)]}),
    address:new FormControl('', {nonNullable:true, validators:[Validators.required]}),
    lat:new FormControl <number|null> (null, [Validators.required, Validators.min(-90), Validators.max(90)]),
    lng:new FormControl <number|null> (null, [Validators.required, Validators.min(-180), Validators.max(180)]),

  })
  editId:number|null = null;
  rating = 0;
  notFound = false;
  save(): void {
    const raw = this.form.getRawValue();
    const course: Omit <GolfCourse, 'id'> = {
      ...raw,
      lat:raw.lat ?? 0,
      lng:raw.lng ?? 0,
      rating: this.rating,
    };
    if(this.editId){
      this.courseService.updateCourseById(this.editId, course).subscribe(() => {
        this.router.navigate(['/courses', this.editId])
      })

    }
    else{
      this.courseService.addCourse(course).subscribe(created =>{
        this.router.navigate(['/courses', created.id])
      })
    }
  }
  ngOnInit(): void{
    const id = this.route.snapshot.paramMap.get('id')
    if(id){
      this.editId = Number(id);
      this.courseService.getCourseById(this.editId).subscribe(
        {
          next: course =>{
            this.form.patchValue(course)
            this.rating = course.rating;
          },
          error:() => {
            this.notFound = true;
          }
        }
    )
    } 
  }

}
