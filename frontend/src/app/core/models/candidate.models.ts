export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  userId: number;
  userName: string;
  email: string;
  customerId: number;
  accountType: number;
  isCompletionTimeFlagEnabled: number;
  isWindowsViolationEnabled: number;
  expiresAt: string;
}

export interface LiveDataRequest {
  draw: number;
  start: number;
  length: number;
  testId: number;
  order: string;
  orderDirction: string;
  startDate: string;
  endDate: string;
  candidateStatus: number;
  departmentId: number;
  jobRoleId: number;
  timeFlag: number;
  testStatus: string;
  search: string;
}

export interface LiveDataResponse {
  draw: number;
  recordsTotal: number;
  recordsFiltered: number;
  data: CandidateReport[];
  error: string;
}

export interface CandidateReport {
  testId: number;
  testInvitationId: number;
  candidateStatusId: number;
  testName: string;
  fullName: string;
  emailId: string;
  departmentId: number;
  jobRoleId: number;
  candidateScore: number;
  testScore: number;
  score: string;
  percentage: number;
  resultStatus: string;
  reportStatus: string;
  cutOff: number;
  isRead: number;
  wv: number;
  tv: number;
  finisherFlag: number;
  timeTaken: number;
  isReattemptAllowed: number;
  proctoringImages: number;
  violatedProctoringImages: number;
  appearedOn: string;
  appearedOnString: string;
  testStatus: string;
  performanceCategories: PerformanceCategory | null;
  evaluateReportManually: number;
  reportReviewStatus: number;
  imageProctoring: number;
  videoProctoring: number;
  imageProctoringColorFlag: string;
  earlyFinishTime: number | null;
  lateFinishTime: number | null;
}

export interface PerformanceCategory {
  name: string;
  color: string;
  minpercentage: number;
  maxpercentage: number;
}

export interface TestDropdown {
  testId: number;
  testName: string;
  isSharedTest: number;
}

export interface Department {
  departmentId: number;
  departmentName: string;
}

export interface JobRole {
  jobRoleId: number;
  jobRoleName: string;
}

export interface CandidateStatus {
  candidateStatusId: number;
  candidateStatus: string;
}
