import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../../features/auth/services/auth.service';
import { environment } from '../../../environments/environment';

export const accessTokenInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const accessToken = auth.accessToken();
  const baseUrl = environment.apiBaseUrl;

  if(!accessToken || !req.url.startsWith(baseUrl)) {
    return next(req);
  };

  return next(req.clone({
    setHeaders: { Authorization: `Bearer ${accessToken}` }
  }))
};
