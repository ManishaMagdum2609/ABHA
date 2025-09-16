
import { AbhaService } from '../../../../Infrastraucture/Services/abha-api.service';
import { RequestOtpCommand } from '../request-otp.command';

export class RequestOtpHandler {
  constructor(private readonly abhaService: AbhaService) {}

  async execute(command: RequestOtpCommand): Promise<void> {
    return await this.abhaService.requestOtp(command.mobile);
  }
}