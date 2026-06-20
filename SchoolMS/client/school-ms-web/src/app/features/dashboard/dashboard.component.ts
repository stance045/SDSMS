import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../core/models/api-response.model';

interface DashboardKpi {
  totalStudents: number;
  totalTeachers: number;
  totalClasses: number;
  todayAttendancePercent: number;
  totalFeeCollectedThisMonth: number;
  examsThisMonth: number;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, MatProgressSpinnerModule],
  template: `
    <div class="dashboard">
      <h2>Dashboard</h2>
      <div *ngIf="loading" class="loading"><mat-spinner></mat-spinner></div>
      <div *ngIf="!loading && kpi" class="kpi-grid">
        <mat-card class="kpi-card primary">
          <mat-icon>people</mat-icon>
          <div class="kpi-value">{{ kpi.totalStudents }}</div>
          <div class="kpi-label">Total Students</div>
        </mat-card>
        <mat-card class="kpi-card accent">
          <mat-icon>person</mat-icon>
          <div class="kpi-value">{{ kpi.totalTeachers }}</div>
          <div class="kpi-label">Total Teachers</div>
        </mat-card>
        <mat-card class="kpi-card success">
          <mat-icon>class</mat-icon>
          <div class="kpi-value">{{ kpi.totalClasses }}</div>
          <div class="kpi-label">Total Classes</div>
        </mat-card>
        <mat-card class="kpi-card warning">
          <mat-icon>check_circle</mat-icon>
          <div class="kpi-value">{{ kpi.todayAttendancePercent | number:'1.1-1' }}%</div>
          <div class="kpi-label">Today's Attendance</div>
        </mat-card>
        <mat-card class="kpi-card info">
          <mat-icon>payments</mat-icon>
          <div class="kpi-value">₹{{ kpi.totalFeeCollectedThisMonth | number:'1.0-0' }}</div>
          <div class="kpi-label">Fee Collected (Month)</div>
        </mat-card>
        <mat-card class="kpi-card purple">
          <mat-icon>assignment</mat-icon>
          <div class="kpi-value">{{ kpi.examsThisMonth }}</div>
          <div class="kpi-label">Exams This Month</div>
        </mat-card>
      </div>
    </div>
  `,
  styles: [`
    .dashboard h2 { font-size:24px; margin-bottom:24px; }
    .loading { display:flex; justify-content:center; padding:64px; }
    .kpi-grid { display:grid; grid-template-columns:repeat(auto-fill,minmax(200px,1fr)); gap:16px; }
    .kpi-card { padding:24px; text-align:center; color:#fff; }
    .kpi-card mat-icon { font-size:40px; width:40px; height:40px; margin-bottom:8px; }
    .kpi-value { font-size:32px; font-weight:700; }
    .kpi-label { font-size:14px; opacity:.85; margin-top:4px; }
    .primary { background:#3f51b5; }
    .accent { background:#e91e63; }
    .success { background:#4caf50; }
    .warning { background:#ff9800; }
    .info { background:#00bcd4; }
    .purple { background:#9c27b0; }
  `]
})
export class DashboardComponent implements OnInit {
  private http = inject(HttpClient);
  kpi: DashboardKpi | null = null;
  loading = true;

  ngOnInit(): void {
    this.http.get<ApiResponse<DashboardKpi>>(`${environment.apiUrl}/dashboard/kpi`).subscribe({
      next: res => { this.kpi = res.data; this.loading = false; },
      error: () => this.loading = false
    });
  }
}
