import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { PropertyService } from '../../services/property.service';

@Component({
  selector: 'app-import',
  templateUrl: './import.component.html',
  styleUrls: ['./import.component.css'],
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule]
})
export class ImportComponent implements OnInit {
  importForm: FormGroup;
  selectedFile: File | null = null;
  loading = false;
  message = '';
  messageType: 'success' | 'error' = 'success';

  constructor(
    private propertyService: PropertyService,
    private fb: FormBuilder
  ) {
    this.importForm = this.fb.group({
      file: ['', Validators.required]
    });
  }

  ngOnInit(): void {
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      // Validate file type
      if (file.type !== 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' &&
          file.type !== 'application/vnd.ms-excel') {
        this.message = 'Please select a valid Excel file (.xlsx or .xls)';
        this.messageType = 'error';
        this.selectedFile = null;
        return;
      }

      // Validate file size (100MB limit)
      if (file.size > 100 * 1024 * 1024) {
        this.message = 'File size must be less than 100MB';
        this.messageType = 'error';
        this.selectedFile = null;
        return;
      }

      this.selectedFile = file;
      this.message = `Selected file: ${file.name}`;
      this.messageType = 'success';
    }
  }

  onSubmit(): void {
    if (!this.selectedFile) {
      this.message = 'Please select a file to import';
      this.messageType = 'error';
      return;
    }

    this.loading = true;
    this.message = 'Importing properties...';
    this.messageType = 'success';

    this.propertyService.importFromExcel(this.selectedFile).subscribe({
      next: (result) => {
        this.loading = false;
        this.message = `${result.message} ${result.count} properties imported successfully.`;
        this.messageType = 'success';
        this.resetForm();
      },
      error: (error) => {
        this.loading = false;
        this.message = 'Import failed. Please check the file format and data.';
        this.messageType = 'error';
        console.error('Import error:', error);
      }
    });
  }

  downloadTemplate(): void {
    // Create a simple Excel template
    const templateData = [
      ['City', 'District', 'Neighborhood', 'Parcel Number', 'Lot Number', 'Address', 'Property Type', 'Coordinates'],
      ['Ankara', 'Çankaya', 'Kızılay', '123', 'A1', 'Sample Address', 'Residential', '[[32.8597,39.9334],[32.8598,39.9334],[32.8598,39.9335],[32.8597,39.9335]]']
    ];

    let csvContent = 'data:text/csv;charset=utf-8,';
    templateData.forEach(row => {
      csvContent += row.join(',') + '\n';
    });

    const encodedUri = encodeURI(csvContent);
    const link = document.createElement('a');
    link.setAttribute('href', encodedUri);
    link.setAttribute('download', 'properties_template.csv');
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }

  resetForm(): void {
    this.importForm.reset();
    this.selectedFile = null;
    this.message = '';
  }

  clearMessage(): void {
    this.message = '';
  }
}
