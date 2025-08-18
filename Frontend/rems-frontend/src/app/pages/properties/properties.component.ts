import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { AuthService } from '../../services/auth.service';
import { PropertyService } from '../../services/property.service';
import { Property, PropertyFilter } from '../../models/property.model';
import { PropertyModalComponent } from '../../components/property-modal/property-modal.component';
import { ConfirmModalComponent } from '../../components/confirm-modal/confirm-modal.component';
import { ImageUploadModalComponent } from '../../components/image-upload-modal/image-upload-modal.component';

@Component({
  selector: 'app-properties',
  templateUrl: './properties.component.html',
  styleUrls: ['./properties.component.css'],
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule]
})
export class PropertiesComponent implements OnInit {
  properties: Property[] = [];
  filteredProperties: Property[] = [];
  selectedProperties: Set<number> = new Set();
  currentPage = 1;
  pageSize = 10;
  totalItems = 0;
  loading = false;
  filterForm: FormGroup;
  
  @ViewChild('mapContainer') mapContainer!: ElementRef;
  private map: any;
  private vectorSource: any;
  private drawingSource: any;

  constructor(
    public authService: AuthService,
    private propertyService: PropertyService,
    private modalService: NgbModal,
    private fb: FormBuilder
  ) {
    this.filterForm = this.fb.group({
      city: [''],
      district: [''],
      neighborhood: [''],
      parcelNumber: [''],
      lotNumber: [''],
      address: [''],
      propertyType: [''],
      owner: ['']
    });
  }

  ngOnInit(): void {
    this.loadProperties();
    this.initializeMap();
  }

  loadProperties(): void {
    this.loading = true;
    const filter = this.filterForm.value;
    
    this.propertyService.getProperties(filter, this.currentPage, this.pageSize).subscribe({
      next: (response: Property[]) => {
        this.properties = response;
        this.filteredProperties = response;
        this.totalItems = response.length;
        this.loading = false;
        this.updateMapMarkers();
      },
      error: (error) => {
        console.error('Error loading properties:', error);
        this.loading = false;
      }
    });
  }

  initializeMap(): void {
    // Map initialization will be implemented here
    console.log('Map initialization placeholder');
  }

  updateMapMarkers(): void {
    // Map markers update will be implemented here
    console.log('Map markers update placeholder');
  }

  onFilterSubmit(): void {
    this.currentPage = 1;
    this.loadProperties();
  }

  clearFilter(): void {
    this.filterForm.reset();
    this.currentPage = 1;
    this.loadProperties();
  }

  onPageChange(page: number): void {
    this.currentPage = page;
    this.loadProperties();
  }

  addProperty(): void {
    const modalRef = this.modalService.open(PropertyModalComponent, { size: 'lg' });
    modalRef.componentInstance.mode = 'add';
    
    modalRef.result.then((result) => {
      if (result) {
        this.loadProperties();
      }
    });
  }

  editProperty(property: Property): void {
    const modalRef = this.modalService.open(PropertyModalComponent, { size: 'lg' });
    modalRef.componentInstance.mode = 'edit';
    modalRef.componentInstance.property = { ...property };
    
    modalRef.result.then((result) => {
      if (result) {
        this.loadProperties();
      }
    });
  }

  viewProperty(property: Property): void {
    const modalRef = this.modalService.open(PropertyModalComponent, { size: 'lg' });
    modalRef.componentInstance.mode = 'view';
    modalRef.componentInstance.property = { ...property };
  }

  deleteProperty(property: Property): void {
    const modalRef = this.modalService.open(ConfirmModalComponent);
    modalRef.componentInstance.title = 'Delete Property';
    modalRef.componentInstance.message = 'Are you sure you want to delete this property?';
    
    modalRef.result.then((result) => {
      if (result) {
        this.propertyService.deleteProperty(property.id!).subscribe({
          next: () => {
            this.loadProperties();
          },
          error: (error) => {
            console.error('Error deleting property:', error);
          }
        });
      }
    });
  }

  deleteMultipleProperties(): void {
    if (this.selectedProperties.size === 0) return;
    
    const modalRef = this.modalService.open(ConfirmModalComponent);
    modalRef.componentInstance.title = 'Delete Multiple Properties';
    modalRef.componentInstance.message = `Are you sure you want to delete ${this.selectedProperties.size} properties?`;
    
    modalRef.result.then((result) => {
      if (result) {
        const ids = Array.from(this.selectedProperties);
        this.propertyService.deleteMultipleProperties(ids).subscribe({
          next: () => {
            this.selectedProperties.clear();
            this.loadProperties();
          },
          error: (error) => {
            console.error('Error deleting properties:', error);
          }
        });
      }
    });
  }

  uploadImage(property: Property): void {
    const modalRef = this.modalService.open(ImageUploadModalComponent);
    modalRef.componentInstance.propertyId = property.id;
    
    modalRef.result.then((result) => {
      if (result) {
        this.loadProperties();
      }
    });
  }

  exportToExcel(): void {
    const filter = this.filterForm.value;
    this.propertyService.exportToExcel(filter).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'properties.xlsx';
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: (error) => {
        console.error('Error exporting to Excel:', error);
      }
    });
  }

  exportToPdf(): void {
    const filter = this.filterForm.value;
    this.propertyService.exportToPdf(filter).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'properties.pdf';
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: (error) => {
        console.error('Error exporting to PDF:', error);
      }
    });
  }

  selectAllProperties(checked: boolean): void {
    if (checked) {
      this.properties.forEach(property => {
        this.selectedProperties.add(property.id!);
      });
    } else {
      this.selectedProperties.clear();
    }
  }

  onPropertySelectionChange(propertyId: number, checked: boolean): void {
    if (checked) {
      this.selectedProperties.add(propertyId);
    } else {
      this.selectedProperties.delete(propertyId);
    }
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
