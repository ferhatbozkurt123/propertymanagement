import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { AuthService } from '../../services/auth.service';
import { GeometryService } from '../../services/geometry.service';
import { Geometry, AreaAnalysisResult } from '../../models/geometry.model';
import { ConfirmModalComponent } from '../../components/confirm-modal/confirm-modal.component';

@Component({
  selector: 'app-area-analysis',
  templateUrl: './area-analysis.component.html',
  styleUrls: ['./area-analysis.component.css'],
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule]
})
export class AreaAnalysisComponent implements OnInit {
  @ViewChild('mapContainer') mapContainer!: ElementRef;
  
  mode: 'manual' | 'auto' = 'manual';
  geometries: Geometry[] = [];
  analysisResults: AreaAnalysisResult[] = [];
  loading = false;
  drawingMode = false;
  
  private map: any;
  private vectorSource: any;
  private drawingSource: any;
  private drawingLayer: any;

  constructor(
    private authService: AuthService,
    private geometryService: GeometryService,
    private modalService: NgbModal
  ) { }

  ngOnInit(): void {
    this.loadGeometries();
  }

  ngAfterViewInit(): void {
    this.initializeMap();
  }

  initializeMap(): void {
    // Map initialization will be implemented here
    console.log('Map initialization placeholder');
  }

  loadGeometries(): void {
    this.geometryService.getGeometries().subscribe({
      next: (geometries) => {
        this.geometries = geometries;
      },
      error: (error) => {
        console.error('Error loading geometries:', error);
      }
    });
  }

  toggleMode(): void {
    this.mode = this.mode === 'manual' ? 'auto' : 'manual';
    if (this.mode === 'auto') {
      this.loadGeometries();
    } else {
      this.vectorSource.clear();
      this.drawingSource.clear();
    }
  }

  startDrawing(): void {
    this.drawingMode = true;
    // Drawing implementation will be added here
    console.log('Drawing mode activated');
  }

  stopDrawing(): void {
    this.drawingMode = false;
    // Stop drawing implementation will be added here
    console.log('Drawing mode deactivated');
  }

  saveGeometry(name: string, coordinates: number[][], area: number): void {
    this.geometryService.saveGeometry(name, coordinates, area).subscribe({
      next: (geometry) => {
        this.geometries.push(geometry);
        this.vectorSource.clear();
        this.loadGeometries();
      },
      error: (error) => {
        console.error('Error saving geometry:', error);
      }
    });
  }

  computeIntersection(geometryA: number[][], geometryB: number[][]): void {
    this.loading = true;
    this.geometryService.computeIntersection(geometryA, geometryB).subscribe({
      next: (result) => {
        this.loading = false;
        this.analysisResults.push(result);
        this.displayResultOnMap(result);
      },
      error: (error: any) => {
        this.loading = false;
        console.error('Error computing intersection:', error);
      }
    });
  }

  computeIntersectionFromNames(nameA: string, nameB: string): void {
    const geometryA = this.getGeometryByName(nameA);
    const geometryB = this.getGeometryByName(nameB);
    
    if (geometryA && geometryB) {
      try {
        const coordinatesA = JSON.parse(geometryA.coordinates);
        const coordinatesB = JSON.parse(geometryB.coordinates);
        this.computeIntersection(coordinatesA, coordinatesB);
      } catch (error) {
        console.error('Error parsing geometry coordinates:', error);
      }
    }
  }

  computeUnion(geometries: number[][][]): void {
    this.loading = true;
    this.geometryService.computeUnion(geometries).subscribe({
      next: (result) => {
        this.loading = false;
        this.analysisResults.push(result);
        this.displayResultOnMap(result);
        this.loadGeometries(); // Reload to show new saved geometry
      },
      error: (error: any) => {
        this.loading = false;
        console.error('Error computing union:', error);
      }
    });
  }

  computeUnionFromNames(names: string[]): void {
    const geometries: number[][][] = [];
    
    for (const name of names) {
      const geometry = this.getGeometryByName(name);
      if (geometry) {
        try {
          const coordinates = JSON.parse(geometry.coordinates);
          geometries.push(coordinates);
        } catch (error) {
          console.error(`Error parsing geometry ${name} coordinates:`, error);
        }
      }
    }
    
    if (geometries.length > 0) {
      this.computeUnion(geometries);
    }
  }

  displayResultOnMap(result: AreaAnalysisResult): void {
    try {
      const coordinates = JSON.parse(result.result.coordinates);
      const ol = (window as any).ol;
      const feature = new ol.Feature({
        geometry: new ol.geom.Polygon([coordinates])
      });
      
      // Style result differently
      feature.setStyle(new ol.style.Style({
        stroke: new ol.style.Stroke({
          color: '#00ff00',
          width: 3
        }),
        fill: new ol.style.Fill({
          color: 'rgba(0, 255, 0, 0.2)'
        })
      }));
      
      this.vectorSource.addFeature(feature);
    } catch (error) {
      console.error('Error displaying result on map:', error);
    }
  }

  clearResults(): void {
    this.analysisResults = [];
    this.vectorSource.clear();
    this.drawingSource.clear();
    this.loadGeometries();
  }

  clearAll(): void {
    const modalRef = this.modalService.open(ConfirmModalComponent);
    modalRef.componentInstance.title = 'Clear All';
    modalRef.componentInstance.message = 'Are you sure you want to clear all geometries and results?';
    modalRef.result.then((result) => {
      if (result) {
        // Clear local data instead of calling non-existent service method
        this.geometries = [];
        this.analysisResults = [];
        this.vectorSource.clear();
        this.drawingSource.clear();
      }
    });
  }

  getGeometryByName(name: string): Geometry | undefined {
    return this.geometries.find(g => g.name === name);
  }

  get hasRequiredGeometries(): boolean {
    return this.geometries.some(g => g.name === 'A') &&
           this.geometries.some(g => g.name === 'B') &&
           this.geometries.some(g => g.name === 'C');
  }
}
