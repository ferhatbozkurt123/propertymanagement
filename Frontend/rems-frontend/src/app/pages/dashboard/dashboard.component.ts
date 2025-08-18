import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { PropertyService } from '../../services/property.service';
import { UserService } from '../../services/user.service';
import { LogService } from '../../services/log.service';
import { Property } from '../../models/property.model';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css'],
  standalone: true,
  imports: [CommonModule, RouterModule]
})
export class DashboardComponent implements OnInit {
  stats = {
    totalProperties: 0,
    totalUsers: 0,
    totalLogs: 0,
    userProperties: 0
  };
  loading = true;

  constructor(
    public authService: AuthService,
    private propertyService: PropertyService,
    private userService: UserService,
    private logService: LogService
  ) { }

  ngOnInit(): void {
    this.loadDashboardStats();
  }

  loadDashboardStats(): void {
    console.log('Dashboard: Starting to load stats...');
    console.log('Dashboard: User role:', this.authService.isAdmin() ? 'Admin' : 'User');
    
    this.loading = true;
    
    // Load properties count based on user role
    if (this.authService.isAdmin()) {
      console.log('Dashboard: Loading all properties (Admin)...');
      // Admin can see all properties
      this.propertyService.getProperties().subscribe({
        next: (response: Property[]) => {
          console.log('Dashboard: Properties loaded successfully:', response);
          // Backend returns array directly
          this.stats.totalProperties = response.length;
          this.checkLoadingComplete();
        },
        error: (error) => {
          console.error('Dashboard: Error loading properties:', error);
          this.stats.totalProperties = 0; // Set to 0 on error
          this.checkLoadingComplete();
        }
      });
    } else {
      console.log('Dashboard: Loading user properties (Regular user)...');
      // Regular user can only see their own properties
      this.propertyService.getProperties().subscribe({
        next: (response: Property[]) => {
          console.log('Dashboard: User properties loaded successfully:', response);
          // Backend returns array directly
          this.stats.userProperties = response.length;
          this.stats.totalProperties = response.length;
          this.checkLoadingComplete();
        },
        error: (error) => {
          console.error('Dashboard: Error loading user properties:', error);
          this.stats.userProperties = 0;
          this.stats.totalProperties = 0; // Set to 0 on error
          this.checkLoadingComplete();
        }
      });
    }

    // Load users count (Admin only)
    if (this.authService.isAdmin()) {
      console.log('Dashboard: Loading users count (Admin)...');
      this.userService.getUsers().subscribe({
        next: (response) => {
          console.log('Dashboard: Users loaded successfully:', response);
          this.stats.totalUsers = response.total;
          this.checkLoadingComplete();
        },
        error: (error) => {
          console.error('Dashboard: Error loading users:', error);
          this.checkLoadingComplete();
        }
      });

      // Load logs count (Admin only)
      console.log('Dashboard: Loading logs count (Admin)...');
      this.logService.getLogs().subscribe({
        next: (response) => {
          console.log('Dashboard: Logs loaded successfully:', response);
          this.stats.totalLogs = response.total;
          this.checkLoadingComplete();
        },
        error: (error) => {
          console.error('Dashboard: Error loading logs:', error);
          this.checkLoadingComplete();
        }
      });
    } else {
      console.log('Dashboard: Skipping admin-only stats (Regular user)');
      this.checkLoadingComplete();
    }
  }

  private checkLoadingComplete(): void {
    console.log('Dashboard: Checking if loading is complete...');
    console.log('Dashboard: Current stats:', this.stats);
    
    if (this.authService.isAdmin()) {
      // Admin needs all 3 stats
      if (this.stats.totalProperties >= 0 || this.stats.totalUsers >= 0 || this.stats.totalLogs >= 0) {
        console.log('Dashboard: Admin loading complete');
        this.loading = false;
      }
    } else {
      // Regular user only needs properties (even if 0)
      if (this.stats.totalProperties >= 0) {
        console.log('Dashboard: User loading complete');
        this.loading = false;
      }
    }
    
    console.log('Dashboard: Final loading state:', this.loading);
  }
}
