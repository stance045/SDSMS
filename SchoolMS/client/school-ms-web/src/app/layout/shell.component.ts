import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from '../core/services/auth.service';

interface NavItem { label: string; icon: string; route: string; }

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [
    CommonModule, RouterModule,
    MatToolbarModule, MatSidenavModule, MatListModule, MatIconModule, MatButtonModule
  ],
  template: `
    <mat-sidenav-container class="shell-container">
      <mat-sidenav mode="side" opened class="sidenav">
        <div class="brand">
          <mat-icon>school</mat-icon>
          <span>SchoolMS</span>
        </div>
        <mat-nav-list>
          <a mat-list-item *ngFor="let item of navItems" [routerLink]="item.route" routerLinkActive="active">
            <mat-icon matListItemIcon>{{ item.icon }}</mat-icon>
            <span matListItemTitle>{{ item.label }}</span>
          </a>
        </mat-nav-list>
      </mat-sidenav>
      <mat-sidenav-content class="main-content">
        <mat-toolbar color="primary">
          <span class="spacer"></span>
          <span>{{ auth.currentUser?.fullName }}</span>
          <button mat-icon-button (click)="logout()" title="Logout">
            <mat-icon>logout</mat-icon>
          </button>
        </mat-toolbar>
        <div class="content">
          <router-outlet></router-outlet>
        </div>
      </mat-sidenav-content>
    </mat-sidenav-container>
  `,
  styles: [`
    .shell-container { height:100vh; }
    .sidenav { width:220px; background:#1a237e; color:#fff; }
    .brand { display:flex; align-items:center; gap:8px; padding:20px 16px; font-size:20px; font-weight:700; border-bottom:1px solid rgba(255,255,255,.2); }
    mat-nav-list a { color:rgba(255,255,255,.85) !important; }
    mat-nav-list a.active { background:rgba(255,255,255,.15); color:#fff !important; }
    .spacer { flex:1; }
    .main-content { background:#f5f5f5; }
    .content { padding:24px; }
    mat-toolbar { position:sticky; top:0; z-index:100; }
  `]
})
export class ShellComponent {
  auth = inject(AuthService);
  private router = inject(Router);

  navItems: NavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/dashboard' },
    { label: 'Academic Years', icon: 'date_range', route: '/academic-years' },
    { label: 'Classes', icon: 'class', route: '/classes' },
    { label: 'Sections', icon: 'view_list', route: '/sections' },
    { label: 'Subjects', icon: 'book', route: '/subjects' },
    { label: 'Students', icon: 'people', route: '/students' },
    { label: 'Teachers', icon: 'person', route: '/teachers' },
    { label: 'Attendance', icon: 'check_circle', route: '/attendance' },
    { label: 'Fees', icon: 'payments', route: '/fees' },
    { label: 'Examination', icon: 'assignment', route: '/examination' },
  ];

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/auth/login']);
  }
}
