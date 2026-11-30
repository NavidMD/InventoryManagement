import {
  Component,
  computed,
  ElementRef,
  inject,
  QueryList,
  Signal,
  signal,
  ViewChild,
  ViewChildren,
  WritableSignal,
} from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { AccessTokenResultModel, LoginRequestDTO, LoginResponseDTO, VerificationRequestDTO, VerificationResponseDTO } from '../../models/auth.model';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { MatTabsModule } from '@angular/material/tabs';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CommonModule } from '@angular/common';
import { LoadSpinnerComponent } from '../../../../shared/components/load-spinner/load-spinner.component';
import { fromEvent, map } from 'rxjs';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-signin-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatTabsModule,
    CommonModule,
    MatProgressSpinnerModule,
    LoadSpinnerComponent,
  ],
  templateUrl: './signin-page.component.html',
  styleUrl: './signin-page.component.css',
})
export class SigninPageComponent {
  @ViewChildren('otpInput') otpInputs!: QueryList<ElementRef<HTMLInputElement>>;
  @ViewChild('emailInput') emailInput!: ElementRef<HTMLInputElement>;

  authService = inject(AuthService);
  router = inject(Router);
  toastService = inject(ToastrService);

  loginRequestStatus: WritableSignal<'idle' | 'loading' | 'error' | 'success'> =
    signal('idle');
  otpVerifyingStatus: WritableSignal<boolean> = signal(false);

  selectedTab = 0;
  otpDigits: WritableSignal<string[]> = signal<string[]>(Array(6).fill(''));

  otpIsCompleted = computed(() => {
    return this.otpDigits().every((o) => o.length === 1);
  });

  timerActive: boolean = false;
  phoneNumber: string | null = null;
  emailUsedInRequest: string | null = null;
  timer: string = '00:00';

  otpForm = new FormGroup({});

  signinForm = new FormGroup({
    email: new FormControl<string>('', {
      nonNullable: true,
      validators: [Validators.email, Validators.required],
    }),
    personnelCode: new FormControl<string>('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.minLength(12),
        Validators.maxLength(12),
      ],
    }),
  });

  get email() {
    return this.signinForm.controls.email;
  }

  get personnelCode() {
    return this.signinForm.controls.personnelCode;
  }

  focus(i: number) {
    this.otpInputs.get(i)?.nativeElement.focus();
  }

  onPaste(event: ClipboardEvent, index: number) {
    const copiedData = event.clipboardData?.getData('text');
    if(copiedData?.length === 6 && copiedData.split('').every(i => Number(i))) {
      this.otpDigits.set([...copiedData]);
    }
    else return;
  }

  onBackspace(index: number) {
    if (!this.otpDigits()[index] && index > 0) this.focus(index - 1);
  }

  onDigitInput(index: number, event: Event) {
    const value = (event.target as HTMLInputElement).value;
    this.otpDigits.update((arr) => {
      let copy = [...arr];
      copy[index] = value;
      return copy;
    });
    if (value && index < 5) this.focus(index + 1);
  }

  emailChanged(): boolean {
    const value = this.email.value;
    if (value === this.emailUsedInRequest) {
      return false;
    }
    return true;
  }

  startOtpCountDown(expireInMilliseconds: number) {
    this.timerActive = true;
    const counter = setInterval(() => {
      expireInMilliseconds -= 1000;
      let totalSeconds = Math.floor(expireInMilliseconds / 1000);
      let minute = Math.floor(totalSeconds / 60);
      let seconds = totalSeconds % 60;
      if (minute == 0 && seconds == 0) {
        clearInterval(counter);
        this.timerActive = false;
        this.loginRequestStatus.set('idle');
      }
      this.timer = `${minute.toString().padStart(2, '0')}:${seconds.toString().padStart(2, '0')}`;
    }, 1000);
  }

  requestOTP() {
    if (this.loginRequestStatus() === 'success' && !this.emailChanged()) {
      this.selectedTab++;
      return;
    }
    if (!this.signinForm.valid) return;
    if (this.loginRequestStatus() === 'success' && this.emailChanged()) {
      this.loginRequestStatus.set('idle');
    }
    this.loginRequestStatus.set('loading');
    const formRawValues = this.signinForm.getRawValue();
    const loginRequestDTO: LoginRequestDTO = {
      emailAddress: formRawValues.email,
      personnelCode: formRawValues.personnelCode,
    };
    this.authService.login(loginRequestDTO).subscribe({
      next: (res: LoginResponseDTO) => {
        if (res.otpRequired == true) {
          this.startOtpCountDown(res.expireInMilliseconds);
          if (this.selectedTab === 0) this.selectedTab++;
          this.phoneNumber = res.phoneNumber;
          this.emailUsedInRequest = loginRequestDTO.emailAddress;
          this.loginRequestStatus.set('success');
        } else {
          this.loginRequestStatus.set('idle');
        }
      },
      error: (error) => {
        this.loginRequestStatus.set('error');
      },
    });
  }

  verifyOTP() {
    if (!this.otpIsCompleted() || this.otpVerifyingStatus() || !this.emailUsedInRequest) return;
    this.otpVerifyingStatus.set(true);
    const otpData: VerificationRequestDTO = {
      otpCode: this.otpDigits().join(''),
    };
    this.authService.verifyOTP(otpData).subscribe({
      next: () => {
        this.otpVerifyingStatus.set(false);
        this.otpDigits.set(Array(6).fill(''));
        this.router.navigate(['home']);
      },
      error: (err) => {
        console.log(err);
        this.otpVerifyingStatus.set(false);
      }
    })
  }
}
