export interface HealthResponse {
  status: string;
  service: string;
  environment: string;
  databaseStatus: string;
  aiProvider: string;
  aiStatus: string;
  timestampUtc: string;
}

export interface AIPingRequest {
  prompt: string;
}

export interface AIPingResponse {
  provider: string;
  model: string;
  response: string;
  timestampUtc: string;
}