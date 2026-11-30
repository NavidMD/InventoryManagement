import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../../features/auth/services/auth.service';
import { catchError, finalize, Observable, shareReplay, switchMap, throwError } from 'rxjs';

let refresh$: Observable<unknown> | null = null;

export const refreshTokenInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);

  return next(req).pipe(
    catchError((error) => {
      if (error.status !== 401 || req.url.includes('/auth/')) {
        return throwError(() => error);
      }
      // فقط اگر کسی refresh نمی‌کند، شروعش کن
      refresh$ ??= auth.refresh().pipe(
        shareReplay(1),
        finalize(() => (refresh$ = null)),
      );

      return refresh$.pipe(
        switchMap(() => next(req.clone({
          setHeaders: { Authorization: `Bearer ${auth.accessToken()}` },
        }))),
        catchError((err) => {
          auth.logout(true);
          return throwError(() => err);
        }),
      );
    }),
  );
};
