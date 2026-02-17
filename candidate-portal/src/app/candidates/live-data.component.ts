import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, debounceTime, takeUntil } from 'rxjs';
import { format, subDays } from 'date-fns';
import { AuthService } from '../core/services/auth.service';
import { CandidateService } from '../core/services/candidate.service';
import {
  CandidateReport,
  LiveDataRequest,
  TestDropdown,
  Department,
  JobRole,
  CandidateStatus,
} from '../core/models/candidate.models';

@Component({
  selector: 'app-live-data',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './live-data.component.html',
  styleUrl: './live-data.component.scss',
})
export class LiveDataComponent implements OnInit, OnDestroy {
  // Data
  reports: CandidateReport[] = [];
  tests: TestDropdown[] = [];
  departments: Department[] = [];
  jobRoles: JobRole[] = [];
  statuses: CandidateStatus[] = [];

  // Filters
  testId = -1;
  appearedOn = 90;
  startDate = '';
  endDate = '';
  testStatus = 'Test Status (All)';
  candidateStatus = -1;
  timeFlag = -1;
  departmentId = -1;
  jobRoleId = -1;
  search = '';

  // Pagination
  currentPage = 0;
  pageSize = 50;
  totalRecords = 0;
  draw = 0;

  // Sorting
  sortColumn = '0'; // 0=date, 5=score
  sortDirection = 'desc';

  // UI state
  loading = false;
  showFilters = true;
  accountType = 1;
  isCompletionTimeFlagEnabled = 0;
  isWindowsViolationEnabled = 0;
  userName = '';

  private searchSubject = new Subject<string>();
  private destroy$ = new Subject<void>();

  constructor(
    private candidateService: CandidateService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    const userInfo = this.authService.getUserInfo();
    if (userInfo) {
      this.accountType = userInfo.accountType;
      this.isCompletionTimeFlagEnabled = userInfo.isCompletionTimeFlagEnabled;
      this.isWindowsViolationEnabled = userInfo.isWindowsViolationEnabled;
      this.userName = userInfo.userName;
    }

    this.calculateDateRange(90);
    this.loadTests();
    this.loadStatuses();

    if (this.accountType === 2) {
      this.loadDepartments();
      this.loadJobRoles();
    }

    this.searchSubject.pipe(debounceTime(300), takeUntil(this.destroy$)).subscribe(() => {
      this.currentPage = 0;
      this.loadReports();
    });

    this.loadReports();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadTests(): void {
    this.candidateService.getTests().subscribe({
      next: (tests) => (this.tests = tests),
    });
  }

  loadStatuses(): void {
    this.candidateService.getStatuses().subscribe({
      next: (statuses) => (this.statuses = statuses),
    });
  }

  loadDepartments(): void {
    this.candidateService.getDepartments().subscribe({
      next: (depts) => (this.departments = depts),
    });
  }

  loadJobRoles(): void {
    this.candidateService.getJobRoles().subscribe({
      next: (roles) => (this.jobRoles = roles),
    });
  }

  loadReports(): void {
    this.loading = true;
    this.draw++;

    const request: LiveDataRequest = {
      draw: this.draw,
      start: this.currentPage * this.pageSize,
      length: this.pageSize,
      testId: this.testId,
      order: this.sortColumn,
      orderDirction: this.sortDirection,
      startDate: this.startDate,
      endDate: this.endDate,
      candidateStatus: this.candidateStatus,
      departmentId: this.departmentId,
      jobRoleId: this.jobRoleId,
      timeFlag: this.timeFlag,
      testStatus: this.testStatus,
      search: this.search,
    };

    this.candidateService.getLiveData(request).subscribe({
      next: (response) => {
        this.reports = response.data;
        this.totalRecords = response.recordsTotal;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      },
    });
  }

  applyFilters(): void {
    this.currentPage = 0;
    this.loadReports();
  }

  clearFilters(): void {
    this.testId = -1;
    this.appearedOn = 90;
    this.testStatus = 'Test Status (All)';
    this.candidateStatus = -1;
    this.timeFlag = -1;
    this.departmentId = -1;
    this.jobRoleId = -1;
    this.search = '';
    this.calculateDateRange(90);
    this.currentPage = 0;
    this.loadReports();
  }

  onSearchChange(): void {
    this.searchSubject.next(this.search);
  }

  onSearchKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      this.currentPage = 0;
      this.loadReports();
    }
  }

  onSort(column: string): void {
    if (this.sortColumn === column) {
      this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
    } else {
      this.sortColumn = column;
      this.sortDirection = 'desc';
    }
    this.loadReports();
  }

  onPageChange(page: number): void {
    this.currentPage = page;
    this.loadReports();
  }

  onAppearedOnChange(): void {
    if (this.appearedOn !== -1) {
      this.calculateDateRange(this.appearedOn);
    }
  }

  toggleFilters(): void {
    this.showFilters = !this.showFilters;
  }

  logout(): void {
    this.authService.logout();
  }

  // Helpers
  calculateDateRange(days: number): void {
    const now = new Date();
    this.endDate = format(now, "yyyy-MM-dd'T'HH:mm:ss");
    this.startDate = format(subDays(now, days), "yyyy-MM-dd'T'HH:mm:ss");
  }

  get displayRangeStart(): number {
    return this.totalRecords === 0 ? 0 : this.currentPage * this.pageSize + 1;
  }

  get displayRangeEnd(): number {
    return Math.min((this.currentPage + 1) * this.pageSize, this.totalRecords);
  }

  get isLastPage(): boolean {
    return (this.currentPage + 1) * this.pageSize >= this.totalRecords;
  }

  get isFirstPage(): boolean {
    return this.currentPage === 0;
  }

  get appearedOnLabel(): string {
    switch (this.appearedOn) {
      case 7: return 'Last 7 days';
      case 30: return 'Last 30 days';
      case 90: return 'Last 90 days';
      default: return 'Custom range';
    }
  }

  getTestStatusClass(status: string): string {
    switch (status) {
      case 'Completed': return 'status-completed';
      case 'Test Left': return 'status-test-left';
      case 'Terminated': return 'status-terminated';
      case 'Suspended': return 'status-suspended';
      case 'In Progress': return 'status-in-progress';
      default: return '';
    }
  }

  formatDate(dateStr: string): { day: string; monthYear: string } {
    const d = new Date(dateStr);
    return {
      day: format(d, 'dd'),
      monthYear: format(d, 'MMM yyyy'),
    };
  }

  getTimeViolationColor(tv: number): string {
    if (tv <= 10) return '#33D288';
    if (tv <= 60) return '#FFA500';
    return '#FF5E7E';
  }
}
