import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-academic-years',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatTableModule, MatButtonModule, MatIconModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatCheckboxModule, MatCardModule, MatChipsModule],
  template: `
    <mat-card>
      <mat-card-header>
        <mat-card-title>Academic Years</mat-card-title>
        <span class="spacer"></span>
        <button mat-raised-button color="primary" (click)="openForm()">
          <mat-icon>add</mat-icon> Add Year
        </button>
      </mat-card-header>
      <mat-card-content>
        <table mat-table [dataSource]="items" class="full-width">
          <ng-container matColumnDef="name">
            <th mat-header-cell *matHeaderCellDef>Name</th>
            <td mat-cell *matCellDef="let r">{{ r.name }}</td>
          </ng-container>
          <ng-container matColumnDef="startDate">
            <th mat-header-cell *matHeaderCellDef>Start</th>
            <td mat-cell *matCellDef="let r">{{ r.startDate | date }}</td>
          </ng-container>
          <ng-container matColumnDef="endDate">
            <th mat-header-cell *matHeaderCellDef>End</th>
            <td mat-cell *matCellDef="let r">{{ r.endDate | date }}</td>
          </ng-container>
          <ng-container matColumnDef="isCurrent">
            <th mat-header-cell *matHeaderCellDef>Current</th>
            <td mat-cell *matCellDef="let r">
              <mat-chip *ngIf="r.isCurrent" color="primary" highlighted>Current</mat-chip>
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
        </table>
      </mat-card-content>
    </mat-card>
    <div *ngIf="showForm" class="form-overlay">
      <mat-card class="form-card">
        <mat-card-header><mat-card-title>{{ editing?.id ? 'Edit' : 'Add' }} Academic Year</mat-card-title></mat-card-header>
        <mat-card-content>
          <form [formGroup]="form" (ngSubmit)="save()">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Name</mat-label>
              <input matInput formControlName="name" placeholder="e.g. 2024-25">
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Start Date</mat-label>
              <input matInput formControlName="startDate" type="date">
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>End Date</mat-label>
              <input matInput formControlName="endDate" type="date">
            </mat-form-field>
            <mat-checkbox formControlName="isCurrent">Is Current Year</mat-checkbox>
            <div class="form-actions">
              <button mat-button type="button" (click)="showForm=false">Cancel</button>
              <button mat-raised-button color="primary" type="submit">Save</button>
            </div>
          </form>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    mat-card-header { display:flex; align-items:center; margin-bottom:16px; }
    .spacer { flex:1; }
    .full-width { width:100%; margin-bottom:12px; }
    .form-overlay { position:fixed; top:0; left:0; right:0; bottom:0; background:rgba(0,0,0,.4); display:flex; align-items:center; justify-content:center; z-index:1000; }
    .form-card { width:480px; padding:16px; }
    .form-actions { display:flex; gap:8px; justify-content:flex-end; margin-top:16px; }
  `]
})
export class AcademicYearsComponent implements OnInit {
  private http = inject(HttpClient);
  private fb = inject(FormBuilder);

  items: any[] = [];
  cols = ['name', 'startDate', 'endDate', 'isCurrent', 'actions'];
  showForm = false;
  editing: any = null;

  form = this.fb.group({
    name: ['', Validators.required],
    startDate: ['', Validators.required],
    endDate: ['', Validators.required],
    isCurrent: [false]
  });

  ngOnInit(): void { this.load(); }

  load(): void {
    this.http.get<any>(`${environment.apiUrl}/academic-years?page=1&size=100`).subscribe(r => this.items = r.data?.items ?? []);
  }

  openForm(item?: any): void {
    this.editing = item ?? null;
    this.form.patchValue(item ? { ...item, startDate: item.startDate?.slice(0,10), endDate: item.endDate?.slice(0,10) } : { name: '', startDate: '', endDate: '', isCurrent: false });
    this.showForm = true;
  }

  save(): void {
    if (this.form.invalid) return;
    const url = this.editing ? `${environment.apiUrl}/academic-years/${this.editing.id}` : `${environment.apiUrl}/academic-years`;
    const req = this.editing
      ? this.http.put(url, this.form.value)
      : this.http.post(url, this.form.value);
    req.subscribe(() => { this.showForm = false; this.load(); });
  }

  delete(id: number): void {
    if (!confirm('Delete this academic year?')) return;
    this.http.delete(`${environment.apiUrl}/academic-years/${id}`).subscribe(() => this.load());
  }
}
