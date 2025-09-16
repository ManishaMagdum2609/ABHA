

import { AbhaApiService } from '../../../../Infrastraucture/Services/abha-api.service';
import { RequestOtpCommand } from '../request-otp.command';


export class RequestOtpHandler {
  constructor(private apiService: AbhaApiService) {}

  async execute(command: RequestOtpCommand) {
    return this.apiService.requestOtpLogin(command.index, command.txnId);
  }
}
