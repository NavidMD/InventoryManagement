export interface LoginRequestDTO {
  emailAddress: string;
  personnelCode: string;
}

export interface LoginResponseDTO {
  otpRequired: boolean;
  message: string;
  expireInMilliseconds: number;
  phoneNumber: string;
}

export interface VerificationRequestDTO {
  otpCode: string;
}

// پس از تایید کد یکبار مصرف اطلاعات زیر دریافت میشود
export interface VerificationResponseDTO {
  //refresh token: رفرش توکن در کوکی ست میشود
  accessToken: AccessTokenResultModel;
}

export interface AccessTokenResultModel {
  employeeId: string;
  firstName: string;
  lastName: string;
  accessToken: string;
  expiresAt: Date;
  role: string;
}

export interface RefreshTokensResult {
  //refresh token: رفرش توکن جدید در کوکی ست میشود
  token: string;
  expireAt: Date;
  userRole: string;
}
