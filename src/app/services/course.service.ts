import { Injectable } from '@angular/core';
import { GolfCourse } from '../models/golf-course';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class CourseService {
  private apiUrl = environment.apiUrl;
  constructor(private http: HttpClient) {}

  getCourses(): Observable <GolfCourse[]>{
    return this.http.get<GolfCourse[]>(this.apiUrl)
  }
  getCourseById(id: number): Observable <GolfCourse>{
   return this.http.get<GolfCourse>(`${this.apiUrl}/${id}`)
  }
  addCourse(course:Omit <GolfCourse, 'id'>): Observable <GolfCourse>{
    return this.http.post<GolfCourse>(this.apiUrl, course )
  }
  deleteCourseById(id: number):Observable <void>{
    return this.http.delete<void>(`${this.apiUrl}/${id}`)
  }
  updateCourseById(id:number, course:Omit <GolfCourse, 'id'>):Observable <GolfCourse>{
    return this.http.put<GolfCourse>(`${this.apiUrl}/${id}`,course)
  }
  
}
