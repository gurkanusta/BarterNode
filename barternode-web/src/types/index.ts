// ── BarterNode TypeScript Type Definitions ──

export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  kycStatus: number;
  isTwoFactorEnabled: boolean;
  isActive: boolean;
  profileImageUrl?: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  password?: string;
}

export interface LoginResponse {
  token: string;
  userId: string;
  email: string;
  fullName: string;
  expiresAt: string;
}

export interface Advert {
  id: string;
  title: string;
  description: string;
  estimatedValue: number;
  assetType: AssetType;
  status: AdvertStatus;
  isOpenForBarter: boolean;
  requestedCashAmount?: number;
  acceptedAssetTypes?: string;
  imageUrls?: string;
  location?: string;
  userId: string;
  createdAt: string;
  updatedAt?: string;
}

export enum AssetType {
  RealEstate = 0,
  Vehicle = 1,
  Service = 2,
  Gold = 3,
  Silver = 4,
  Other = 5,
}

export const AssetTypeLabels: Record<AssetType, string> = {
  [AssetType.RealEstate]: "Gayrimenkul",
  [AssetType.Vehicle]: "Araç",
  [AssetType.Service]: "Hizmet",
  [AssetType.Gold]: "Altın",
  [AssetType.Silver]: "Gümüş",
  [AssetType.Other]: "Diğer",
};

export enum AdvertStatus {
  Draft = 0,
  Active = 1,
  InNegotiation = 2,
  Completed = 3,
  Cancelled = 4,
  Suspended = 5,
}

export interface ValuationResult {
  estimatedValue: number;
  currency: string;
  assetType: string;
  timestamp: string;
}

export interface ChatMessage {
  connectionId: string;
  message: string;
  timestamp: string;
  isMine?: boolean;
}

export interface OfferUpdate {
  connectionId: string;
  newAssetValue: number;
  newCashAmount: number;
  assetDescription?: string;
  note?: string;
  timestamp: string;
}
