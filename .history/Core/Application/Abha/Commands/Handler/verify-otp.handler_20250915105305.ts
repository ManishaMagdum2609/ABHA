
import { AbhaService } from '../../../../Infrastraucture/Services/abha-api.service';
import { VerifyOtpCommand } from '../verify-otp.command';

export class VerifyOtpHandler {
  constructor(private readonly abhaService: AbhaService) {}

  async execute(command: VerifyOtpCommand): Promise<void> {
    return await this.abhaService.verifyOtp(
      command.txnId,
      command.otp,
      command.mobile
    );
  }
}
