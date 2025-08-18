import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from './guards/auth.guard';
import { AdminGuard } from './guards/admin.guard';

const routes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: 'login', loadComponent: () => import('./pages/login/login.component').then(m => m.LoginComponent) },
  { 
    path: 'dashboard', 
    loadComponent: () => import('./pages/dashboard/dashboard.component').then(m => m.DashboardComponent),
    canActivate: [AuthGuard]
  },
  { 
    path: 'properties', 
    loadComponent: () => import('./pages/properties/properties.component').then(m => m.PropertiesComponent),
    canActivate: [AuthGuard]
  },
  { 
    path: 'users', 
    loadComponent: () => import('./pages/users/users.component').then(m => m.UsersComponent),
    canActivate: [AuthGuard, AdminGuard]
  },
  { 
    path: 'logs', 
    loadComponent: () => import('./pages/logs/logs.component').then(m => m.LogsComponent),
    canActivate: [AuthGuard, AdminGuard]
  },
  { 
    path: 'area-analysis', 
    loadComponent: () => import('./pages/area-analysis/area-analysis.component').then(m => m.AreaAnalysisComponent),
    canActivate: [AuthGuard]
  },
  { 
    path: 'import', 
    loadComponent: () => import('./pages/import/import.component').then(m => m.ImportComponent),
    canActivate: [AuthGuard]
  },
  { path: '**', redirectTo: '/dashboard' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
