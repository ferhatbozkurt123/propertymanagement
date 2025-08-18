export interface Geometry {
  id?: number;
  name: string; // A, B, C, D, E
  coordinates: string; // Polygon coordinates
  surfaceArea: number; // in square meters
  userId?: number;
  createdAt?: Date;
}

export interface GeometryOperation {
  type: 'intersection' | 'union';
  geometries: string[]; // ['A', 'B'] or ['A', 'B', 'C']
  result?: Geometry;
}

export interface AreaAnalysisResult {
  operation: string;
  result: Geometry;
  message: string;
}
