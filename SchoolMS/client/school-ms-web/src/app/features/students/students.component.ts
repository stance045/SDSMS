import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatChipsModule } from '@angular/material/chips';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatTableModule, MatButtonModule, MatIconModule, MatCardModule, MatFormFieldModule, MatInputModule, MatPaginatorModule, MatChipsModule],
  template: `
    <mat-card>
      <mat-card-header>
        <mat-card-title>Students</mat-card-title>
        <span class="spacer"></span>
        <mat-form-field appearance="outline" style="margin-right:16px">
          <mat-label>Search</mat-label>
          <input matInput [formControl]="searchCtrl" placeholder="Name, Admission No...">
          <mat-icon matSuffix>search</mat-icon>
        </mat-form-field>
        <button mat-raised-button color="primary" routerLink="/students/new">
          <mat-icon>add</mat-icon> Admit Student
        </button>
      </mat-card-header>
      <mat-card-content>
        <table mat-table [dataSource]="items" class="full-width">
          <ng-container matColumnDef="admissionNo">
            <th mat-header-cell *matHeaderCellDef>Adm. No</th>
            <td mat-cell *matCellDef="let r">{{ r.admissionNo }}</td>
          </ng-container>
          <ng-container matColumnDef="fullName">
            <th mat-header-cell *matHeaderCellDef>Name</th>
            <td mat-cell *matCellDef="let r">{{ r.fullName }}</td>
          </ng-container>
          <ng-container matColumnDef="gender">
            <th mat-header-cell *matHeaderCellDef>Gender</th>
            <td mat-cell *matCellDef="let r">{{ r.gender }}</td>
          </ng-container>
          <ng-container matColumnDef="className">
            <th mat-header-cell *matHeaderCellDef>Class</th>
            <td mat-cell *matCellDef="let r">{{ r.className }}</td>
          </ng-container>
          <ng-container matColumnDef="sectionName">
            <th mat-header-cell *matHeaderCellDef>Section</th>
            <td mat-cell *matCellDef="let r">{{ r.sectionName }}</td>
          </ng-container>
          <ng-container matColumnDef="status">
            <th mat-header-cell *matHeaderCellDef>Status</th>
            <td mat-cell *matCellDef="let r">
              <mat-chip [color]="r.status === 'Active' ? 'primary' : 'warn'" highlighted>{{ r.status }}</mat-chip>
            </td>
          </ng-container>
          <ng-container matColumnDef="actions">
            <th mat-header-cell *matHeaderCellDef>Actions</th>
            <td mat-cell *matCellDef="let r">
              <button mat-icon-button><mat-icon>edit</mat-icon></button>
              <button mat-icon-button color="warn" (click)="delete(r.id)"><mat-icon>delete</mat-icon></button>
            </td>
          </ng-container>
          <tr mat-header-row *matHeaderRowDef="cols"></tr>
          <tr mat-row *matRowDef="let r; columns: cols;"></tr>
        </table>
        <mat-paginator [length]="total" [pageSize]="pageSize" [pageSizeOptions]="[10,25,50]" (page)="onPage($event)"></mat-paginator>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`.spacer{flex:1;} mat-card-header{display:flex;align-items:center;margin-bottom:16px;} .full-width{width:100%;}`]
})
export class StudentsComponent implements OnInit {
  private http = inject(HttpClient);

  items: any[] = [];
  cols = ['admissionNo', 'fullName', 'gender', 'className', 'sectionName', 'status', 'actions'];
  total = 0;
  page = 1;
  pageSize = 10;
  searchCtrl = new FormControl('');

  ngOnInit(): void {
    this.load();
    this.searchCtrl.valueChanges.pipe(debounceTime(400), distinctUntilChanged()).subscribe(() => { this.page = 1; this.load(); });
  }

  load(): void {
    const search = this.searchCtrl.value || '';
    this.http.get<any>(`${environment.apiUrl}/students?page=${this.page}&size=${this.pageSize}&search=${search}`).subscribe(r => {
      this.items = r.data?.items ?? [];
      this.total = r.data?.totalCount ?? 0;
    });
  }

  onPage(e: PageEvent): void { this.page = e.pageIndex + 1; this.pageSize = e.pageSize; this.load(); }

  delete(id: number): void {
    if (!confirm('Delete this student?')) return;
    this.http.delete(`${environment.apiUrl}/students/${id}`).subscribe(() => this.load());
  }
}
