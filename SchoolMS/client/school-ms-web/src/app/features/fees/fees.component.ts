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
import { MatTabsModule } from '@angular/material/tabs';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatChipsModule } from '@angular/material/chips';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-fees',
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
    MatTabsModule,
    MatPaginatorModule,
    MatChipsModule
  ],
  template: `
    <mat-card>
      <mat-card-header>
        <mat-card-title>Fee Management</mat-card-title>
        <span class="spacer"></span>
        <button mat-raised-button color="primary" (click)="openCollectForm()">
          <mat-icon>payment</mat-icon> Collect Fee
        </button>
      </mat-card-header>
      <mat-card-content>
        <mat-tab-group (selectedIndexChange)="onTabChange($event)">

          <!-- Tab 1: Fee Structures -->
          <mat-tab label="Fee Structures">
            <div class="tab-content">
              <div *ngIf="structuresLoading" class="loading-row">Loading…</div>
              <div *ngIf="structuresError" class="error-row">{{ structuresError }}</div>
              <table mat-table [dataSource]="structures" class="full-width" *ngIf="!structuresLoading">
                <ng-container matColumnDef="name">
                  <th mat-header-cell *matHeaderCellDef>Name</th>
                  <td mat-cell *matCellDef="let r">{{ r.name }}</td>
                </ng-container>
                <ng-container matColumnDef="className">
                  <th mat-header-cell *matHeaderCellDef>Class</th>
                  <td mat-cell *matCellDef="let r">{{ r.className }}</td>
                </ng-container>
                <ng-container matColumnDef="amount">
                  <th mat-header-cell *matHeaderCellDef>Amount</th>
                  <td mat-cell *matCellDef="let r">{{ r.amount | currency:'INR':'symbol':'1.2-2' }}</td>
                </ng-container>
                <ng-container matColumnDef="feeType">
                  <th mat-header-cell *matHeaderCellDef>Fee Type</th>
                  <td mat-cell *matCellDef="let r">
                    <mat-chip>{{ r.feeType }}</mat-chip>
                  </td>
                </ng-container>
                <ng-container matColumnDef="dueDate">
                  <th mat-header-cell *matHeaderCellDef>Due Date</th>
                  <td mat-cell *matCellDef="let r">{{ r.dueDate | date:'mediumDate' }}</td>
                </ng-container>
                <tr mat-header-row *matHeaderRowDef="structureCols"></tr>
                <tr mat-row *matRowDef="let r; columns: structureCols;"></tr>
                <tr class="mat-row" *matNoDataRow>
                  <td class="mat-cell no-data-cell" [attr.colspan]="structureCols.length">No fee structures found.</td>
                </tr>
              </table>
            </div>
          </mat-tab>

          <!-- Tab 2: Fee Payments -->
          <mat-tab label="Fee Payments">
            <div class="tab-content">
              <div *ngIf="paymentsLoading" class="loading-row">Loading…</div>
              <div *ngIf="paymentsError" class="error-row">{{ paymentsError }}</div>
              <table mat-table [dataSource]="payments" class="full-width" *ngIf="!paymentsLoading">
                <ng-container matColumnDef="receiptNo">
                  <th mat-header-cell *matHeaderCellDef>Receipt No</th>
                  <td mat-cell *matCellDef="let r"><code>{{ r.receiptNo }}</code></td>
                </ng-container>
                <ng-container matColumnDef="studentName">
                  <th mat-header-cell *matHeaderCellDef>Student</th>
                  <td mat-cell *matCellDef="let r">{{ r.studentName }}</td>
                </ng-container>
                <ng-container matColumnDef="feeStructureName">
                  <th mat-header-cell *matHeaderCellDef>Fee Structure</th>
                  <td mat-cell *matCellDef="let r">{{ r.feeStructureName }}</td>
                </ng-container>
                <ng-container matColumnDef="amountPaid">
                  <th mat-header-cell *matHeaderCellDef>Amount Paid</th>
                  <td mat-cell *matCellDef="let r">{{ r.amountPaid | currency:'INR':'symbol':'1.2-2' }}</td>
                </ng-container>
                <ng-container matColumnDef="paymentDate">
                  <th mat-header-cell *matHeaderCellDef>Payment Date</th>
                  <td mat-cell *matCellDef="let r">{{ r.paymentDate | date:'mediumDate' }}</td>
                </ng-container>
                <ng-container matColumnDef="status">
                  <th mat-header-cell *matHeaderCellDef>Status</th>
                  <td mat-cell *matCellDef="let r">
                    <mat-chip
                      [color]="r.status === 'Paid' ? 'primary' : r.status === 'Partial' ? 'accent' : 'warn'"
                      highlighted>
                      {{ r.status }}
                    </mat-chip>
                  </td>
                </ng-container>
                <tr mat-header-row *matHeaderRowDef="paymentCols"></tr>
                <tr mat-row *matRowDef="let r; columns: paymentCols;"></tr>
                <tr class="mat-row" *matNoDataRow>
                  <td class="mat-cell no-data-cell" [attr.colspan]="paymentCols.length">No payments found.</td>
                </tr>
              </table>
              <mat-paginator
                [length]="paymentsTotal"
                [pageSize]="paymentsPageSize"
                [pageSizeOptions]="[10, 25, 50]"
                (page)="onPaymentsPage($event)">
              </mat-paginator>
            </div>
          </mat-tab>

        </mat-tab-group>
      </mat-card-content>
    </mat-card>

    <!-- Collect Fee Overlay -->
    <div *ngIf="showCollectForm" class="form-overlay" (click)="showCollectForm = false">
      <mat-card class="form-card" (click)="$event.stopPropagation()">
        <mat-card-header>
          <mat-card-title>Collect Fee</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <form [formGroup]="collectForm" (ngSubmit)="collectFee()">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Student ID</mat-label>
              <input matInput type="number" formControlName="studentId" placeholder="Enter student ID">
              <mat-error *ngIf="collectForm.get('studentId')?.hasError('required')">Required.</mat-error>
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Fee Structure ID</mat-label>
              <input matInput type="number" formControlName="feeStructureId" placeholder="Enter fee structure ID">
              <mat-error *ngIf="collectForm.get('feeStructureId')?.hasError('required')">Required.</mat-error>
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Amount Paid</mat-label>
              <input matInput type="number" formControlName="amountPaid" placeholder="e.g. 5000">
              <mat-error *ngIf="collectForm.get('amountPaid')?.hasError('required')">Required.</mat-error>
              <mat-error *ngIf="collectForm.get('amountPaid')?.hasError('min')">Amount must be greater than 0.</mat-error>
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Payment Mode</mat-label>
              <mat-select formControlName="paymentMode">
                <mat-option value="Cash">Cash</mat-option>
                <mat-option value="Cheque">Cheque</mat-option>
                <mat-option value="Online">Online Transfer</mat-option>
                <mat-option value="UPI">UPI</mat-option>
                <mat-option value="Card">Card</mat-option>
              </mat-select>
              <mat-error *ngIf="collectForm.get('paymentMode')?.hasError('required')">Required.</mat-error>
            </mat-form-field>
            <div class="form-actions">
              <button mat-button type="button" (click)="showCollectForm = false">Cancel</button>
              <button mat-raised-button color="primary" type="submit" [disabled]="collectForm.invalid || collecting">
                {{ collecting ? 'Processing…' : 'Collect' }}
              </button>
            </div>
          </form>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    mat-card-header { display: flex; align-items: center; margin-bottom: 8px; }
    .spacer { flex: 1; }
    .tab-content { padding: 16px 0; }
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
    code { background: rgba(0,0,0,.06); padding: 2px 6px; border-radius: 4px; font-size: 0.85em; }
  `]
})
export class FeesComponent implements OnInit {
  private http = inject(HttpClient);
  private fb = inject(FormBuilder);

  // Fee Structures
  structures: any[] = [];
  structureCols = ['name', 'className', 'amount', 'feeType', 'dueDate'];
  structuresLoading = false;
  structuresError = '';

  // Fee Payments
  payments: any[] = [];
  paymentCols = ['receiptNo', 'studentName', 'feeStructureName', 'amountPaid', 'paymentDate', 'status'];
  paymentsTotal = 0;
  paymentsPage = 1;
  paymentsPageSize = 10;
  paymentsLoading = false;
  paymentsError = '';

  // Collect Fee
  showCollectForm = false;
  collecting = false;

  collectForm = this.fb.group({
    studentId: [null as number | null, [Validators.required, Validators.min(1)]],
    feeStructureId: [null as number | null, [Validators.required, Validators.min(1)]],
    amountPaid: [null as number | null, [Validators.required, Validators.min(0.01)]],
    paymentMode: ['', Validators.required]
  });

  ngOnInit(): void {
    this.loadStructures();
    this.loadPayments();
  }

  onTabChange(index: number): void {
    if (index === 0 && this.structures.length === 0) this.loadStructures();
    if (index === 1 && this.payments.length === 0) this.loadPayments();
  }

  loadStructures(): void {
    this.structuresLoading = true;
    this.structuresError = '';
    this.http.get<any>(`${environment.apiUrl}/fees/structures?page=1&size=100`).subscribe({
      next: r => { this.structures = r.data?.items ?? r.items ?? []; this.structuresLoading = false; },
      error: () => { this.structuresError = 'Failed to load fee structures.'; this.structuresLoading = false; }
    });
  }

  loadPayments(): void {
    this.paymentsLoading = true;
    this.paymentsError = '';
    this.http.get<any>(`${environment.apiUrl}/fees/payments?page=${this.paymentsPage}&size=${this.paymentsPageSize}`).subscribe({
      next: r => {
        this.payments = r.data?.items ?? r.items ?? [];
        this.paymentsTotal = r.data?.totalCount ?? r.totalCount ?? 0;
        this.paymentsLoading = false;
      },
      error: () => { this.paymentsError = 'Failed to load payments.'; this.paymentsLoading = false; }
    });
  }

  onPaymentsPage(e: PageEvent): void {
    this.paymentsPage = e.pageIndex + 1;
    this.paymentsPageSize = e.pageSize;
    this.loadPayments();
  }

  openCollectForm(): void {
    this.collectForm.reset({ studentId: null, feeStructureId: null, amountPaid: null, paymentMode: '' });
    this.showCollectForm = true;
  }

  collectFee(): void {
    if (this.collectForm.invalid) { this.collectForm.markAllAsTouched(); return; }
    this.collecting = true;
    this.http.post<any>(`${environment.apiUrl}/fees/payments`, this.collectForm.value).subscribe({
      next: () => {
        this.collecting = false;
        this.showCollectForm = false;
        this.loadPayments();
        alert('Fee collected successfully.');
      },
      error: () => { this.collecting = false; alert('Failed to collect fee. Please try again.'); }
    });
  }
}
