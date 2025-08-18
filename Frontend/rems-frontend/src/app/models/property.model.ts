export interface Property {
  id?: number;
  city: string;
  district: string;
  neighborhood: string;
  parcelNumber: string;
  lotNumber: string;
  address: string;
  propertyType: string;
  coordinates: string; // Polygon coordinates
  userId?: number;
  userName?: string;
  imageUrl?: string;
  createdAt?: Date;
  updatedAt?: Date;
}

export interface PropertyFilter {
  city?: string;
  district?: string;
  neighborhood?: string;
  parcelNumber?: string;
  lotNumber?: string;
  address?: string;
  propertyType?: string;
  owner?: string;
}

export interface PropertyImportRequest {
  file: File;
}
