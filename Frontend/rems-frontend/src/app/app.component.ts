import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from './services/auth.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    // Check if user is already authenticated
    if (this.authService.isAuthenticated()) {
      // User is logged in, redirect to dashboard if on login page
      if (this.router.url === '/login') {
        this.router.navigate(['/dashboard']);
      }
    } else {
      // User is not authenticated, redirect to login
      if (this.router.url !== '/login') {
        this.router.navigate(['/login']);
      }
    }
  }

  get isLoginPage(): boolean {
    return this.router.url === '/login';
  }
}
