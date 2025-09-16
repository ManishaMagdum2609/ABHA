
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { SearchAbhaAccountQuery } from '../../../Core/Application/Abha/Queries/search-abha-account.query';
import { RequestOtpCommand } from '../../../Core/Application/Abha/Commands/request-otp.command';
import { VerifyOtpCommand } from '../../../Core/Application/Abha/Commands/verify-otp.command';
import { Component } from '@angular/core';
import { AbhaAccountDto } from '../../Domain/Model/abha-account-model';
import { SearchAbhaAccountHandler } from '../../Application/Abha/Queries/handler/search-abha-account.handler';
import { RequestOtpHandler } from '../../Application/Abha/Commands/Handler/request-otp.handler';
import { VerifyOtpHandler } from '../../Application/Abha/Commands/Handler/verify-otp.handler';
import { AbhaApiService } from '../../Infrastraucture/Services/abha-api.service';

@Component({
  selector: 'app-abha',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './abha.html',
  styleUrls: ['./abha.css']
})
export class ABHA {
  Step = signal(1);
  Mobile = signal('');
  Otp = signal('');
  TxnId = signal('');
  AbhaAccounts = signal<AbhaAccountDto[]>([]);
  SelectedAbha = signal<AbhaAccountDto | null>(null);

  private searchHandler: SearchAbhaAccountHandler;
  private otpHandler: RequestOtpHandler;
  private verifyHandler: VerifyOtpHandler;

  constructor(private apiService: AbhaApiService) {
    this.searchHandler = new SearchAbhaAccountHandler(apiService);
    this.otpHandler = new RequestOtpHandler(apiService);
    this.verifyHandler = new VerifyOtpHandler(apiService);
  }

  async RequestOtp() {
    if (!this.Mobile()) return alert('Enter mobile number');

    const searchResult = await this.searchHandler.execute(new SearchAbhaAccountQuery(this.Mobile()));
    if (!searchResult || searchResult.length === 0) return alert('No ABHA account found');

    const firstEntry = searchResult[0];
    if (!firstEntry.abha || firstEntry.abha.length === 0) return alert('No ABHA entries found');

    const accountIndex = firstEntry.abha[0].index;
    const otpResponse = await this.otpHandler.execute(new RequestOtpCommand(accountIndex, firstEntry.txnId));

    if (!otpResponse || !otpResponse.txnId) return alert('OTP request failed. Please try again.');

    this.TxnId.set(otpResponse.txnId);
    this.Step.set(2);
  }

  async VerifyOtp() {
    if (!this.Otp()) return alert('Enter OTP');

    try {
      const res = await this.verifyHandler.execute(new VerifyOtpCommand(this.TxnId(), this.Otp(), this.Mobile()));
      if (res && res.accounts) {
        this.AbhaAccounts.set(res.accounts);
        this.Step.set(3);
      }
    } catch (err) {
      console.error('OTP verification failed:', err);
      alert('OTP verification failed. Please try again.');
    }
  }
}
