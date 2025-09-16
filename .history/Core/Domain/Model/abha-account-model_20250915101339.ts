export interface OtpResponse {
  txnId: string;
  message: string;
}

export interface VerifyOtpResponse {
  token: string;
}

export interface AbhaEntry {
  index: number;
  ABHANumber: string;
  name: string;
  gender?: string;
  kycVerified?: string;
  authMethods?: string[];
}

export interface AbhaAccount {
  txnId: string;
  abha: AbhaEntry[];
}
