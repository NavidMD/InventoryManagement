import { inject, Injectable, Signal, signal, WritableSignal } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { AccessTokenResultModel, LoginRequestDTO, LoginResponseDTO, RefreshTokensResult, VerificationRequestDTO, VerificationResponseDTO } from '../models/auth.model';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';


@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private http = inject(HttpClient);
  private router = inject(Router);
  private readonly apiBaseUrl = environment.apiBaseUrl;
  toast = inject(ToastrService);

  private token = signal<string | null>(null);
  readonly accessToken = this.token.asReadonly();

  login(request: LoginRequestDTO) : Observable<LoginResponseDTO> {
    return this.http.post<LoginResponseDTO>(`${this.apiBaseUrl}/api/auth/login`,{
      emailAddress: request.emailAddress,
      personnelCode: request.personnelCode
    })
  }

  verifyOTP(request: VerificationRequestDTO) : Observable<AccessTokenResultModel> {
    return this.http.post<AccessTokenResultModel>(`${this.apiBaseUrl}/api/auth/verify-otp`,{
      otpCode: request.otpCode
    }).pipe(
      tap((res) => this.token.set(res.accessToken))
    )
  }

  refresh() : Observable<RefreshTokensResult> {
    return this.http.post<RefreshTokensResult>(`${this.apiBaseUrl}/api/auth/refresh`,{},{withCredentials: true})
    .pipe(
      tap((res) => this.token.set(res.token))
    )
  }

  logout(showMessage = false) {
    this.token.set(null);
    if (showMessage) this.toast.info('نشست شما منقضی شده است. دوباره وارد شوید.');
    this.router.navigate(['signin']);
  }

}
