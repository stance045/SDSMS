import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { environment } from '../../../environments/environment';

interface AttendanceRecord {
  studentId: number;
  studentName: string;
  admissionNo: string;
  status: 'Present' | 'Absent' | 'Late' | 'Leave';
}

@Component({
  selector: 'app-attendance',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatChipsModule
  ],
  template: `
    <mat-card class="filter-card">
      <mat-card-header>
        <mat-card-title>Attendance</mat-card-title>
      </mat-card-header>
      <mat-card-content>
        <form [formGroup]="filterForm" (ngSubmit)="loadAttendance()" class="filter-row">
          <mat-form-field appearance="outline">
            <mat-label>Class ID</mat-label>
            <input matInput type="number" formControlName="classId" placeholder="e.g. 1">
            <mat-error *ngIf="filterForm.get('classId')?.hasError('required')">Required.</mat-error>
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Section ID</mat-label>
            <input matInput type="number" formControlName="sectionId" placeholder="e.g. 1">
            <mat-error *ngIf="filterForm.get('sectionId')?.hasError('required')">Required.</mat-error>
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Date</mat-label>
            <input matInput type="date" formControlName="date">
            <mat-error *ngIf="filterForm.get('date')?.hasError('required')">Required.</mat-error>
          </mat-form-field>
          <button mat-raised-button color="primary" type="submit" [disabled]="filterForm.invalid || loading">
            <mat-icon>search</mat-icon> Load
          </button>
        </form>
      </mat-card-content>
    </mat-card>

    <mat-card *ngIf="records.length > 0" class="attendance-card">
      <mat-card-header>
        <mat-card-title>Student Attendance</mat-card-title>
        <span class="spacer"></span>
        <div class="legend">
          <mat-chip color="primary" highlighted>Present</mat-chip>
          <mat-chip color="warn" highlighted>Absent</mat-chip>
          <mat-chip color="accent" highlighted>Late</mat-chip>
          <mat-chip>Leave</mat-chip>
        </div>
      </mat-card-header>
      <mat-card-content>
        <div *ngIf="loading" class="loading-row">Loading…</div>
        <div *ngIf="error" class="error-row">{{ error }}</div>

        <table mat-table [dataSource]="records" class="full-width" *ngIf="!loading">
          <ng-container matColumnDef="admissionNo">
            <th mat-header-cell *matHeaderCellDef>Adm. No</th>
            <td mat-cell *matCellDef="let r"><code>{{ r.admissionNo }}</code></td>
          </ng-container>
          <ng-container matColumnDef="studentName">
            <th mat-header-cell *matHeaderCellDef>Student Name</th>
            <td mat-cell *matCellDef="let r">{{ r.studentName }}</td>
          </ng-container>
          <ng-container matColumnDef="status">
            <th mat-header-cell *matHeaderCellDef>Status</th>
            <td mat-cell *matCellDef="let r">
              <mat-select [(value)]="r.status" class="status-select" [ngClass]="statusClass(r.status)">
                <mat-option value="Present">Present</mat-option>
                <mat-option value="Absent">Absent</mat-option>
                <mat-option value="Late">Late</mat-option>
                <mat-option value="Leave">Leave</mat-option>
              </mat-select>
            </td>
          </ng-container>
          <tr mat-header-row *matHeaderRowDef="cols"></tr>
          <tr mat-row *matRowDef="let r; columns: cols;"></tr>
        </table>

        <div class="bulk-actions">
          <div class="quick-mark">
            <span class="quick-label">Mark all:</span>
            <button mat-stroked-button (click)="markAll('Present')">Present</button>
            <button mat-stroked-button color="warn" (click)="markAll('Absent')">Absent</button>
          </div>
          <button mat-raised-button color="primary" (click)="submitAttendance()" [disabled]="submitting">
            <mat-icon>save</mat-icon> {{ submitting ? 'Saving…' : 'Save Attendance' }}
          </button>
        </div>
      </mat-card-content>
    </mat-card>

    <div *ngIf="!loading && records.length === 0 && searched" class="empty-state">
      <mat-icon>event_busy</mat-icon>
      <p>No students found for the selected class and date.</p>
    </div>
  `,
  styles: [`
    .filter-card { margin-bottom: 16px; }
    .filter-row { display: flex; gap: 12px; align-items: flex-start; flex-wrap: wrap; }
    .filter-row mat-form-field { flex: 1; min-width: 140px; }
    .filter-row button { margin-top: 4px; height: 56px; }
    mat-card-header { display: flex; align-items: center; margin-bottom: 16px; }
    .spacer { flex: 1; }
    .legend { display: flex; gap: 8px; flex-wrap: wrap; }
    .full-width { width: 100%; }
    .bulk-actions {
      display: flex; align-items: center; justify-content: space-between;
      margin-top: 20px; padding-top: 16px; border-top: 1px solid rgba(0,0,0,.12);
    }
    .quick-mark { display: flex; align-items: center; gap: 8px; }
    .quick-label { font-size: 14px; color: rgba(0,0,0,.6); }
    .loading-row, .error-row { padding: 24px; text-align: center; color: rgba(0,0,0,.54); }
    .error-row { color: #f44336; }
    .status-select { min-width: 110px; }
    .status-Present { color: #388e3c; }
    .status-Absent { color: #d32f2f; }
    .status-Late { color: #f57c00; }
    .status-Leave { color: rgba(0,0,0,.6); }
    .empty-state { text-align: center; padding: 48px; color: rgba(0,0,0,.38); }
    .empty-state mat-icon { font-size: 48px; height: 48px; width: 48px; }
    .attendance-card { margin-top: 16px; }
    code { background: rgba(0,0,0,.06); padding: 2px 6px; border-radius: 4px; font-size: 0.85em; }
  `]
})
export class AttendanceComponent {
  private http = inject(HttpClient);
  private fb = inject(FormBuilder);

  records: AttendanceRecord[] = [];
  cols = ['admissionNo', 'studentName', 'status'];
  loading = false;
  submitting = false;
  error = '';
  searched = false;

  filterForm = this.fb.group({
    classId: [null as number | null, [Validators.required, Validators.min(1)]],
    sectionId: [null as number | null, [Validators.required, Validators.min(1)]],
    date: [new Date().toISOString().slice(0, 10), Validators.required]
  });

  loadAttendance(): void {
    if (this.filterForm.invalid) { this.filterForm.markAllAsTouched(); return; }
    const { classId, sectionId, date } = this.filterForm.value;
    this.loading = true;
    this.error = '';
    this.searched = true;
    this.http.get<any>(`${environment.apiUrl}/attendance/class?classId=${classId}&sectionId=${sectionId}&date=${date}`).subscribe({
      next: r => {
        const raw: any[] = r.data?.items ?? r.data ?? r.items ?? r ?? [];
        this.records = raw.map((s: any) => ({
          studentId: s.studentId ?? s.id,
          studentName: s.studentName ?? s.fullName ?? `${s.firstName ?? ''} ${s.lastName ?? ''}`.trim(),
          admissionNo: s.admissionNo ?? '',
          status: s.status ?? 'Present'
        }));
        this.loading = false;
      },
      error: () => { this.error = 'Failed to load attendance.'; this.loading = false; }
    });
  }

  markAll(status: AttendanceRecord['status']): void {
    this.records = this.records.map(r => ({ ...r, status }));
  }

  statusClass(status: string): string {
    return `status-${status}`;
  }

  submitAttendance(): void {
    const { classId, sectionId, date } = this.filterForm.value;
    const payload = {
      classId,
      sectionId,
      date,
      attendanceRecords: this.records.map(r => ({
        studentId: r.studentId,
        status: r.status
      }))
    };
    this.submitting = true;
    this.http.post<any>(`${environment.apiUrl}/attendance/bulk-mark`, payload).subscribe({
      next: () => { this.submitting = false; alert('Attendance saved successfully.'); },
      error: () => { this.submitting = false; alert('Failed to save attendance. Please try again.'); }
    });
  }
}
