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
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatChipsModule } from '@angular/material/chips';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-teachers',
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
    MatChipsModule
  ],
  template: `
    <mat-card>
      <mat-card-header>
        <mat-card-title>Teachers</mat-card-title>
        <span class="spacer"></span>
        <mat-form-field appearance="outline" class="search-field">
          <mat-label>Search</mat-label>
          <input matInput [formControl]="searchCtrl" placeholder="Name, code, email…">
          <mat-icon matSuffix>search</mat-icon>
        </mat-form-field>
        <button mat-raised-button color="primary" (click)="openForm()">
          <mat-icon>add</mat-icon> Add Teacher
        </button>
      </mat-card-header>
      <mat-card-content>
        <div *ngIf="loading" class="loading-row">Loading…</div>
        <div *ngIf="error" class="error-row">{{ error }}</div>
        <table mat-table [dataSource]="items" class="full-width" *ngIf="!loading">
          <ng-container matColumnDef="employeeCode">
            <th mat-header-cell *matHeaderCellDef>Emp. Code</th>
            <td mat-cell *matCellDef="let r"><code>{{ r.employeeCode }}</code></td>
          </ng-container>
          <ng-container matColumnDef="fullName">
            <th mat-header-cell *matHeaderCellDef>Full Name</th>
            <td mat-cell *matCellDef="let r">{{ r.fullName }}</td>
          </ng-container>
          <ng-container matColumnDef="email">
            <th mat-header-cell *matHeaderCellDef>Email</th>
            <td mat-cell *matCellDef="let r">{{ r.email }}</td>
          </ng-container>
          <ng-container matColumnDef="gender">
            <th mat-header-cell *matHeaderCellDef>Gender</th>
            <td mat-cell *matCellDef="let r">{{ r.gender }}</td>
          </ng-container>
          <ng-container matColumnDef="isActive">
            <th mat-header-cell *matHeaderCellDef>Status</th>
            <td mat-cell *matCellDef="let r">
              <mat-chip [color]="r.isActive ? 'primary' : 'warn'" highlighted>
                {{ r.isActive ? 'Active' : 'Inactive' }}
              </mat-chip>
            </td>
          </ng-container>
          <ng-container matColumnDef="actions">
            <th mat-header-cell *matHeaderCellDef>Actions</th>
            <td mat-cell *matCellDef="let r">
              <button mat-icon-button (click)="openForm(r)"><mat-icon>edit</mat-icon></button>
              <button mat-icon-button color="warn" (click)="delete(r.id)"><mat-icon>delete</mat-icon></button>
            </td>
          </ng-container>
          <tr mat-header-row *matHeaderRowDef="cols"></tr>
          <tr mat-row *matRowDef="let r; columns: cols;"></tr>
          <tr class="mat-row" *matNoDataRow>
            <td class="mat-cell no-data-cell" [attr.colspan]="cols.length">No teachers found.</td>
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

    <div *ngIf="showForm" class="form-overlay" (click)="showForm = false">
      <mat-card class="form-card" (click)="$event.stopPropagation()">
        <mat-card-header>
          <mat-card-title>{{ editing?.id ? 'Edit' : 'Add' }} Teacher</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <form [formGroup]="form" (ngSubmit)="save()">
            <div class="form-row">
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Employee Code</mat-label>
                <input matInput formControlName="employeeCode" placeholder="e.g. EMP001">
                <mat-error *ngIf="form.get('employeeCode')?.hasError('required')">Required.</mat-error>
              </mat-form-field>
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Gender</mat-label>
                <mat-select formControlName="gender">
                  <mat-option value="Male">Male</mat-option>
                  <mat-option value="Female">Female</mat-option>
                  <mat-option value="Other">Other</mat-option>
                </mat-select>
                <mat-error *ngIf="form.get('gender')?.hasError('required')">Required.</mat-error>
              </mat-form-field>
            </div>
            <div class="form-row">
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>First Name</mat-label>
                <input matInput formControlName="firstName" placeholder="First name">
                <mat-error *ngIf="form.get('firstName')?.hasError('required')">Required.</mat-error>
              </mat-form-field>
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Last Name</mat-label>
                <input matInput formControlName="lastName" placeholder="Last name">
                <mat-error *ngIf="form.get('lastName')?.hasError('required')">Required.</mat-error>
              </mat-form-field>
            </div>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Email</mat-label>
              <input matInput type="email" formControlName="email" placeholder="teacher@school.edu">
              <mat-error *ngIf="form.get('email')?.hasError('required')">Required.</mat-error>
              <mat-error *ngIf="form.get('email')?.hasError('email')">Enter a valid email.</mat-error>
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Phone Number</mat-label>
              <input matInput formControlName="phoneNumber" placeholder="e.g. +91-9876543210">
            </mat-form-field>
            <div class="form-row">
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Joining Date</mat-label>
                <input matInput type="date" formControlName="joiningDate">
                <mat-error *ngIf="form.get('joiningDate')?.hasError('required')">Required.</mat-error>
              </mat-form-field>
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Qualification</mat-label>
                <input matInput formControlName="qualification" placeholder="e.g. M.Sc., B.Ed.">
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
  `,
  styles: [`
    mat-card-header { display: flex; align-items: center; margin-bottom: 16px; flex-wrap: wrap; gap: 8px; }
    .spacer { flex: 1; }
    .search-field { margin-right: 8px; }
    .full-width { width: 100%; margin-bottom: 12px; }
    .form-row { display: flex; gap: 12px; }
    .half-width { flex: 1; margin-bottom: 12px; }
    .form-overlay {
      position: fixed; top: 0; left: 0; right: 0; bottom: 0;
      background: rgba(0,0,0,.45); display: flex;
      align-items: center; justify-content: center; z-index: 1000;
    }
    .form-card { width: 560px; max-width: 95vw; padding: 8px 16px 16px; max-height: 90vh; overflow-y: auto; }
    .form-actions { display: flex; gap: 8px; justify-content: flex-end; margin-top: 8px; }
    .loading-row, .error-row { padding: 24px; text-align: center; color: rgba(0,0,0,.54); }
    .error-row { color: #f44336; }
    .no-data-cell { padding: 24px; text-align: center; color: rgba(0,0,0,.38); }
    code { background: rgba(0,0,0,.06); padding: 2px 6px; border-radius: 4px; font-size: 0.85em; }
  `]
})
export class TeachersComponent implements OnInit {
  private http = inject(HttpClient);
  private fb = inject(FormBuilder);

  items: any[] = [];
  cols = ['employeeCode', 'fullName', 'email', 'gender', 'isActive', 'actions'];
  total = 0;
  page = 1;
  pageSize = 10;
  showForm = false;
  editing: any = null;
  loading = false;
  saving = false;
  error = '';
  searchCtrl = new FormControl('');

  form = this.fb.group({
    employeeCode: ['', Validators.required],
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    phoneNumber: [''],
    gender: ['', Validators.required],
    joiningDate: ['', Validators.required],
    qualification: ['']
  });

  ngOnInit(): void {
    this.load();
    this.searchCtrl.valueChanges
      .pipe(debounceTime(400), distinctUntilChanged())
      .subscribe(() => { this.page = 1; this.load(); });
  }

  load(): void {
    this.loading = true;
    this.error = '';
    const search = this.searchCtrl.value || '';
    this.http.get<any>(`${environment.apiUrl}/teachers?page=${this.page}&size=${this.pageSize}&search=${encodeURIComponent(search)}`).subscribe({
      next: r => {
        this.items = r.data?.items ?? r.items ?? [];
        this.total = r.data?.totalCount ?? r.totalCount ?? 0;
        this.loading = false;
      },
      error: () => { this.error = 'Failed to load teachers.'; this.loading = false; }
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
      employeeCode: item?.employeeCode ?? '',
      firstName: item?.firstName ?? '',
      lastName: item?.lastName ?? '',
      email: item?.email ?? '',
      phoneNumber: item?.phoneNumber ?? '',
      gender: item?.gender ?? '',
      joiningDate: item?.joiningDate?.slice(0, 10) ?? '',
      qualification: item?.qualification ?? ''
    });
    this.showForm = true;
  }

  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    const payload = this.form.value;
    const url = this.editing
      ? `${environment.apiUrl}/teachers/${this.editing.id}`
      : `${environment.apiUrl}/teachers`;
    const req = this.editing
      ? this.http.put<any>(url, payload)
      : this.http.post<any>(url, payload);
    req.subscribe({
      next: () => { this.saving = false; this.showForm = false; this.load(); },
      error: () => { this.saving = false; alert('Save failed. Please try again.'); }
    });
  }

  delete(id: number): void {
    if (!confirm('Delete this teacher? This cannot be undone.')) return;
    this.http.delete(`${environment.apiUrl}/teachers/${id}`).subscribe({
      next: () => this.load(),
      error: () => alert('Delete failed.')
    });
  }
}
