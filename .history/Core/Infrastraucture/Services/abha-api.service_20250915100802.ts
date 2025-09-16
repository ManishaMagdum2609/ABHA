import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { ApiConfig } from '../../Shared/Config/api.config';

@Injectable({ providedIn: 'root' })
export class AbhaService {
  private base = ApiConfig.baseUrl;

  constructor(private http: HttpClient) {}

  async searchAbha(mobile: string): Promise<any> {
    return await firstValueFrom(
      this.http.post(`${this.base}${ApiConfig.endpoints.searchAbha}`, { mobile })
    );
  }

  async requestOtp(mobile: string): Promise<any> {
    return await firstValueFrom(
      this.http.post(`${this.base}${ApiConfig.endpoints.requestOtp}`, { mobile })
    );
  }

  async verifyOtp(txnId: string, otp: string, mobile: string): Promise<any> {
    return await firstValueFrom(
      this.http.post(`${this.base}${ApiConfig.endpoints.verifyOtp}`, { txnId, otp, mobile })
    );
  }
}
