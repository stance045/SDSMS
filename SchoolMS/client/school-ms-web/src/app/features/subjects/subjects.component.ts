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
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatChipsModule } from '@angular/material/chips';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-subjects',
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
    MatCheckboxModule,
    MatChipsModule
  ],
  template: `
    <mat-card>
      <mat-card-header>
        <mat-card-title>Subjects</mat-card-title>
        <span class="spacer"></span>
        <button mat-raised-button color="primary" (click)="openForm()">
          <mat-icon>add</mat-icon> Add Subject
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
          <ng-container matColumnDef="code">
            <th mat-header-cell *matHeaderCellDef>Code</th>
            <td mat-cell *matCellDef="let r"><code>{{ r.code }}</code></td>
          </ng-container>
          <ng-container matColumnDef="isOptional">
            <th mat-header-cell *matHeaderCellDef>Optional</th>
            <td mat-cell *matCellDef="let r">
              <mat-chip *ngIf="r.isOptional" color="accent" highlighted>Optional</mat-chip>
              <mat-chip *ngIf="!r.isOptional">Core</mat-chip>
            </td>
          </ng-container>
          <ng-container matColumnDef="actions">
            <th mat-header-cell *matHeaderCellDef>Actions</th>
            <td mat-cell *matCellDef="let r">
              <button mat-icon-button (click)="openForm(r)">
                <mat-icon>edit</mat-icon>
              </button>
              <button mat-icon-button color="warn" (click)="delete(r.id)">
                <mat-icon>delete</mat-icon>
              </button>
            </td>
          </ng-container>
          <tr mat-header-row *matHeaderRowDef="cols"></tr>
          <tr mat-row *matRowDef="let r; columns: cols;"></tr>
          <tr class="mat-row" *matNoDataRow>
            <td class="mat-cell no-data-cell" [attr.colspan]="cols.length">No subjects found.</td>
          </tr>
        </table>
      </mat-card-content>
    </mat-card>

    <div *ngIf="showForm" class="form-overlay" (click)="showForm = false">
      <mat-card class="form-card" (click)="$event.stopPropagation()">
        <mat-card-header>
          <mat-card-title>{{ editing?.id ? 'Edit' : 'Add' }} Subject</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <form [formGroup]="form" (ngSubmit)="save()">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Name</mat-label>
              <input matInput formControlName="name" placeholder="e.g. Mathematics">
              <mat-error *ngIf="form.get('name')?.hasError('required')">Name is required.</mat-error>
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Code</mat-label>
              <input matInput formControlName="code" placeholder="e.g. MATH101">
              <mat-error *ngIf="form.get('code')?.hasError('required')">Code is required.</mat-error>
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Description</mat-label>
              <textarea matInput formControlName="description" rows="3" placeholder="Optional description"></textarea>
            </mat-form-field>
            <mat-checkbox formControlName="isOptional" class="checkbox-field">Optional Subject</mat-checkbox>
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
    .checkbox-field { display: block; margin-bottom: 16px; }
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
    code { background: rgba(0,0,0,.06); padding: 2px 6px; border-radius: 4px; font-size: 0.85em; }
  `]
})
export class SubjectsComponent implements OnInit {
  private http = inject(HttpClient);
  private fb = inject(FormBuilder);

  items: any[] = [];
  cols = ['name', 'code', 'isOptional', 'actions'];
  showForm = false;
  editing: any = null;
  loading = false;
  saving = false;
  error = '';

  form = this.fb.group({
    name: ['', Validators.required],
    code: ['', Validators.required],
    description: [''],
    isOptional: [false]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.http.get<any>(`${environment.apiUrl}/subjects?page=1&size=100`).subscribe({
      next: r => { this.items = r.data?.items ?? r.items ?? []; this.loading = false; },
      error: () => { this.error = 'Failed to load subjects.'; this.loading = false; }
    });
  }

  openForm(item?: any): void {
    this.editing = item ?? null;
    this.form.reset({
      name: item?.name ?? '',
      code: item?.code ?? '',
      description: item?.description ?? '',
      isOptional: item?.isOptional ?? false
    });
    this.showForm = true;
  }

  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    const payload = this.form.value;
    const url = this.editing
      ? `${environment.apiUrl}/subjects/${this.editing.id}`
      : `${environment.apiUrl}/subjects`;
    const req = this.editing
      ? this.http.put<any>(url, payload)
      : this.http.post<any>(url, payload);
    req.subscribe({
      next: () => { this.saving = false; this.showForm = false; this.load(); },
      error: () => { this.saving = false; alert('Save failed. Please try again.'); }
    });
  }

  delete(id: number): void {
    if (!confirm('Delete this subject? This cannot be undone.')) return;
    this.http.delete(`${environment.apiUrl}/subjects/${id}`).subscribe({
      next: () => this.load(),
      error: () => alert('Delete failed. The subject may be in use.')
    });
  }
}
