export function isValidOtp(otp: string): boolean {
  return otp.length === 6 && /^[0-9]+$/.test(otp);
}