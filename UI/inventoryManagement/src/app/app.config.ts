import { ApplicationConfig, inject, APP_INITIALIZER } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideToastr } from 'ngx-toastr';

import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { responseToastInterceptor } from './core/interceptors/response-toast.interceptor';
import { catchError, firstValueFrom, of } from 'rxjs';
import { AuthService } from './features/auth/services/auth.service';
import { accessTokenInterceptor } from './core/interceptors/access-token.interceptor';
import { refreshTokenInterceptor } from './core/interceptors/refresh-token.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideHttpClient(),
    provideAnimations(),
    provideToastr({
      positionClass: 'toast-top-right',
      timeOut: 3000,
      preventDuplicates: true,
      newestOnTop: true,
      toastClass: 'ngx-toastr my-toast',
      easing: 'ease-out',
      closeButton: false,
      tapToDismiss: true
    }),
    provideAnimationsAsync(),
    provideHttpClient(withInterceptors([accessTokenInterceptor,refreshTokenInterceptor,responseToastInterceptor])),
    {
      provide: APP_INITIALIZER,
      multi: true,
      useFactory: () => {
        const auth = inject(AuthService);
        return () =>
          firstValueFrom(auth.refresh().pipe(catchError(() => of(null))));
      },
    },

  ],
};
