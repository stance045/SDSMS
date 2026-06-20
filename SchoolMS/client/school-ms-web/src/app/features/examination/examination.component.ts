import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-examination',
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
    MatPaginatorModule,
    MatChipsModule,
    MatTooltipModule
  ],
  template: `
    <mat-card>
      <mat-card-header>
        <mat-card-title>Examinations</mat-card-title>
        <span class="spacer"></span>
        <button mat-raised-button color="primary" (click)="openForm()">
          <mat-icon>add</mat-icon> Create Exam
        </button>
      </mat-card-header>
      <mat-card-content>
        <div *ngIf="loading" class="loading-row">Loading…</div>
        <div *ngIf="error" class="error-row">{{ error }}</div>
        <table mat-table [dataSource]="items" class="full-width" *ngIf="!loading">
          <ng-container matColumnDef="name">
            <th mat-header-cell *matHeaderCellDef>Exam Name</th>
            <td mat-cell *matCellDef="let r">{{ r.name }}</td>
          </ng-container>
          <ng-container matColumnDef="type">
            <th mat-header-cell *matHeaderCellDef>Type</th>
            <td mat-cell *matCellDef="let r">
              <mat-chip>{{ r.type }}</mat-chip>
            </td>
          </ng-container>
          <ng-container matColumnDef="className">
            <th mat-header-cell *matHeaderCellDef>Class</th>
            <td mat-cell *matCellDef="let r">{{ r.className }}</td>
          </ng-container>
          <ng-container matColumnDef="startDate">
            <th mat-header-cell *matHeaderCellDef>Start Date</th>
            <td mat-cell *matCellDef="let r">{{ r.startDate | date:'mediumDate' }}</td>
          </ng-container>
          <ng-container matColumnDef="endDate">
            <th mat-header-cell *matHeaderCellDef>End Date</th>
            <td mat-cell *matCellDef="let r">{{ r.endDate | date:'mediumDate' }}</td>
          </ng-container>
          <ng-container matColumnDef="isResultPublished">
            <th mat-header-cell *matHeaderCellDef>Result</th>
            <td mat-cell *matCellDef="let r">
              <mat-chip [color]="r.isResultPublished ? 'primary' : ''" [highlighted]="r.isResultPublished">
                {{ r.isResultPublished ? 'Published' : 'Pending' }}
              </mat-chip>
            </td>
          </ng-container>
          <ng-container matColumnDef="actions">
            <th mat-header-cell *matHeaderCellDef>Actions</th>
            <td mat-cell *matCellDef="let r">
              <button mat-icon-button (click)="openForm(r)" matTooltip="Edit">
                <mat-icon>edit</mat-icon>
              </button>
              <button mat-icon-button color="accent" (click)="viewResults(r)" matTooltip="View Results">
                <mat-icon>assessment</mat-icon>
              </button>
              <button mat-icon-button color="warn" (click)="delete(r.id)" matTooltip="Delete">
                <mat-icon>delete</mat-icon>
              </button>
            </td>
          </ng-container>
          <tr mat-header-row *matHeaderRowDef="cols"></tr>
          <tr mat-row *matRowDef="let r; columns: cols;"></tr>
          <tr class="mat-row" *matNoDataRow>
            <td class="mat-cell no-data-cell" [attr.colspan]="cols.length">No exams found.</td>
          </tr>
        </table>
        <mat-paginator
          [length]="total"
          [pageSize]="pageSize"
          [pageSizeOptions]="[10, 25, 50]"
          (page)="onPage($event)">
        </mat-paginator>
      </mat-card-content>
    </mat-card>

    <!-- Create/Edit Exam Form Overlay -->
    <div *ngIf="showForm" class="form-overlay" (click)="showForm = false">
      <mat-card class="form-card" (click)="$event.stopPropagation()">
        <mat-card-header>
          <mat-card-title>{{ editing?.id ? 'Edit' : 'Create' }} Exam</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <form [formGroup]="form" (ngSubmit)="save()">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Exam Name</mat-label>
              <input matInput formControlName="name" placeholder="e.g. Mid-Term Exam 2024">
              <mat-error *ngIf="form.get('name')?.hasError('required')">Name is required.</mat-error>
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Type</mat-label>
              <mat-select formControlName="type">
                <mat-option value="MidTerm">Mid Term</mat-option>
                <mat-option value="Final">Final</mat-option>
                <mat-option value="Unit">Unit Test</mat-option>
                <mat-option value="Quarterly">Quarterly</mat-option>
                <mat-option value="Annual">Annual</mat-option>
              </mat-select>
              <mat-error *ngIf="form.get('type')?.hasError('required')">Type is required.</mat-error>
            </mat-form-field>
            <div class="form-row">
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Academic Year ID</mat-label>
                <input matInput type="number" formControlName="academicYearId" placeholder="e.g. 1">
                <mat-error *ngIf="form.get('academicYearId')?.hasError('required')">Required.</mat-error>
              </mat-form-field>
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Class ID</mat-label>
                <input matInput type="number" formControlName="classId" placeholder="e.g. 1">
                <mat-error *ngIf="form.get('classId')?.hasError('required')">Required.</mat-error>
              </mat-form-field>
            </div>
            <div class="form-row">
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Start Date</mat-label>
                <input matInput type="date" formControlName="startDate">
                <mat-error *ngIf="form.get('startDate')?.hasError('required')">Required.</mat-error>
              </mat-form-field>
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>End Date</mat-label>
                <input matInput type="date" formControlName="endDate">
                <mat-error *ngIf="form.get('endDate')?.hasError('required')">Required.</mat-error>
              </mat-form-field>
            </div>
            <div class="form-actions">
              <button mat-button type="button" (click)="showForm = false">Cancel</button>
              <button mat-raised-button color="primary" type="submit" [disabled]="form.invalid || saving">
                {{ saving ? 'Saving…' : 'Save' }}
              </button>
            </div>
          </form>
        </mat-card-content>
      </mat-card>
    </div>

    <!-- Results Overlay -->
    <div *ngIf="showResults" class="form-overlay" (click)="showResults = false">
      <mat-card class="results-card" (click)="$event.stopPropagation()">
        <mat-card-header>
          <mat-card-title>Results — {{ selectedExam?.name }}</mat-card-title>
          <span class="spacer"></span>
          <button mat-icon-button (click)="showResults = false"><mat-icon>close</mat-icon></button>
        </mat-card-header>
        <mat-card-content>
          <div *ngIf="resultsLoading" class="loading-row">Loading results…</div>
          <div *ngIf="resultsError" class="error-row">{{ resultsError }}</div>
          <table mat-table [dataSource]="results" *ngIf="!resultsLoading && results.length > 0">
            <ng-container matColumnDef="studentName">
              <th mat-header-cell *matHeaderCellDef>Student</th>
              <td mat-cell *matCellDef="let r">{{ r.studentName }}</td>
            </ng-container>
            <ng-container matColumnDef="marksObtained">
              <th mat-header-cell *matHeaderCellDef>Marks</th>
              <td mat-cell *matCellDef="let r">{{ r.marksObtained }} / {{ r.totalMarks }}</td>
            </ng-container>
            <ng-container matColumnDef="percentage">
              <th mat-header-cell *matHeaderCellDef>%</th>
              <td mat-cell *matCellDef="let r">{{ r.percentage | number:'1.1-1' }}%</td>
            </ng-container>
            <ng-container matColumnDef="grade">
              <th mat-header-cell *matHeaderCellDef>Grade</th>
              <td mat-cell *matCellDef="let r">
                <mat-chip [color]="gradeColor(r.grade)" highlighted>{{ r.grade }}</mat-chip>
              </td>
            </ng-container>
            <tr mat-header-row *matHeaderRowDef="resultCols"></tr>
            <tr mat-row *matRowDef="let r; columns: resultCols;"></tr>
          </table>
          <div *ngIf="!resultsLoading && results.length === 0 && !resultsError" class="loading-row">
            No results published yet.
          </div>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    mat-card-header { display: flex; align-items: center; margin-bottom: 16px; }
    .spacer { flex: 1; }
    .full-width { width: 100%; margin-bottom: 12px; }
    .form-row { display: flex; gap: 12px; }
    .half-width { flex: 1; margin-bottom: 12px; }
    .form-overlay {
      position: fixed; top: 0; left: 0; right: 0; bottom: 0;
      background: rgba(0,0,0,.45); display: flex;
      align-items: center; justify-content: center; z-index: 1000;
    }
    .form-card { width: 560px; max-width: 95vw; padding: 8px 16px 16px; max-height: 90vh; overflow-y: auto; }
    .results-card { width: 680px; max-width: 95vw; padding: 8px 16px 16px; max-height: 80vh; overflow-y: auto; }
    .form-actions { display: flex; gap: 8px; justify-content: flex-end; margin-top: 8px; }
    .loading-row, .error-row { padding: 24px; text-align: center; color: rgba(0,0,0,.54); }
    .error-row { color: #f44336; }
    .no-data-cell { padding: 24px; text-align: center; color: rgba(0,0,0,.38); }
  `]
})
export class ExaminationComponent implements OnInit {
  private http = inject(HttpClient);
  private fb = inject(FormBuilder);

  items: any[] = [];
  cols = ['name', 'type', 'className', 'startDate', 'endDate', 'isResultPublished', 'actions'];
  total = 0;
  page = 1;
  pageSize = 10;
  showForm = false;
  editing: any = null;
  loading = false;
  saving = false;
  error = '';

  // Results
  showResults = false;
  selectedExam: any = null;
  results: any[] = [];
  resultCols = ['studentName', 'marksObtained', 'percentage', 'grade'];
  resultsLoading = false;
  resultsError = '';

  form = this.fb.group({
    name: ['', Validators.required],
    type: ['', Validators.required],
    academicYearId: [null as number | null, [Validators.required, Validators.min(1)]],
    classId: [null as number | null, [Validators.required, Validators.min(1)]],
    startDate: ['', Validators.required],
    endDate: ['', Validators.required]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.http.get<any>(`${environment.apiUrl}/exams?page=${this.page}&size=${this.pageSize}`).subscribe({
      next: r => {
        this.items = r.data?.items ?? r.items ?? [];
        this.total = r.data?.totalCount ?? r.totalCount ?? 0;
        this.loading = false;
      },
      error: () => { this.error = 'Failed to load exams.'; this.loading = false; }
    });
  }

  onPage(e: PageEvent): void {
    this.page = e.pageIndex + 1;
    this.pageSize = e.pageSize;
    this.load();
  }

  openForm(item?: any): void {
    this.editing = item ?? null;
    this.form.reset({
      name: item?.name ?? '',
      type: item?.type ?? '',
      academicYearId: item?.academicYearId ?? null,
      classId: item?.classId ?? null,
      startDate: item?.startDate?.slice(0, 10) ?? '',
      endDate: item?.endDate?.slice(0, 10) ?? ''
    });
    this.showForm = true;
  }

  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    const payload = this.form.value;
    const url = this.editing
      ? `${environment.apiUrl}/exams/${this.editing.id}`
      : `${environment.apiUrl}/exams`;
    const req = this.editing
      ? this.http.put<any>(url, payload)
      : this.http.post<any>(url, payload);
    req.subscribe({
      next: () => { this.saving = false; this.showForm = false; this.load(); },
      error: () => { this.saving = false; alert('Save failed. Please try again.'); }
    });
  }

  delete(id: number): void {
    if (!confirm('Delete this exam? This cannot be undone.')) return;
    this.http.delete(`${environment.apiUrl}/exams/${id}`).subscribe({
      next: () => this.load(),
      error: () => alert('Delete failed. The exam may have published results.')
    });
  }

  viewResults(exam: any): void {
    this.selectedExam = exam;
    this.results = [];
    this.resultsError = '';
    this.resultsLoading = true;
    this.showResults = true;
    this.http.get<any>(`${environment.apiUrl}/exams/${exam.id}/results`).subscribe({
      next: r => { this.results = r.data?.items ?? r.items ?? r.data ?? []; this.resultsLoading = false; },
      error: () => { this.resultsError = 'Failed to load results.'; this.resultsLoading = false; }
    });
  }

  gradeColor(grade: string): string {
    const map: Record<string, string> = { A: 'primary', B: 'accent', C: '', D: 'warn', F: 'warn' };
    return map[grade?.charAt(0).toUpperCase()] ?? '';
  }
}
