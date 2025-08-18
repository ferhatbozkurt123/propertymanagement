export interface Log {
  id?: number;
  userId: number;
  userName?: string;
  status: string;
  operationType: string;
  description: string;
  timestamp: Date;
  userIP: string;
}

export interface LogFilter {
  userId?: number;
  status?: string;
  operationType?: string;
  description?: string;
  timestamp?: Date;
  userIP?: string;
}
