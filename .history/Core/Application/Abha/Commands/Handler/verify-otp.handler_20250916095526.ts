import { AbhaApiService } from "../../../../Infrastraucture/Services/abha-api.service";
import { VerifyOtpCommand } from "../verify-otp.command";


export class VerifyOtpHandler {
  constructor(private apiService: AbhaApiService) {}

  async execute(command: VerifyOtpCommand) {
    return this.apiService.verifyAbhaLogin(command.txnId, command.otp, command.mobile);
  }
}

