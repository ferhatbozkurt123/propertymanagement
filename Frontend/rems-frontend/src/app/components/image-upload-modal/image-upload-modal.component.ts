import { Component, Input } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { PropertyService } from '../../services/property.service';

@Component({
  selector: 'app-image-upload-modal',
  templateUrl: './image-upload-modal.component.html',
  styleUrls: ['./image-upload-modal.component.css']
})
export class ImageUploadModalComponent {
  @Input() propertyId?: number;
  
  selectedFile: File | null = null;
  loading = false;
  errorMessage = '';
  previewUrl: string | null = null;

  constructor(
    public activeModal: NgbActiveModal,
    private propertyService: PropertyService
  ) {}

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      // Validate file type
      if (!file.type.startsWith('image/')) {
        this.errorMessage = 'Please select a valid image file.';
        return;
      }

      // Validate file size (100MB limit)
      if (file.size > 100 * 1024 * 1024) {
        this.errorMessage = 'File size must be less than 100MB.';
        return;
      }

      this.selectedFile = file;
      this.errorMessage = '';
      
      // Create preview
      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.previewUrl = e.target.result;
      };
      reader.readAsDataURL(file);
    }
  }

  uploadImage(): void {
    if (!this.selectedFile || !this.propertyId) return;

    this.loading = true;
    this.errorMessage = '';

    this.propertyService.uploadImage(this.propertyId, this.selectedFile).subscribe({
      next: (response) => {
        this.loading = false;
        this.activeModal.close(true);
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage = 'Failed to upload image. Please try again.';
        console.error('Error uploading image:', error);
      }
    });
  }

  clearSelection(): void {
    this.selectedFile = null;
    this.previewUrl = null;
    this.errorMessage = '';
  }
}
