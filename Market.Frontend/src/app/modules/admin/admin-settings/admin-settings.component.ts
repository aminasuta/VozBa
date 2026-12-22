import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin } from 'rxjs';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { AppValidators } from '../../../core/forms/validators';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { ToasterService } from '../../../core/services/toaster.service';
import { SettingsApiService } from '../../../api-services/settings/settings-api.service';
import { UpdateAppSettingsCommand } from '../../../api-services/settings/settings-api.model';
import { CurrenciesApiService } from '../../../api-services/currencies/currencies-api.service';
import { ListCurrenciesQueryDto } from '../../../api-services/currencies/currencies-api.model';

/** Typed settings form (form.controls.refundPercentage.value is number | null, not any). */
interface SettingsForm {
  checkInOpensHoursBeforeDeparture: FormControl<number | null>;
  checkInClosesHoursBeforeDeparture: FormControl<number | null>;
  cancellationDeadlineHours: FormControl<number | null>;
  refundPercentage: FormControl<number | null>;
  maxTicketsPerPurchase: FormControl<number | null>;
  defaultCurrencyCode: FormControl<string>;
}

/** Same values as AppSettingsEntity.Constraints on the backend */
const MAX_HOURS = 168;
const MAX_TICKETS = 10;

/**
 * Check-in must close closer to departure than it opens (same rule as the backend validator).
 */
function closesBeforeOpens(control: AbstractControl): ValidationErrors | null {
  const opens = control.parent?.get('checkInOpensHoursBeforeDeparture')?.value;
  if (control.value === null || opens === null || opens === undefined) {
    return null;
  }
  return control.value < opens ? null : { closesAfterOpens: true };
}

/**
 * Application settings (route /admin/settings), edited by the admin.
 */
@Component({
  selector: 'app-admin-settings',
  standalone: false,
  templateUrl: './admin-settings.component.html',
  styleUrl: './admin-settings.component.scss',
})
export class AdminSettingsComponent extends BaseComponent implements OnInit {
  private api = inject(SettingsApiService);
  private currenciesApi = inject(CurrenciesApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly maxHours = MAX_HOURS;
  readonly maxTickets = MAX_TICKETS;

  currencies: ListCurrenciesQueryDto[] = [];
  isLoaded = false;

  form = new FormGroup<SettingsForm>({
    checkInOpensHoursBeforeDeparture: new FormControl<number | null>(null,
      [Validators.required, AppValidators.integer, Validators.min(1), Validators.max(MAX_HOURS)]),
    checkInClosesHoursBeforeDeparture: new FormControl<number | null>(null,
      [Validators.required, AppValidators.integer, Validators.min(0), closesBeforeOpens]),
    cancellationDeadlineHours: new FormControl<number | null>(null,
      [Validators.required, AppValidators.integer, Validators.min(0), Validators.max(MAX_HOURS)]),
    refundPercentage: new FormControl<number | null>(null,
      [Validators.required, AppValidators.integer, Validators.min(0), Validators.max(100)]),
    maxTicketsPerPurchase: new FormControl<number | null>(null,
      [Validators.required, AppValidators.integer, Validators.min(1), Validators.max(MAX_TICKETS)]),
    defaultCurrencyCode: new FormControl<string>('', { nonNullable: true, validators: [Validators.required] }),
  });

  ngOnInit(): void {
    // When "opens" changes, re-check "closes" (the rule compares both fields)
    this.form.controls.checkInOpensHoursBeforeDeparture.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.form.controls.checkInClosesHoursBeforeDeparture.updateValueAndValidity());

    this.load();
  }

  /** Loads settings and currencies at the same time. */
  load(): void {
    this.startLoading();

    forkJoin({ settings: this.api.get(), currencies: this.currenciesApi.list() })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ settings, currencies }) => {
          this.currencies = currencies;
          this.form.reset(settings); // fills the form and marks it as unchanged
          this.isLoaded = true;
          this.stopLoading();
        },
        error: (err) => {
          console.error('Load settings error:', err);
          this.stopLoading(this.translate.instant('ADMIN_SETTINGS.ERROR_LOAD'));
        }
      });
  }

  onSubmit(): void {
    if (this.isLoading) {
      return;
    }

    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    const v = this.form.getRawValue();
    const command: UpdateAppSettingsCommand = {
      checkInOpensHoursBeforeDeparture: v.checkInOpensHoursBeforeDeparture!,
      checkInClosesHoursBeforeDeparture: v.checkInClosesHoursBeforeDeparture!,
      cancellationDeadlineHours: v.cancellationDeadlineHours!,
      refundPercentage: v.refundPercentage!,
      maxTicketsPerPurchase: v.maxTicketsPerPurchase!,
      defaultCurrencyCode: v.defaultCurrencyCode,
    };

    this.startLoading();
    this.api.update(command)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.stopLoading();
          this.form.markAsPristine(); // nothing left to save
          this.toaster.success(this.translate.instant('ADMIN_SETTINGS.SAVED'));
        },
        // field errors go to mat-error, the general message to the banner
        error: (err) => this.stopLoading(applyServerErrors(this.form, err))
      });
  }
}
