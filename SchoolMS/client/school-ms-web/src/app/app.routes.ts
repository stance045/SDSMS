import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 'auth',
    children: [
      { path: 'login', loadComponent: () => import('./features/auth/login/login.component').then(m => m.LoginComponent) }
    ]
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/shell.component').then(m => m.ShellComponent),
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent) },
      { path: 'academic-years', loadComponent: () => import('./features/academic-years/academic-years.component').then(m => m.AcademicYearsComponent) },
      { path: 'classes', loadComponent: () => import('./features/classes/classes.component').then(m => m.ClassesComponent) },
      { path: 'sections', loadComponent: () => import('./features/sections/sections.component').then(m => m.SectionsComponent) },
      { path: 'subjects', loadComponent: () => import('./features/subjects/subjects.component').then(m => m.SubjectsComponent) },
      { path: 'students', loadComponent: () => import('./features/students/students.component').then(m => m.StudentsComponent) },
      { path: 'teachers', loadComponent: () => import('./features/teachers/teachers.component').then(m => m.TeachersComponent) },
      { path: 'attendance', loadComponent: () => import('./features/attendance/attendance.component').then(m => m.AttendanceComponent) },
      { path: 'fees', loadComponent: () => import('./features/fees/fees.component').then(m => m.FeesComponent) },
      { path: 'examination', loadComponent: () => import('./features/examination/examination.component').then(m => m.ExaminationComponent) },
    ]
  },
  { path: '**', redirectTo: 'dashboard' }
];
