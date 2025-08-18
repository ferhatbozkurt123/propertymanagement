import { Component, Input, OnInit, ViewChild, ElementRef } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { Property } from '../../models/property.model';
import { PropertyService } from '../../services/property.service';

@Component({
  selector: 'app-property-modal',
  templateUrl: './property-modal.component.html',
  styleUrls: ['./property-modal.component.css']
})
export class PropertyModalComponent implements OnInit {
  @Input() property?: Property;
  @Input() isEditMode = false;
  @Input() isViewMode = false;
  @ViewChild('mapContainer', { static: true }) mapContainer!: ElementRef;

  propertyForm: FormGroup;
  loading = false;
  map: any;
  drawingSource: any;
  drawingLayer: any;
  selectedCoordinates: number[][] = [];
  maxCoordinates = 4;

  constructor(
    public activeModal: NgbActiveModal,
    private fb: FormBuilder,
    private propertyService: PropertyService
  ) {
    this.propertyForm = this.fb.group({
      city: ['', Validators.required],
      district: ['', Validators.required],
      neighborhood: ['', Validators.required],
      parcelNumber: ['', Validators.required],
      lotNumber: ['', Validators.required],
      address: ['', Validators.required],
      propertyType: ['', Validators.required],
      coordinates: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    if (this.property && (this.isEditMode || this.isViewMode)) {
      this.propertyForm.patchValue(this.property);
      if (this.property.coordinates) {
        try {
          this.selectedCoordinates = JSON.parse(this.property.coordinates);
        } catch (error) {
          console.error('Error parsing coordinates:', error);
        }
      }
    }

    if (this.isViewMode) {
      this.propertyForm.disable();
    }

    this.initializeMap();
  }

  initializeMap(): void {
    const ol = (window as any).ol;
    
    this.drawingSource = new ol.source.Vector();
    this.drawingLayer = new ol.layer.Vector({
      source: this.drawingSource,
      style: new ol.style.Style({
        stroke: new ol.style.Stroke({
          color: '#ff0000',
          width: 2
        }),
        fill: new ol.style.Fill({
          color: 'rgba(255, 0, 0, 0.1)'
        })
      })
    });

    this.map = new ol.Map({
      target: this.mapContainer.nativeElement,
      layers: [
        new ol.layer.Tile({
          source: new ol.source.OSM()
        }),
        this.drawingLayer
      ],
      view: new ol.View({
        center: ol.proj.fromLonLat([32.8597, 39.9334]), // Ankara coordinates
        zoom: 10
      })
    });

    if (!this.isViewMode) {
      this.map.on('click', (event: any) => this.onMapClick(event));
    }

    this.updateMapDisplay();
  }

  onMapClick(event: any): void {
    if (this.isViewMode || this.selectedCoordinates.length >= this.maxCoordinates) return;

    const ol = (window as any).ol;
    const coordinate = ol.proj.toLonLat(event.coordinate);
    this.selectedCoordinates.push(coordinate);
    this.updateMapDisplay();
    this.updateCoordinatesField();
  }

  updateMapDisplay(): void {
    this.drawingSource.clear();
    
    if (this.selectedCoordinates.length > 0) {
      const ol = (window as any).ol;
      const feature = new ol.Feature({
        geometry: new ol.geom.Polygon([this.selectedCoordinates])
      });
      this.drawingSource.addFeature(feature);
    }
  }

  updateCoordinatesField(): void {
    this.propertyForm.patchValue({
      coordinates: JSON.stringify(this.selectedCoordinates)
    });
  }

  clearCoordinates(): void {
    this.selectedCoordinates = [];
    this.updateMapDisplay();
    this.updateCoordinatesField();
  }

  removeLastCoordinate(): void {
    if (this.selectedCoordinates.length > 0) {
      this.selectedCoordinates.pop();
      this.updateMapDisplay();
      this.updateCoordinatesField();
    }
  }

  onSubmit(): void {
    if (this.propertyForm.invalid) return;

    this.loading = true;
    const propertyData = this.propertyForm.value;

    if (this.isEditMode && this.property) {
      this.propertyService.updateProperty(this.property.id!, propertyData).subscribe({
        next: () => {
          this.loading = false;
          this.activeModal.close(true);
        },
        error: (error) => {
          console.error('Error updating property:', error);
          this.loading = false;
        }
      });
    } else {
      this.propertyService.createProperty(propertyData).subscribe({
        next: () => {
          this.loading = false;
          this.activeModal.close(true);
        },
        error: (error) => {
          console.error('Error creating property:', error);
          this.loading = false;
        }
      });
    }
  }

  get f() {
    return this.propertyForm.controls;
  }

  get coordinatesCount(): number {
    return this.selectedCoordinates.length;
  }

  get canSubmit(): boolean {
    return this.propertyForm.valid && this.selectedCoordinates.length === this.maxCoordinates;
  }
}
