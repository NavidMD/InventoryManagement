import { HttpErrorResponse, HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { catchError, tap, throwError } from 'rxjs';
import { ApiError } from '../models/api-error.model';

export const responseToastInterceptor: HttpInterceptorFn = (req, next) => {
  const toast = inject(ToastrService);

  return next(req).pipe(
    tap(event => {
      if(!(event instanceof HttpResponse)) return;
      const response = event.body as { message?: unknown } | null;
      if(typeof response?.message === 'string' && response.message.trim()) {
        toast.success(response.message)
      }
    }),
    catchError((error: unknown) => {
      if(error instanceof HttpErrorResponse && !req.url.includes('/auth/refresh')) {
        const message =
          error.status === 0 ? 'ارتباط با سرور برقرار نشد!'
          : (error.error as ApiError).message ?? 'خطای غیر منتظره ای رخ داده است!'

        toast.error(message);
      }
      return throwError(() => error);
    })
  )
};

