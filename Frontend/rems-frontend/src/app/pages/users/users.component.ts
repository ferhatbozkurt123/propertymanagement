import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { UserService } from '../../services/user.service';
import { User } from '../../models/user.model';
import { ConfirmModalComponent } from '../../components/confirm-modal/confirm-modal.component';

@Component({
  selector: 'app-users',
  templateUrl: './users.component.html',
  styleUrls: ['./users.component.css'],
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule]
})
export class UsersComponent implements OnInit {
  users: User[] = [];
  currentPage = 1;
  pageSize = 10;
  totalItems = 0;
  loading = false;
  userForm: FormGroup;
  isEditing = false;
  editingUserId: number | null = null;

  constructor(
    private userService: UserService,
    private modalService: NgbModal,
    private fb: FormBuilder
  ) {
    this.userForm = this.fb.group({
      name: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(12)]],
      role: ['User', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading = true;
    this.userService.getUsers(this.currentPage, this.pageSize).subscribe({
      next: (response) => {
        this.users = response.data;
        this.totalItems = response.total;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading users:', error);
        this.loading = false;
      }
    });
  }

  addUser(): void {
    this.isEditing = false;
    this.editingUserId = null;
    this.userForm.reset();
    this.userForm.patchValue({ role: 'User' });
  }

  editUser(user: User): void {
    this.isEditing = true;
    this.editingUserId = user.id!;
    this.userForm.patchValue({
      name: user.name,
      email: user.email,
      role: user.role
    });
    this.userForm.get('password')?.setValue('');
  }

  saveUser(): void {
    if (this.userForm.invalid) return;

    const userData = this.userForm.value;
    
    if (this.isEditing && this.editingUserId) {
      this.userService.updateUser(this.editingUserId, userData).subscribe({
        next: () => {
          this.loadUsers();
          this.resetForm();
        },
        error: (error) => {
          console.error('Error updating user:', error);
        }
      });
    } else {
      this.userService.createUser(userData).subscribe({
        next: () => {
          this.loadUsers();
          this.resetForm();
        },
        error: (error) => {
          console.error('Error creating user:', error);
        }
      });
    }
  }

  deleteUser(user: User): void {
    const modalRef = this.modalService.open(ConfirmModalComponent);
    modalRef.componentInstance.title = 'Delete User';
    modalRef.componentInstance.message = `Are you sure you want to delete user "${user.name}"? All associated properties will also be deleted.`;
    
    modalRef.result.then((result) => {
      if (result) {
        this.userService.deleteUser(user.id!).subscribe({
          next: () => {
            this.loadUsers();
          },
          error: (error) => {
            console.error('Error deleting user:', error);
          }
        });
      }
    });
  }

  resetForm(): void {
    this.userForm.reset();
    this.userForm.patchValue({ role: 'User' });
    this.isEditing = false;
    this.editingUserId = null;
  }

  onPageChange(page: number): void {
    this.currentPage = page;
    this.loadUsers();
  }

  get totalPages(): number {
    return Math.ceil(this.totalItems / this.pageSize);
  }

  get pages(): number[] {
    const pages: number[] = [];
    for (let i = 1; i <= this.totalPages; i++) {
      pages.push(i);
    }
    return pages;
  }
}
