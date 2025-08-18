import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-navbar',
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent implements OnInit {
  constructor(
    public authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    // Bootstrap dropdown'ları aktif et
    this.initializeDropdowns();
  }

  private initializeDropdowns(): void {
    // Bootstrap dropdown'ları manuel olarak aktif et
    const dropdowns = document.querySelectorAll('.dropdown-toggle');
    dropdowns.forEach(dropdown => {
      dropdown.addEventListener('click', (e) => {
        e.preventDefault();
        const menu = (dropdown as HTMLElement).nextElementSibling;
        if (menu) {
          menu.classList.toggle('show');
        }
      });
    });

    // Dropdown dışına tıklandığında menüyü kapat
    document.addEventListener('click', (e) => {
      if (!(e.target as HTMLElement).closest('.dropdown')) {
        document.querySelectorAll('.dropdown-menu.show').forEach(menu => {
          menu.classList.remove('show');
        });
      }
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
