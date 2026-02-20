import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  LiveDataRequest,
  LiveDataResponse,
  TestDropdown,
  Department,
  JobRole,
  CandidateStatus,
} from '../models/candidate.models';

@Injectable({ providedIn: 'root' })
export class CandidateService {
  constructor(private http: HttpClient) {}

  getLiveData(request: LiveDataRequest): Observable<LiveDataResponse> {
    return this.http.post<LiveDataResponse>('/api/candidates/live-data', request);
  }

  getTests(): Observable<TestDropdown[]> {
    return this.http.get<TestDropdown[]>('/api/candidates/tests');
  }

  getDepartments(): Observable<Department[]> {
    return this.http.get<Department[]>('/api/candidates/departments');
  }

  getJobRoles(): Observable<JobRole[]> {
    return this.http.get<JobRole[]>('/api/candidates/job-roles');
  }

  getStatuses(): Observable<CandidateStatus[]> {
    return this.http.get<CandidateStatus[]>('/api/candidates/statuses');
  }
}
