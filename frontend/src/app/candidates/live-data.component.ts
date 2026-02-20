import { Component, OnInit, OnDestroy, HostListener, ElementRef } from '@angular/core';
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
  sortColumn = '0';
  sortDirection = 'desc';

  // UI
  loading = false;
  showFilters = true;
  accountType = 1;
  isCompletionTimeFlagEnabled = 0;
  isWindowsViolationEnabled = 0;
  userName = '';
  userInitials = '';
  showProfileMenu = false;

  // Status name cache
  statusMap: Record<number, string> = {};
  deptMap: Record<number, string> = {};
  jobRoleMap: Record<number, string> = {};

  private searchSubject = new Subject<string>();
  private destroy$ = new Subject<void>();

  constructor(
    private candidateService: CandidateService,
    private authService: AuthService,
    private elementRef: ElementRef
  ) {}

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (this.showProfileMenu) {
      const avatarWrap = this.elementRef.nativeElement.querySelector('.avatar-wrap');
      if (avatarWrap && !avatarWrap.contains(event.target as Node)) {
        this.showProfileMenu = false;
      }
    }
  }

  ngOnInit(): void {
    const userInfo = this.authService.getUserInfo();
    if (userInfo) {
      this.accountType = userInfo.accountType;
      this.isCompletionTimeFlagEnabled = userInfo.isCompletionTimeFlagEnabled;
      this.isWindowsViolationEnabled = userInfo.isWindowsViolationEnabled;
      this.userName = userInfo.userName;
      this.userInitials = this.userName
        .split(' ')
        .map((n) => n[0])
        .join('')
        .toUpperCase()
        .substring(0, 2);
    }

    this.calculateDateRange(90);
    this.loadTests();
    this.loadStatuses();

    if (this.accountType === 2) {
      this.loadDepartments();
      this.loadJobRoles();
    }

    this.searchSubject
      .pipe(debounceTime(300), takeUntil(this.destroy$))
      .subscribe(() => {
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
      next: (statuses) => {
        this.statuses = statuses;
        statuses.forEach((s) => (this.statusMap[s.candidateStatusId] = s.candidateStatus));
      },
    });
  }

  loadDepartments(): void {
    this.candidateService.getDepartments().subscribe({
      next: (depts) => {
        this.departments = depts;
        depts.forEach(d => (this.deptMap[d.departmentId] = d.departmentName));
      },
    });
  }

  loadJobRoles(): void {
    this.candidateService.getJobRoles().subscribe({
      next: (roles) => {
        this.jobRoles = roles;
        roles.forEach(r => (this.jobRoleMap[r.jobRoleId] = r.jobRoleName));
      },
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

  onPageChange(delta: number): void {
    this.currentPage += delta;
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

  getAppearedOnLabel(): string {
    if (this.appearedOn === 7) return 'Last 7 days';
    if (this.appearedOn === 30) return 'Last 30 days';
    if (this.appearedOn === 90) return 'Last 90 days';
    return 'Custom range';
  }

  getTestStatusClass(status: string): string {
    switch (status) {
      case 'Completed': return 'ts-completed';
      case 'Test Left': return 'ts-test-left';
      case 'Terminated': return 'ts-terminated';
      case 'Suspended': return 'ts-suspended';
      case 'In Progress': return 'ts-in-progress';
      default: return '';
    }
  }

  formatDateLine1(dateStr: string): string {
    return format(new Date(dateStr), 'dd-MMM-yyyy');
  }

  formatDateLine2(dateStr: string): string {
    return format(new Date(dateStr), 'hh:mm a');
  }

  getStatusName(id: number): string {
    return this.statusMap[id] || 'Not Assigned';
  }

  getDeptName(id: number): string {
    return this.deptMap[id] || '—';
  }

  getJobRoleName(id: number): string {
    return this.jobRoleMap[id] || '—';
  }

  hasReport(r: CandidateReport): boolean {
    return r.testStatus === 'Completed' || r.testStatus === 'Test Left' || r.testStatus === 'Terminated';
  }

  hasAnyFlag(r: CandidateReport): boolean {
    return r.wv > 0 || (r.violatedProctoringImages > 0 && r.imageProctoring === 1) ||
           r.isReattemptAllowed > 0 || (r.finisherFlag === 0 || r.finisherFlag === 1);
  }
}
