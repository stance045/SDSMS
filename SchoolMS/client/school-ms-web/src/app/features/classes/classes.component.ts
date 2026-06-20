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
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-classes',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule
  ],
  template: `
    <mat-card>
      <mat-card-header>
        <mat-card-title>Classes</mat-card-title>
        <span class="spacer"></span>
        <button mat-raised-button color="primary" (click)="openForm()">
          <mat-icon>add</mat-icon> Add Class
        </button>
      </mat-card-header>
      <mat-card-content>
        <div *ngIf="loading" class="loading-row">Loading…</div>
        <div *ngIf="error" class="error-row">{{ error }}</div>
        <table mat-table [dataSource]="items" class="full-width" *ngIf="!loading">
          <ng-container matColumnDef="name">
            <th mat-header-cell *matHeaderCellDef>Name</th>
            <td mat-cell *matCellDef="let r">{{ r.name }}</td>
          </ng-container>
          <ng-container matColumnDef="academicYearName">
            <th mat-header-cell *matHeaderCellDef>Academic Year</th>
            <td mat-cell *matCellDef="let r">{{ r.academicYearName }}</td>
          </ng-container>
          <ng-container matColumnDef="capacity">
            <th mat-header-cell *matHeaderCellDef>Capacity</th>
            <td mat-cell *matCellDef="let r">{{ r.capacity }}</td>
          </ng-container>
          <ng-container matColumnDef="actions">
            <th mat-header-cell *matHeaderCellDef>Actions</th>
            <td mat-cell *matCellDef="let r">
              <button mat-icon-button (click)="openForm(r)" matTooltip="Edit">
                <mat-icon>edit</mat-icon>
              </button>
              <button mat-icon-button color="warn" (click)="delete(r.id)" matTooltip="Delete">
                <mat-icon>delete</mat-icon>
              </button>
            </td>
          </ng-container>
          <tr mat-header-row *matHeaderRowDef="cols"></tr>
          <tr mat-row *matRowDef="let r; columns: cols;"></tr>
          <tr class="mat-row" *matNoDataRow>
            <td class="mat-cell no-data-cell" [attr.colspan]="cols.length">No classes found.</td>
          </tr>
        </table>
      </mat-card-content>
    </mat-card>

    <div *ngIf="showForm" class="form-overlay" (click)="onOverlayClick($event)">
      <mat-card class="form-card" (click)="$event.stopPropagation()">
        <mat-card-header>
          <mat-card-title>{{ editing?.id ? 'Edit' : 'Add' }} Class</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <form [formGroup]="form" (ngSubmit)="save()">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Name</mat-label>
              <input matInput formControlName="name" placeholder="e.g. Grade 1">
              <mat-error *ngIf="form.get('name')?.hasError('required')">Name is required.</mat-error>
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Academic Year ID</mat-label>
              <input matInput type="number" formControlName="academicYearId" placeholder="e.g. 1">
              <mat-error *ngIf="form.get('academicYearId')?.hasError('required')">Academic Year ID is required.</mat-error>
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Capacity</mat-label>
              <input matInput type="number" formControlName="capacity" placeholder="e.g. 40">
              <mat-error *ngIf="form.get('capacity')?.hasError('required')">Capacity is required.</mat-error>
              <mat-error *ngIf="form.get('capacity')?.hasError('min')">Capacity must be at least 1.</mat-error>
            </mat-form-field>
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
    mat-card-header { display: flex; align-items: center; margin-bottom: 16px; }
    .spacer { flex: 1; }
    .full-width { width: 100%; margin-bottom: 12px; }
    .form-overlay {
      position: fixed; top: 0; left: 0; right: 0; bottom: 0;
      background: rgba(0,0,0,.45); display: flex;
      align-items: center; justify-content: center; z-index: 1000;
    }
    .form-card { width: 480px; max-width: 95vw; padding: 8px 16px 16px; }
    .form-actions { display: flex; gap: 8px; justify-content: flex-end; margin-top: 8px; }
    .loading-row, .error-row { padding: 24px; text-align: center; color: rgba(0,0,0,.54); }
    .error-row { color: #f44336; }
    .no-data-cell { padding: 24px; text-align: center; color: rgba(0,0,0,.38); }
  `]
})
export class ClassesComponent implements OnInit {
  private http = inject(HttpClient);
  private fb = inject(FormBuilder);

  items: any[] = [];
  cols = ['name', 'academicYearName', 'capacity', 'actions'];
  showForm = false;
  editing: any = null;
  loading = false;
  saving = false;
  error = '';

  form = this.fb.group({
    name: ['', Validators.required],
    academicYearId: [null as number | null, [Validators.required, Validators.min(1)]],
    capacity: [null as number | null, [Validators.required, Validators.min(1)]]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.http.get<any>(`${environment.apiUrl}/classes?page=1&size=100`).subscribe({
      next: r => { this.items = r.data?.items ?? r.items ?? []; this.loading = false; },
      error: () => { this.error = 'Failed to load classes.'; this.loading = false; }
    });
  }

  openForm(item?: any): void {
    this.editing = item ?? null;
    this.form.reset({
      name: item?.name ?? '',
      academicYearId: item?.academicYearId ?? null,
      capacity: item?.capacity ?? null
    });
    this.showForm = true;
  }

  onOverlayClick(e: MouseEvent): void {
    this.showForm = false;
  }

  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    const payload = this.form.value;
    const url = this.editing
      ? `${environment.apiUrl}/classes/${this.editing.id}`
      : `${environment.apiUrl}/classes`;
    const req = this.editing
      ? this.http.put<any>(url, payload)
      : this.http.post<any>(url, payload);
    req.subscribe({
      next: () => { this.saving = false; this.showForm = false; this.load(); },
      error: () => { this.saving = false; alert('Save failed. Please try again.'); }
    });
  }

  delete(id: number): void {
    if (!confirm('Delete this class? This cannot be undone.')) return;
    this.http.delete(`${environment.apiUrl}/classes/${id}`).subscribe({
      next: () => this.load(),
      error: () => alert('Delete failed. The class may be in use.')
    });
  }
}
